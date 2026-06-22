using System.Text.Json;
using SupportOpsAI.Contracts;
using Xunit;

namespace SupportOpsAI.ContractTests;

public sealed class EvaluationContractTests
{
    [Fact]
    public void TriageResultUsesFrozenJsonShape()
    {
        var response = new TriageResultDto(
            TicketId: "ticket-1",
            Category: "order_issue",
            Priority: "normal",
            Summary: "Customer received the wrong item.",
            MissingInformation: ["order_number"],
            Confidence: 0.86,
            CreatedAt: DateTimeOffset.Parse("2026-06-20T12:00:00Z"));

        using var document = Serialize(response);
        var root = document.RootElement;

        Assert.Equal("ticket-1", root.GetProperty("ticketId").GetString());
        Assert.Equal("order_issue", root.GetProperty("category").GetString());
        Assert.Equal("normal", root.GetProperty("priority").GetString());
        Assert.Equal("Customer received the wrong item.", root.GetProperty("summary").GetString());
        Assert.Equal("order_number", root.GetProperty("missingInformation")[0].GetString());
        Assert.Equal(0.86, root.GetProperty("confidence").GetDouble(), precision: 2);
        Assert.Equal("2026-06-20T12:00:00+00:00", root.GetProperty("createdAt").GetString());
    }

    [Fact]
    public void DraftReplyUsesFrozenJsonShape()
    {
        var response = new DraftReplyDto(
            TicketId: "ticket-1",
            Body: "Thanks for reaching out. We will arrange a replacement.",
            Citations:
            [
                new CitationDto(
                    DocumentId: "knowledge-1",
                    Title: "Wrong Item Policy",
                    Excerpt: "When a customer receives the wrong item...",
                    RelevanceScore: 0.92)
            ],
            CreatedAt: DateTimeOffset.Parse("2026-06-20T12:00:00Z"));

        using var document = Serialize(response);
        var root = document.RootElement;
        var citation = root.GetProperty("citations")[0];

        Assert.Equal("ticket-1", root.GetProperty("ticketId").GetString());
        Assert.Contains("replacement", root.GetProperty("body").GetString(), StringComparison.OrdinalIgnoreCase);
        Assert.Equal("knowledge-1", citation.GetProperty("documentId").GetString());
        Assert.Equal("Wrong Item Policy", citation.GetProperty("title").GetString());
        Assert.Equal("When a customer receives the wrong item...", citation.GetProperty("excerpt").GetString());
        Assert.Equal(0.92, citation.GetProperty("relevanceScore").GetDouble(), precision: 2);
        Assert.Equal("2026-06-20T12:00:00+00:00", root.GetProperty("createdAt").GetString());
    }

    [Fact]
    public void RedactionResultUsesFrozenJsonShape()
    {
        var response = new RedactionResultDto(
            RedactedText: "Email [EMAIL] about order [ORDER_NUMBER].",
            DetectedTypes: ["email", "order_number"],
            ReplacementCount: 2);

        using var document = Serialize(response);
        var root = document.RootElement;

        Assert.Equal("Email [EMAIL] about order [ORDER_NUMBER].", root.GetProperty("redactedText").GetString());
        Assert.Equal("email", root.GetProperty("detectedTypes")[0].GetString());
        Assert.Equal("order_number", root.GetProperty("detectedTypes")[1].GetString());
        Assert.Equal(2, root.GetProperty("replacementCount").GetInt32());
    }

    [Fact]
    public void RunEvaluationsResponseUsesFrozenJsonShape()
    {
        var timestamp = DateTimeOffset.Parse("2026-06-20T12:00:03Z");
        var response = new RunEvaluationsResponse(
            RunId: "eval-run-1",
            StartedAt: DateTimeOffset.Parse("2026-06-20T12:00:00Z"),
            CompletedAt: timestamp,
            Passed: 5,
            Failed: 1,
            Results:
            [
                new EvaluationResultDto(
                    Id: "result-1",
                    CaseId: "eval-wrong-item-triage",
                    Name: "Wrong item ticket triage",
                    Passed: true,
                    Score: 1.0,
                    Notes: "Matched expected category and priority.",
                    CreatedAt: timestamp)
            ]);

        using var document = Serialize(response);
        var root = document.RootElement;
        var result = root.GetProperty("results")[0];

        Assert.Equal("eval-run-1", root.GetProperty("runId").GetString());
        Assert.Equal("2026-06-20T12:00:00+00:00", root.GetProperty("startedAt").GetString());
        Assert.Equal("2026-06-20T12:00:03+00:00", root.GetProperty("completedAt").GetString());
        Assert.Equal(5, root.GetProperty("passed").GetInt32());
        Assert.Equal(1, root.GetProperty("failed").GetInt32());
        Assert.Equal("result-1", result.GetProperty("id").GetString());
        Assert.Equal("eval-wrong-item-triage", result.GetProperty("caseId").GetString());
        Assert.True(result.GetProperty("passed").GetBoolean());
        Assert.Equal(1.0, result.GetProperty("score").GetDouble(), precision: 2);
        Assert.Equal("Matched expected category and priority.", result.GetProperty("notes").GetString());
        Assert.Equal("2026-06-20T12:00:03+00:00", result.GetProperty("createdAt").GetString());
    }

    private static JsonDocument Serialize<T>(T value)
    {
        var json = JsonSerializer.Serialize(value, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        return JsonDocument.Parse(json);
    }
}
