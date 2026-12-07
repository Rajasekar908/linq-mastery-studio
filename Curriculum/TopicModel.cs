using System;
using System.Collections.Generic;

namespace LinqMastery.Curriculum;

public record Topic(
    string Id,
    string Category,
    string Title,
    string Difficulty, // "Beginner", "Intermediate", "Advanced"
    string Summary,
    string TheoryMarkdown,
    string ProblemMarkdown,
    string AvailableDataDescription,
    string StarterCode,
    string SolutionCode,
    List<string> Hints,
    List<string> ParameterNames, // e.g. ["products"], ["customers", "orders"], etc.
    string SummaryThanglish = "",
    string TheoryMarkdownThanglish = "",
    string ProblemMarkdownThanglish = "",
    List<string>? HintsThanglish = null
);
