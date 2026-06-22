using SupportOpsAI.Application.Evaluations;
using SupportOpsAI.Application.Knowledge;
using SupportOpsAI.Application.Tickets;
using SupportOpsAI.Contracts;
using SupportOpsAI.Domain.Entities;
using SupportOpsAI.Domain.Repositories;
using Xunit;

namespace SupportOpsAI.Tests;

public sealed class ApplicationServiceTests
{
    [Fact]
    public async Task TicketServiceImportsListsAndGetsTickets()
    {
        var repository = new InMemoryTicketRepository();
        var service = new TicketService(repository);
        var request = new ImportTicketsRequest(
            "tickets.csv",
            "external_id,customer_name,email,subject,body,created_at\nTCK-1001,Avery,avery@example.com,Wrong item,I received the wrong item,2026-06-01T09:15:00Z");

        var imported = await service.ImportTicketsAsync(request);
        var tickets = await service.ListTicketsAsync();
        var ticket = await service.GetTicketAsync(imported.Tickets[0].Id);

        Assert.Equal(1, imported.ImportedCount);
        Assert.Equal(0, imported.SkippedCount);
        Assert.Single(tickets);
        Assert.NotNull(ticket);
        Assert.Equal("TCK-1001", ticket.ExternalId);
    }

    [Fact]
    public async Task KnowledgeServiceCreatesAndListsDocuments()
    {
        var repository = new InMemoryKnowledgeRepository();
        var service = new KnowledgeService(repository);

        var created = await service.CreateKnowledgeDocumentAsync(new CreateKnowledgeDocumentRequest(
            "Refund Policy",
            "Customers may request a refund within 30 days.",
            ["refund", "policy"]));
        var documents = await service.ListKnowledgeDocumentsAsync();

        Assert.StartsWith("knowledge-", created.Document.Id);
        Assert.Single(documents);
        Assert.Equal("Refund Policy", documents[0].Title);
    }

    [Fact]
    public async Task EvaluationServiceReturnsPersistedLocalResults()
    {
        var repository = new InMemoryEvaluationRepository();
        var service = new EvaluationService(repository);

        var response = await service.RunEvaluationsAsync();
        var persisted = await repository.ListAsync();

        Assert.Equal(6, response.Passed);
        Assert.Equal(0, response.Failed);
        Assert.Equal(6, persisted.Count);
    }

    private sealed class InMemoryTicketRepository : ITicketRepository
    {
        private readonly Dictionary<string, Ticket> _tickets = new(StringComparer.Ordinal);

        public Task SaveAsync(Ticket ticket, CancellationToken cancellationToken = default)
        {
            _tickets[ticket.Id] = ticket;
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Ticket>> ListAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<Ticket>>(_tickets.Values.ToArray());
        }

        public Task<Ticket?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            _tickets.TryGetValue(id, out var ticket);
            return Task.FromResult(ticket);
        }
    }

    private sealed class InMemoryKnowledgeRepository : IKnowledgeRepository
    {
        private readonly Dictionary<string, KnowledgeDocument> _documents = new(StringComparer.Ordinal);

        public Task SaveAsync(KnowledgeDocument document, CancellationToken cancellationToken = default)
        {
            _documents[document.Id] = document;
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<KnowledgeDocument>> ListAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<KnowledgeDocument>>(_documents.Values.ToArray());
        }

        public Task<KnowledgeDocument?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            _documents.TryGetValue(id, out var document);
            return Task.FromResult(document);
        }
    }

    private sealed class InMemoryEvaluationRepository : IEvaluationRepository
    {
        private readonly Dictionary<string, EvaluationResult> _results = new(StringComparer.Ordinal);

        public Task SaveAsync(EvaluationResult result, CancellationToken cancellationToken = default)
        {
            _results[result.Id] = result;
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<EvaluationResult>> ListAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<EvaluationResult>>(_results.Values.ToArray());
        }

        public Task<EvaluationResult?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            _results.TryGetValue(id, out var result);
            return Task.FromResult(result);
        }
    }
}
