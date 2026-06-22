using System.Text.Json;
using Xunit;
using SupportOpsAI.Application;
using SupportOpsAI.Application.Ai;
using SupportOpsAI.Contracts;
using SupportOpsAI.Infrastructure.Ai;
using SupportOpsAI.Infrastructure.Rag;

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

public sealed class MockAiProviderTests
{
    private readonly MockAiProvider _provider = new();

    [Fact]
    public async Task WrongItemTicketClassifiesAsOrderIssue()
    {
        var result = await _provider.TriageAsync(CreateTicket(
            subject: "I received the wrong item",
            body: "The item in the box is not what I ordered."));

        Assert.Equal("order_issue", result.Category);
    }

    [Fact]
    public async Task UrgentTicketGetsUrgentPriority()
    {
        var result = await _provider.TriageAsync(CreateTicket(
            subject: "Urgent refund needed",
            body: "Please help asap with this duplicate charge."));

        Assert.Equal("urgent", result.Priority);
    }

    [Fact]
    public async Task MissingOrderIssueInformationIncludesOrderNumber()
    {
        var result = await _provider.TriageAsync(CreateTicket(
            subject: "Wrong item",
            body: "I received a different item and need a replacement."));

        Assert.Contains("order_number", result.MissingInformation);
    }

    [Fact]
    public async Task DraftReplyIsProfessionalAndConcise()
    {
        var citations = new[]
        {
            new CitationDto("knowledge-wrong-item-policy", "Wrong Item Policy", "Collect the order number.", 0.92)
        };

        var reply = await _provider.DraftReplyAsync(CreateTicket(
            subject: "Wrong item",
            body: "I received a different item."), citations);

        Assert.StartsWith("Hi Avery, thanks for reaching out.", reply.Body);
        Assert.Contains("Wrong Item Policy", reply.Citations.Select(citation => citation.Title));
        Assert.True(reply.Body.Length < 500);
    }

    private static TicketDto CreateTicket(string subject, string body)
    {
        return new TicketDto(
            "ticket-1",
            "EXT-1",
            "Avery",
            "avery@example.com",
            subject,
            body,
            "open",
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow);
    }
}

public sealed class MockRagProviderTests
{
    private readonly MockRagProvider _provider = new();

    [Fact]
    public async Task RefundSearchCitesRefundPolicy()
    {
        var citations = await _provider.SearchAsync("Customer wants a refund and return.");

        Assert.Contains(citations, citation => citation.Title == "Refund Policy");
    }

    [Fact]
    public async Task ShippingSearchCitesShippingPolicy()
    {
        var citations = await _provider.SearchAsync("Shipment is delayed and tracking has not updated.");

        Assert.Contains(citations, citation => citation.Title == "Shipping Policy");
    }
}

public sealed class DraftReplyServiceTests
{
    [Fact]
    public async Task DraftReplyIncludesAvailableCitations()
    {
        var ticket = new TicketDto(
            "ticket-1",
            "EXT-1",
            "Avery",
            "avery@example.com",
            "Refund requested",
            "I would like a refund for order SO-1001.",
            "open",
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow);
        var service = new DraftReplyService(new StubTicketService(ticket), new MockRagProvider(), new MockAiProvider());

        var reply = await service.DraftReplyAsync(ticket.Id);

        Assert.Contains(reply.Citations, citation => citation.Title == "Refund Policy");
        Assert.Contains("thanks for reaching out", reply.Body);
    }

    private sealed class StubTicketService(TicketDto ticket) : ITicketService
    {
        public Task<ImportTicketsResponse> ImportTicketsAsync(ImportTicketsRequest request, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public Task<IReadOnlyList<TicketSummaryDto>> ListTicketsAsync(CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public Task<TicketDto?> GetTicketAsync(string id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<TicketDto?>(id == ticket.Id ? ticket : null);
        }
    }
}
