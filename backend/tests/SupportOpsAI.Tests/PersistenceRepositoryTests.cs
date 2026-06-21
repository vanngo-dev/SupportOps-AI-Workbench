using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using SupportOpsAI.Domain.Entities;
using SupportOpsAI.Infrastructure.Persistence;
using SupportOpsAI.Infrastructure.Repositories;
using Xunit;

namespace SupportOpsAI.Tests;

public sealed class PersistenceRepositoryTests
{
    [StorageFact]
    public async Task TicketRepositorySavesTicket()
    {
        await WithDatabaseAsync(async databasePath =>
        {
            await using var dbContext = CreateContext(databasePath);
            var repository = new TicketRepository(dbContext);
            var ticket = CreateTicket("ticket-1", "external-1", DateTimeOffset.Parse("2026-01-02T03:04:05Z"));

            await repository.SaveAsync(ticket);

            var saved = await dbContext.Tickets.AsNoTracking().SingleAsync();
            Assert.Equal("ticket-1", saved.Id);
            Assert.Equal("external-1", saved.ExternalId);
            Assert.Equal("open", saved.Status);
        });
    }

    [StorageFact]
    public async Task TicketRepositoryListsTickets()
    {
        await WithDatabaseAsync(async databasePath =>
        {
            await using var dbContext = CreateContext(databasePath);
            var repository = new TicketRepository(dbContext);

            await repository.SaveAsync(CreateTicket("ticket-2", "external-2", DateTimeOffset.Parse("2026-01-03T00:00:00Z")));
            await repository.SaveAsync(CreateTicket("ticket-1", "external-1", DateTimeOffset.Parse("2026-01-02T00:00:00Z")));

            var tickets = await repository.ListAsync();

            Assert.Collection(
                tickets,
                ticket => Assert.Equal("ticket-1", ticket.Id),
                ticket => Assert.Equal("ticket-2", ticket.Id));
        });
    }

    [StorageFact]
    public async Task TicketRepositoryGetsTicketById()
    {
        await WithDatabaseAsync(async databasePath =>
        {
            await using var dbContext = CreateContext(databasePath);
            var repository = new TicketRepository(dbContext);

            await repository.SaveAsync(CreateTicket("ticket-1", "external-1", DateTimeOffset.Parse("2026-01-02T00:00:00Z")));

            var ticket = await repository.GetByIdAsync("ticket-1");

            Assert.NotNull(ticket);
            Assert.Equal("Customer ticket-1", ticket.CustomerName);
            Assert.Equal("customer-ticket-1@example.com", ticket.Email);
        });
    }

    [StorageFact]
    public async Task KnowledgeRepositorySavesKnowledgeDocument()
    {
        await WithDatabaseAsync(async databasePath =>
        {
            await using var dbContext = CreateContext(databasePath);
            var repository = new KnowledgeRepository(dbContext);
            var document = CreateKnowledgeDocument("doc-1", "Returns", ["returns", "policy"]);

            await repository.SaveAsync(document);

            var saved = await dbContext.KnowledgeDocuments.AsNoTracking().SingleAsync();
            Assert.Equal("doc-1", saved.Id);
            Assert.Equal("Returns", saved.Title);
            Assert.Equal(["returns", "policy"], saved.Tags);
        });
    }

    [StorageFact]
    public async Task KnowledgeRepositoryListsKnowledgeDocuments()
    {
        await WithDatabaseAsync(async databasePath =>
        {
            await using var dbContext = CreateContext(databasePath);
            var repository = new KnowledgeRepository(dbContext);

            await repository.SaveAsync(CreateKnowledgeDocument("doc-2", "Shipping", ["shipping"]));
            await repository.SaveAsync(CreateKnowledgeDocument("doc-1", "Refunds", ["refund"]));

            var documents = await repository.ListAsync();

            Assert.Collection(
                documents,
                document => Assert.Equal("doc-1", document.Id),
                document => Assert.Equal("doc-2", document.Id));
        });
    }

    [StorageFact]
    public async Task EvaluationRepositorySavesEvaluationResult()
    {
        await WithDatabaseAsync(async databasePath =>
        {
            await using var dbContext = CreateContext(databasePath);
            var repository = new EvaluationRepository(dbContext);
            var result = new EvaluationResult(
                "result-1",
                "case-1",
                "Refund policy response",
                passed: true,
                score: 0.94,
                notes: "Draft included the required refund policy citation.",
                createdAt: DateTimeOffset.Parse("2026-01-02T00:00:00Z"));

            await repository.SaveAsync(result);

            var saved = await repository.GetByIdAsync("result-1");
            Assert.NotNull(saved);
            Assert.True(saved.Passed);
            Assert.Equal(0.94, saved.Score);
        });
    }

    [StorageFact]
    public async Task SupportOpsDbContextRoundTripsThroughSqlite()
    {
        await WithDatabaseAsync(async databasePath =>
        {
            await using (var dbContext = CreateContext(databasePath))
            {
                await dbContext.Database.EnsureCreatedAsync();
                dbContext.Tickets.Add(CreateTicket("ticket-1", "external-1", DateTimeOffset.Parse("2026-01-02T00:00:00Z")));
                dbContext.KnowledgeDocuments.Add(CreateKnowledgeDocument("doc-1", "Billing", ["billing", "invoices"]));
                dbContext.EvaluationResults.Add(new EvaluationResult(
                    "result-1",
                    "case-1",
                    "Billing answer",
                    passed: false,
                    score: 0.41,
                    notes: "The draft missed the invoice timeline.",
                    createdAt: DateTimeOffset.Parse("2026-01-04T00:00:00Z")));

                await dbContext.SaveChangesAsync();
            }

            await using var roundTripContext = CreateContext(databasePath);

            var ticket = await roundTripContext.Tickets.AsNoTracking().SingleAsync();
            var document = await roundTripContext.KnowledgeDocuments.AsNoTracking().SingleAsync();
            var result = await roundTripContext.EvaluationResults.AsNoTracking().SingleAsync();

            Assert.Equal("external-1", ticket.ExternalId);
            Assert.Equal(["billing", "invoices"], document.Tags);
            Assert.False(result.Passed);
            Assert.Equal(0.41, result.Score);
        });
    }

    private static SupportOpsDbContext CreateContext(string databasePath)
    {
        var options = new DbContextOptionsBuilder<SupportOpsDbContext>()
            .UseSqlite($"Data Source={databasePath};Pooling=False")
            .Options;

        return new SupportOpsDbContext(options);
    }

    private static Ticket CreateTicket(string id, string externalId, DateTimeOffset createdAt)
    {
        return new Ticket(
            id,
            externalId,
            $"Customer {id}",
            $"customer-{id}@example.com",
            $"Subject {id}",
            $"Body {id}",
            "open",
            createdAt,
            createdAt.AddMinutes(5));
    }

    private static KnowledgeDocument CreateKnowledgeDocument(string id, string title, IReadOnlyList<string> tags)
    {
        return new KnowledgeDocument(
            id,
            title,
            $"# {title}\n\nKnowledge content for {title}.",
            tags,
            DateTimeOffset.Parse(id == "doc-1" ? "2026-01-02T00:00:00Z" : "2026-01-03T00:00:00Z"));
    }

    private static async Task WithDatabaseAsync(Func<string, Task> test)
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"supportops-tests-{Guid.NewGuid():N}.db");

        try
        {
            await test(databasePath);
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            DeleteIfExists(databasePath);
            DeleteIfExists(databasePath + "-shm");
            DeleteIfExists(databasePath + "-wal");
        }
    }

    private static void DeleteIfExists(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}

public sealed class StorageFactAttribute : FactAttribute
{
    public StorageFactAttribute()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("SUPPORTOPS_RUN_SQLITE_TESTS"), "1", StringComparison.Ordinal))
        {
            Skip = "Set SUPPORTOPS_RUN_SQLITE_TESTS=1 to run SQLite repository tests outside constrained sandboxes.";
        }
    }
}
