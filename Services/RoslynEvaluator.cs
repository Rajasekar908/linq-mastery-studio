using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using System.Threading.Tasks;
using LinqMastery.Curriculum;
using LinqMastery.Data;
using LinqMastery.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace LinqMastery.Services;

public record EvaluationResult(
    bool Success,
    bool CompiledSuccessfully,
    List<DiagnosticDto> Diagnostics,
    string? RuntimeError,
    object? UserOutput,
    object? ExpectedOutput,
    string Message,
    long ExecutionTimeMs
);

public record DiagnosticDto(
    int Line,
    int Column,
    string Severity,
    string Message,
    string Id
);

internal sealed class CollectibleUserAssemblyLoadContext : AssemblyLoadContext
{
    public CollectibleUserAssemblyLoadContext() : base(isCollectible: true) { }

    protected override Assembly? Load(AssemblyName assemblyName) => null;
}

public class RoslynEvaluator
{
    private const int MaxOutputItems = 500;
    private static readonly TimeSpan ExecutionTimeout = TimeSpan.FromSeconds(2);
    private static readonly ConcurrentDictionary<string, object?> _expectedOutputCache = new();

    private static readonly HashSet<string> _blockedNamespaces = new(StringComparer.Ordinal)
    {
        "System.IO",
        "System.Net",
        "System.Diagnostics",
        "System.Reflection",
        "System.Runtime.InteropServices",
        "System.Runtime.Loader",
        "System.Threading",
        "System.Security",
        "System.CodeDom",
        "Microsoft",
        "LinqMastery.Services",
        "LinqMastery.Data",
        "LinqMastery.Curriculum"
    };

    private static readonly HashSet<string> _blockedTypeNames = new(StringComparer.Ordinal)
    {
        "System.Environment",
        "System.AppDomain",
        "System.GC",
        "System.Console",
        "System.Activator",
        "System.Type",
        "Program"
    };

    private static readonly Lazy<List<MetadataReference>> _cachedReferences = new(() =>
    {
        var refs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var safeAssemblies = new[]
        {
            typeof(object).Assembly,                              // System.Private.CoreLib
            typeof(Enumerable).Assembly,                          // System.Linq
            typeof(Queryable).Assembly,                           // System.Linq.Queryable
            typeof(System.Linq.Expressions.Expression).Assembly,  // System.Linq.Expressions
            typeof(List<>).Assembly,                              // System.Collections
            typeof(Customer).Assembly,                            // LinqMastery (models)
            Assembly.Load("System.Runtime"),
            Assembly.Load("System.Collections"),
            Assembly.Load("System.Linq")
        };

        foreach (var asm in safeAssemblies)
        {
            if (!string.IsNullOrWhiteSpace(asm.Location))
                refs.Add(asm.Location);
        }

        // Also include netstandard if present in runtime directory for compiler resolution
        var runtimeDir = Path.GetDirectoryName(typeof(object).Assembly.Location);
        if (!string.IsNullOrWhiteSpace(runtimeDir))
        {
            var netstandard = Path.Combine(runtimeDir, "netstandard.dll");
            if (File.Exists(netstandard))
                refs.Add(netstandard);
        }

        return refs.Select(r => (MetadataReference)MetadataReference.CreateFromFile(r)).ToList();
    });

    public EvaluationResult Evaluate(Topic topic, string userCode)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();

        if (userCode.Length > 25_000)
        {
            return new EvaluationResult(
                Success: false,
                CompiledSuccessfully: false,
                Diagnostics: new(),
                RuntimeError: null,
                UserOutput: null,
                ExpectedOutput: null,
                Message: "Code size exceeds maximum allowed limit (25 KB).",
                ExecutionTimeMs: sw.ElapsedMilliseconds
            );
        }

        // 1. Prepare Arguments
        var args = PrepareArguments(topic.ParameterNames);

        // 2. Get or compute Reference Solution expected output
        object? materializedExpected;
        try
        {
            materializedExpected = _expectedOutputCache.GetOrAdd(topic.Id, _ =>
            {
                var raw = ExecuteIsolated(topic.SolutionCode, args);
                return MaterializeForOutput(raw);
            });
        }
        catch (Exception ex)
        {
            return new EvaluationResult(
                Success: false,
                CompiledSuccessfully: false,
                Diagnostics: new(),
                RuntimeError: $"Internal error running reference solution: {ex.Message}",
                UserOutput: null,
                ExpectedOutput: null,
                Message: "System error: reference solution failed to run.",
                ExecutionTimeMs: sw.ElapsedMilliseconds
            );
        }

        // 3. Parse & Compile User Code
        var syntaxTree = CSharpSyntaxTree.ParseText(userCode);
        var compilation = CSharpCompilation.Create(
            assemblyName: $"UserCode_{Guid.NewGuid():N}",
            syntaxTrees: new[] { syntaxTree },
            references: _cachedReferences.Value,
            options: new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                optimizationLevel: OptimizationLevel.Release,
                allowUnsafe: false
            )
        );

        // Check for compiler errors first
        var compileDiagnostics = compilation.GetDiagnostics()
            .Where(d => d.Severity == DiagnosticSeverity.Error || d.Severity == DiagnosticSeverity.Warning)
            .ToList();

        if (compileDiagnostics.Any(d => d.Severity == DiagnosticSeverity.Error))
        {
            var diagnostics = compileDiagnostics.Select(ToDto).ToList();
            return new EvaluationResult(
                Success: false,
                CompiledSuccessfully: false,
                Diagnostics: diagnostics,
                RuntimeError: null,
                UserOutput: null,
                ExpectedOutput: materializedExpected,
                Message: "Compilation failed. Check the error list below.",
                ExecutionTimeMs: sw.ElapsedMilliseconds
            );
        }

        // 4. Security check on syntax & semantic symbols
        var securityViolations = ValidateSecurity(compilation, syntaxTree);
        if (securityViolations.Count > 0)
        {
            return new EvaluationResult(
                Success: false,
                CompiledSuccessfully: false,
                Diagnostics: securityViolations,
                RuntimeError: null,
                UserOutput: null,
                ExpectedOutput: materializedExpected,
                Message: "Blocked restricted API usage. Stick to standard LINQ and LinqMastery.Models.",
                ExecutionTimeMs: sw.ElapsedMilliseconds
            );
        }

        using var ms = new MemoryStream();
        var emitResult = compilation.Emit(ms);
        if (!emitResult.Success)
        {
            var diagnostics = emitResult.Diagnostics
                .Where(d => d.Severity == DiagnosticSeverity.Error || d.Severity == DiagnosticSeverity.Warning)
                .Select(ToDto)
                .ToList();

            return new EvaluationResult(
                Success: false,
                CompiledSuccessfully: false,
                Diagnostics: diagnostics,
                RuntimeError: null,
                UserOutput: null,
                ExpectedOutput: materializedExpected,
                Message: "Compilation failed. Check the error list below.",
                ExecutionTimeMs: sw.ElapsedMilliseconds
            );
        }

        // 5. Execute User Code in an isolated, collectible AssemblyLoadContext with timeout
        ms.Seek(0, SeekOrigin.Begin);
        var assemblyBytes = ms.ToArray();
        object? materializedUser;

        try
        {
            var evalTask = Task.Run(() => ExecuteBytesInIsolatedContext(assemblyBytes, args));
            if (!evalTask.Wait(ExecutionTimeout))
            {
                return new EvaluationResult(
                    Success: false,
                    CompiledSuccessfully: true,
                    Diagnostics: new(),
                    RuntimeError: $"Execution timed out after {ExecutionTimeout.TotalSeconds:0.#} seconds. Check for infinite loops.",
                    UserOutput: null,
                    ExpectedOutput: materializedExpected,
                    Message: "Execution timed out.",
                    ExecutionTimeMs: sw.ElapsedMilliseconds
                );
            }
            materializedUser = evalTask.GetAwaiter().GetResult();
        }
        catch (AggregateException aggEx)
        {
            var inner = aggEx.InnerException ?? aggEx;
            if (inner is TargetInvocationException tie && tie.InnerException != null)
                inner = tie.InnerException;

            return new EvaluationResult(
                Success: false,
                CompiledSuccessfully: true,
                Diagnostics: new(),
                RuntimeError: $"{inner.GetType().Name}: {inner.Message}",
                UserOutput: null,
                ExpectedOutput: materializedExpected,
                Message: $"Runtime Exception: {inner.Message}",
                ExecutionTimeMs: sw.ElapsedMilliseconds
            );
        }
        catch (Exception ex)
        {
            var inner = ex is TargetInvocationException tie && tie.InnerException != null ? tie.InnerException : ex;
            return new EvaluationResult(
                Success: false,
                CompiledSuccessfully: true,
                Diagnostics: new(),
                RuntimeError: $"{inner.GetType().Name}: {inner.Message}",
                UserOutput: null,
                ExpectedOutput: materializedExpected,
                Message: $"Runtime Exception: {inner.Message}",
                ExecutionTimeMs: sw.ElapsedMilliseconds
            );
        }

        // 6. Compare results
        var jsonOptions = new JsonSerializerOptions { WriteIndented = false };
        string userJson = JsonSerializer.Serialize(materializedUser, jsonOptions);
        string expectedJson = JsonSerializer.Serialize(materializedExpected, jsonOptions);

        bool isMatch = string.Equals(userJson, expectedJson, StringComparison.Ordinal);
        sw.Stop();

        return new EvaluationResult(
            Success: isMatch,
            CompiledSuccessfully: true,
            Diagnostics: new(),
            RuntimeError: null,
            UserOutput: materializedUser,
            ExpectedOutput: materializedExpected,
            Message: isMatch
                ? "🎉 Excellent! Your query returned the exact expected results."
                : "Results do not match the expected output. Compare the tables below.",
            ExecutionTimeMs: sw.ElapsedMilliseconds
        );
    }

    private static DiagnosticDto ToDto(Diagnostic d)
    {
        var lineSpan = d.Location.GetLineSpan();
        return new DiagnosticDto(
            Line: lineSpan.StartLinePosition.Line + 1,
            Column: lineSpan.StartLinePosition.Character + 1,
            Severity: d.Severity.ToString(),
            Message: d.GetMessage(),
            Id: d.Id
        );
    }

    private static List<DiagnosticDto> ValidateSecurity(CSharpCompilation compilation, SyntaxTree syntaxTree)
    {
        var violations = new List<DiagnosticDto>();
        var model = compilation.GetSemanticModel(syntaxTree);
        var root = syntaxTree.GetRoot();

        foreach (var node in root.DescendantNodes())
        {
            if (node is UsingDirectiveSyntax usingDir && usingDir.Name != null)
            {
                var nsText = usingDir.Name.ToString();
                if (IsBlockedNamespace(nsText))
                {
                    var span = usingDir.GetLocation().GetLineSpan();
                    violations.Add(new DiagnosticDto(
                        span.StartLinePosition.Line + 1,
                        span.StartLinePosition.Character + 1,
                        "Error",
                        $"Namespace '{nsText}' is not permitted in the sandbox.",
                        "SEC001"
                    ));
                }
                continue;
            }

            if (node is IdentifierNameSyntax or GenericNameSyntax)
            {
                var symbol = model.GetSymbolInfo(node).Symbol;
                if (symbol == null) continue;

                var containingNs = symbol.ContainingNamespace?.ToDisplayString();
                if (!string.IsNullOrEmpty(containingNs) && IsBlockedNamespace(containingNs))
                {
                    var span = node.GetLocation().GetLineSpan();
                    violations.Add(new DiagnosticDto(
                        span.StartLinePosition.Line + 1,
                        span.StartLinePosition.Character + 1,
                        "Error",
                        $"Access to namespace '{containingNs}' is restricted in the sandbox.",
                        "SEC002"
                    ));
                    continue;
                }

                var containingType = (symbol as INamedTypeSymbol ?? symbol.ContainingType)?.ToDisplayString();
                if (!string.IsNullOrEmpty(containingType) && _blockedTypeNames.Contains(containingType))
                {
                    var span = node.GetLocation().GetLineSpan();
                    violations.Add(new DiagnosticDto(
                        span.StartLinePosition.Line + 1,
                        span.StartLinePosition.Character + 1,
                        "Error",
                        $"Access to type '{containingType}' is restricted in the sandbox.",
                        "SEC003"
                    ));
                }
            }
        }

        return violations
            .GroupBy(v => (v.Line, v.Message))
            .Select(g => g.First())
            .ToList();
    }

    private static bool IsBlockedNamespace(string ns)
    {
        foreach (var blocked in _blockedNamespaces)
        {
            if (ns.Equals(blocked, StringComparison.Ordinal) ||
                ns.StartsWith(blocked + ".", StringComparison.Ordinal))
            {
                return true;
            }
        }
        return false;
    }

    private object[] PrepareArguments(List<string> paramNames)
    {
        var args = new List<object>();
        foreach (var p in paramNames)
        {
            switch (p.ToLowerInvariant())
            {
                case "products":
                    args.Add(SeedData.Products);
                    break;
                case "categories":
                    args.Add(SeedData.Categories);
                    break;
                case "customers":
                    args.Add(SeedData.Customers);
                    break;
                case "orders":
                    args.Add(SeedData.Orders);
                    break;
                case "orderitems":
                    args.Add(SeedData.OrderItems);
                    break;
                default:
                    throw new ArgumentException($"Unknown parameter: {p}");
            }
        }
        return args.ToArray();
    }

    private object? ExecuteIsolated(string code, object[] args)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(code);
        var compilation = CSharpCompilation.Create(
            assemblyName: $"RefCode_{Guid.NewGuid():N}",
            syntaxTrees: new[] { syntaxTree },
            references: _cachedReferences.Value,
            options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, optimizationLevel: OptimizationLevel.Release)
        );

        using var ms = new MemoryStream();
        var emit = compilation.Emit(ms);
        if (!emit.Success)
        {
            var errors = string.Join("; ", emit.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Select(d => d.GetMessage()));
            throw new InvalidOperationException($"Failed to compile reference solution: {errors}");
        }

        return ExecuteBytesInIsolatedContext(ms.ToArray(), args);
    }

    private object? ExecuteBytesInIsolatedContext(byte[] assemblyBytes, object[] args)
    {
        var alc = new CollectibleUserAssemblyLoadContext();
        try
        {
            using var stream = new MemoryStream(assemblyBytes);
            var asm = alc.LoadFromStream(stream);
            var rawResult = InvokeMethod(asm, "Solve", args);
            return MaterializeForOutput(rawResult);
        }
        finally
        {
            alc.Unload();
        }
    }

    private object? InvokeMethod(Assembly asm, string methodName, object[] args)
    {
        var targetType = asm.GetTypes().FirstOrDefault(t => t.GetMethod(methodName) != null)
            ?? throw new InvalidOperationException($"Could not find a class containing a '{methodName}' method.");

        var method = targetType.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance)
            ?? throw new InvalidOperationException($"Method '{methodName}' not found.");

        object? instance = method.IsStatic ? null : Activator.CreateInstance(targetType);
        return method.Invoke(instance, args);
    }

    private object? MaterializeForOutput(object? obj)
    {
        if (obj == null) return null;
        if (obj is string) return obj;

        if (obj is IEnumerable enumerable)
        {
            var list = new List<object?>();
            int count = 0;
            foreach (var item in enumerable)
            {
                if (++count > MaxOutputItems)
                    throw new InvalidOperationException($"Sequence exceeded maximum output limit of {MaxOutputItems} items.");
                list.Add(item);
            }
            return list;
        }

        return obj;
    }
}
