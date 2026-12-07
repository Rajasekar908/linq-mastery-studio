using System;
using System.Linq;
using LinqMastery.Curriculum;
using LinqMastery.Data;
using LinqMastery.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// If run with --test, execute self-test on all curriculum topics
if (args.Contains("--test"))
{
    Console.WriteLine("=================================================");
    Console.WriteLine("Running self-test on all LINQ Mastery topics...");
    Console.WriteLine("=================================================");
    var evaluator = new RoslynEvaluator();
    int passed = 0;
    int failed = 0;

    foreach (var topic in TopicRepository.GetAll())
    {
        Console.Write($"Testing [{topic.Id}] {topic.Title} ... ");
        var res = evaluator.Evaluate(topic, topic.SolutionCode);
        if (res.Success)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"PASS ({res.ExecutionTimeMs}ms)");
            Console.ResetColor();
            passed++;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"FAIL: {res.Message}");
            if (!string.IsNullOrEmpty(res.RuntimeError))
                Console.WriteLine($"  Runtime Error: {res.RuntimeError}");
            if (res.Diagnostics.Count > 0)
            {
                foreach (var d in res.Diagnostics)
                    Console.WriteLine($"  Diagnostic: Line {d.Line}: {d.Message}");
            }
            Console.ResetColor();
            failed++;
        }
    }

    Console.WriteLine("-------------------------------------------------");
    Console.WriteLine($"Results: {passed} passed, {failed} failed.");
    Console.WriteLine("=================================================");
    Environment.Exit(failed == 0 ? 0 : 1);
    return;
}

var builder = WebApplication.CreateBuilder(args);

// Respect cloud provider PORT env var (Render, Koyeb, Hugging Face, etc.)
var portEnv = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(portEnv) && string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ASPNETCORE_URLS")))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{portEnv}");
}

// Add services
builder.Services.AddSingleton<RoslynEvaluator>();
builder.Services.AddSingleton<ProgressStorageService>();

var app = builder.Build();

// In cloud/production deployments, each visitor's progress stays local to their own browser.
// Locally in Development, server-side user_progress.json is also enabled unless STORAGE_MODE=browser.
var storageModeEnv = Environment.GetEnvironmentVariable("STORAGE_MODE");
bool useServerDiskStorage = string.Equals(storageModeEnv, "disk", StringComparison.OrdinalIgnoreCase)
    || (app.Environment.IsDevelopment() && !string.Equals(storageModeEnv, "browser", StringComparison.OrdinalIgnoreCase));

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // Keep vendored Monaco/Marked cached for speed, but revalidate app HTML/CSS/JS immediately
        var reqPath = ctx.Context.Request.Path.Value ?? string.Empty;
        if (!reqPath.StartsWith("/vendor/", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.Headers["Cache-Control"] = "no-cache, must-revalidate";
        }
    }
});

// Health check endpoint for cloud hosts
app.MapGet("/healthz", () => Results.Ok(new { status = "healthy" }));

// App configuration for frontend
app.MapGet("/api/config", () => Results.Ok(new
{
    storageMode = useServerDiskStorage ? "disk" : "browser"
}));

// 1. Get all topics list
app.MapGet("/api/topics", () =>
{
    var topics = TopicRepository.GetAll().Select(t => new
    {
        t.Id,
        t.Category,
        t.Title,
        t.Difficulty,
        t.Summary
    });
    return Results.Ok(topics);
});

// 2. Get specific topic by ID
app.MapGet("/api/topics/{id}", (string id) =>
{
    var topic = TopicRepository.GetById(id);
    if (topic == null)
        return Results.NotFound(new { message = $"Topic '{id}' not found." });

    return Results.Ok(topic);
});

// 3. User Progress: Get from disk (only active in local disk mode)
app.MapGet("/api/progress", (ProgressStorageService storage) =>
{
    if (!useServerDiskStorage)
        return Results.Ok(new { storageMode = "browser" });

    return Results.Ok(storage.GetProgress());
});

// 4. User Progress: Save code to disk (only active in local disk mode)
app.MapPost("/api/progress/save", (SaveCodeRequest req, ProgressStorageService storage) =>
{
    if (!useServerDiskStorage)
        return Results.Ok(new { saved = false, storageMode = "browser" });

    if (string.IsNullOrWhiteSpace(req.TopicId))
        return Results.BadRequest(new { message = "TopicId is required." });

    storage.SaveTopicCode(req.TopicId, req.Code ?? string.Empty);
    return Results.Ok(new { saved = true, storageMode = "disk" });
});

// 4b. User Progress: Toggle completed state on disk (only active in local disk mode)
app.MapPost("/api/progress/toggle", (ToggleCompletedRequest req, ProgressStorageService storage) =>
{
    if (!useServerDiskStorage)
        return Results.Ok(new { saved = false, storageMode = "browser" });

    if (string.IsNullOrWhiteSpace(req.TopicId))
        return Results.BadRequest(new { message = "TopicId is required." });

    storage.SetCompleted(req.TopicId, req.Completed);
    return Results.Ok(new { saved = true, storageMode = "disk" });
});

// 5. Evaluate user code
app.MapPost("/api/evaluate", (EvaluateRequest req, RoslynEvaluator evaluator, ProgressStorageService storage) =>
{
    if (string.IsNullOrWhiteSpace(req.TopicId) || string.IsNullOrWhiteSpace(req.Code))
        return Results.BadRequest(new { message = "TopicId and Code are required." });

    var topic = TopicRepository.GetById(req.TopicId);
    if (topic == null)
        return Results.NotFound(new { message = $"Topic '{req.TopicId}' not found." });

    var result = evaluator.Evaluate(topic, req.Code);

    if (useServerDiskStorage)
    {
        if (result.Success)
            storage.MarkCompleted(req.TopicId, req.Code);
        else
            storage.SaveTopicCode(req.TopicId, req.Code);
    }

    return Results.Ok(result);
});

// 6. Get business models info
app.MapGet("/api/models", () =>
{
    var models = new[]
    {
        new
        {
            Name = "Customer",
            Description = "Represents a registered store customer.",
            Fields = new[]
            {
                new { Name = "Id", Type = "int" },
                new { Name = "Name", Type = "string" },
                new { Name = "Email", Type = "string" },
                new { Name = "Country", Type = "string" },
                new { Name = "Tier", Type = "string (Standard, Gold, Platinum)" },
                new { Name = "RegisteredAt", Type = "DateTime" }
            }
        },
        new
        {
            Name = "Product",
            Description = "Catalog item available for purchase.",
            Fields = new[]
            {
                new { Name = "Id", Type = "int" },
                new { Name = "Name", Type = "string" },
                new { Name = "CategoryId", Type = "int" },
                new { Name = "UnitPrice", Type = "decimal" },
                new { Name = "UnitsInStock", Type = "int" },
                new { Name = "IsDiscontinued", Type = "bool" }
            }
        },
        new
        {
            Name = "Category",
            Description = "Department classification for products.",
            Fields = new[]
            {
                new { Name = "Id", Type = "int" },
                new { Name = "Name", Type = "string" },
                new { Name = "Department", Type = "string" }
            }
        },
        new
        {
            Name = "Order",
            Description = "Customer sales order.",
            Fields = new[]
            {
                new { Name = "Id", Type = "int" },
                new { Name = "CustomerId", Type = "int" },
                new { Name = "OrderDate", Type = "DateTime" },
                new { Name = "Status", Type = "string (Pending, Processing, Shipped, Delivered, Cancelled)" },
                new { Name = "ShippingCity", Type = "string" },
                new { Name = "TotalAmount", Type = "decimal" }
            }
        },
        new
        {
            Name = "OrderItem",
            Description = "Line item inside a sales order.",
            Fields = new[]
            {
                new { Name = "Id", Type = "int" },
                new { Name = "OrderId", Type = "int" },
                new { Name = "ProductId", Type = "int" },
                new { Name = "Quantity", Type = "int" },
                new { Name = "UnitPrice", Type = "decimal" },
                new { Name = "Discount", Type = "decimal" }
            }
        }
    };
    return Results.Ok(models);
});

// 7. Preview seed data
app.MapGet("/api/seed-data", () =>
{
    return Results.Ok(new
    {
        Categories = SeedData.Categories,
        Products = SeedData.Products,
        Customers = SeedData.Customers,
        Orders = SeedData.Orders,
        OrderItems = SeedData.OrderItems
    });
});

app.Run();

public record EvaluateRequest(string TopicId, string Code);
public record SaveCodeRequest(string TopicId, string Code);
public record ToggleCompletedRequest(string TopicId, bool Completed);
