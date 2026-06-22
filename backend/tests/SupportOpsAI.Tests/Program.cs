using Xunit;
using SupportOpsAI.Application;
using SupportOpsAI.Application.Ai;
using SupportOpsAI.Contracts;
using SupportOpsAI.Infrastructure.Ai;
using SupportOpsAI.Infrastructure.Rag;

namespace SupportOpsAI.Tests;

public sealed class AnchorTests
{
    [Fact]
    public void AnchorPlaceholderPasses()
    {
        Assert.True(true);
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
