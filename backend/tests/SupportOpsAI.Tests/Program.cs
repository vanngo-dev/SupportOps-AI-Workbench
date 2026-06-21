using System.Text.Json;
using Xunit;

namespace SupportOpsAI.Tests;

public sealed class EvaluationFixtureTests
{
    private static readonly HashSet<string> RequiredCaseIds = new(StringComparer.Ordinal)
    {
        "eval-wrong-item-triage",
        "eval-refund-triage",
        "eval-shipping-triage",
        "eval-helpful-draft-reply",
        "eval-citations-present",
        "eval-pii-redaction"
    };

    [Fact]
    public void SampleEvaluationCasesCoverRequiredScenarios()
    {
        using var document = LoadEvaluationCases();
        var cases = document.RootElement.EnumerateArray().ToArray();

        Assert.True(cases.Length >= RequiredCaseIds.Count);

        var ids = cases.Select(testCase => GetRequiredString(testCase, "id")).ToHashSet(StringComparer.Ordinal);
        Assert.True(RequiredCaseIds.IsSubsetOf(ids), $"Expected case IDs: {string.Join(", ", RequiredCaseIds)}. Actual: {string.Join(", ", ids)}.");
    }

    [Fact]
    public void SampleEvaluationCasesHaveStableShape()
    {
        using var document = LoadEvaluationCases();
        var ids = new HashSet<string>(StringComparer.Ordinal);

        foreach (var testCase in document.RootElement.EnumerateArray())
        {
            var id = GetRequiredString(testCase, "id");

            Assert.True(ids.Add(id), $"Duplicate evaluation case id '{id}'.");
            Assert.False(string.IsNullOrWhiteSpace(GetRequiredString(testCase, "name")));
            Assert.False(string.IsNullOrWhiteSpace(GetRequiredString(testCase, "input")));
            Assert.Contains(
                GetRequiredString(testCase, "type"),
                new[] { "triage", "draft_reply", "redaction" });
            Assert.Equal(JsonValueKind.Object, testCase.GetProperty("expected").ValueKind);
        }
    }

    [Theory]
    [InlineData("eval-wrong-item-triage", "order_issue", "normal")]
    [InlineData("eval-refund-triage", "refund", "normal")]
    [InlineData("eval-shipping-triage", "shipping", "normal")]
    public void TriageCasesDeclareCategoryPriorityAndConfidence(string id, string category, string priority)
    {
        var testCase = FindCase(id);
        var expected = testCase.GetProperty("expected");

        Assert.Equal("triage", GetRequiredString(testCase, "type"));
        Assert.Equal(category, GetRequiredString(expected, "category"));
        Assert.Equal(priority, GetRequiredString(expected, "priority"));
        Assert.True(expected.GetProperty("minimumConfidence").GetDouble() >= 0.7);
        Assert.NotEmpty(GetStringArray(expected, "summaryContains"));
    }

    [Fact]
    public void DraftReplyCaseRequiresHelpfulAnswerWithoutPii()
    {
        var testCase = FindCase("eval-helpful-draft-reply");
        var expected = testCase.GetProperty("expected");

        Assert.Equal("draft_reply", GetRequiredString(testCase, "type"));
        Assert.Contains("replacement", GetStringArray(expected, "bodyContains"));
        Assert.Contains("return instructions", GetStringArray(expected, "bodyContains"));
        Assert.Contains("avery@example.com", GetStringArray(expected, "bodyDoesNotContain"));
        Assert.NotEmpty(testCase.GetProperty("knowledge").EnumerateArray());
    }

    [Fact]
    public void CitationCaseRequiresAtLeastOneNamedCitation()
    {
        var testCase = FindCase("eval-citations-present");
        var expected = testCase.GetProperty("expected");

        Assert.Equal("draft_reply", GetRequiredString(testCase, "type"));
        Assert.True(expected.GetProperty("minimumCitationCount").GetInt32() >= 1);
        Assert.Contains("Refund Policy", GetStringArray(expected, "citationTitles"));
    }

    [Fact]
    public void PiiRedactionCaseRequiresReplacementTokensAndDetectedTypes()
    {
        var testCase = FindCase("eval-pii-redaction");
        var expected = testCase.GetProperty("expected");

        Assert.Equal("redaction", GetRequiredString(testCase, "type"));
        Assert.Contains("[EMAIL]", GetStringArray(expected, "redactedContains"));
        Assert.Contains("[PHONE]", GetStringArray(expected, "redactedContains"));
        Assert.Contains("[ORDER_NUMBER]", GetStringArray(expected, "redactedContains"));
        Assert.Contains("email", GetStringArray(expected, "detectedTypes"));
        Assert.Contains("phone", GetStringArray(expected, "detectedTypes"));
        Assert.Contains("order_number", GetStringArray(expected, "detectedTypes"));
        Assert.Contains("avery@example.com", GetStringArray(expected, "redactedDoesNotContain"));
        Assert.Contains("555-010-2200", GetStringArray(expected, "redactedDoesNotContain"));
        Assert.Contains("SO-1001", GetStringArray(expected, "redactedDoesNotContain"));
        Assert.Equal(3, expected.GetProperty("replacementCount").GetInt32());
    }

    private static JsonDocument LoadEvaluationCases()
    {
        var path = FindRepoFile("data/sample_eval_cases.json");
        return JsonDocument.Parse(File.ReadAllText(path));
    }

    private static JsonElement FindCase(string id)
    {
        using var document = LoadEvaluationCases();

        foreach (var testCase in document.RootElement.EnumerateArray())
        {
            if (StringComparer.Ordinal.Equals(GetRequiredString(testCase, "id"), id))
            {
                return testCase.Clone();
            }
        }

        throw new InvalidOperationException($"Could not find evaluation case '{id}'.");
    }

    private static string FindRepoFile(string relativePath)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException($"Could not find '{relativePath}' from '{AppContext.BaseDirectory}'.");
    }

    private static string GetRequiredString(JsonElement element, string propertyName)
    {
        Assert.True(element.TryGetProperty(propertyName, out var property), $"Missing '{propertyName}'.");
        Assert.Equal(JsonValueKind.String, property.ValueKind);
        return property.GetString() ?? string.Empty;
    }

    private static IReadOnlyList<string> GetStringArray(JsonElement element, string propertyName)
    {
        Assert.True(element.TryGetProperty(propertyName, out var property), $"Missing '{propertyName}'.");
        Assert.Equal(JsonValueKind.Array, property.ValueKind);
        return property.EnumerateArray().Select(item => item.GetString() ?? string.Empty).ToArray();
    }
}
