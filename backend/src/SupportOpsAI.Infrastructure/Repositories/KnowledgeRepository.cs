using Microsoft.EntityFrameworkCore;
using SupportOpsAI.Domain.Entities;
using SupportOpsAI.Domain.Repositories;
using SupportOpsAI.Infrastructure.Persistence;

namespace SupportOpsAI.Infrastructure.Repositories;

public sealed class KnowledgeRepository : IKnowledgeRepository
{
    private readonly SupportOpsDbContext _dbContext;

    public KnowledgeRepository(SupportOpsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SaveAsync(KnowledgeDocument document, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);

        await _dbContext.Database.EnsureCreatedAsync(cancellationToken);
        var existing = await _dbContext.KnowledgeDocuments.FindAsync([document.Id], cancellationToken);

        if (existing is null)
        {
            await _dbContext.KnowledgeDocuments.AddAsync(document, cancellationToken);
        }
        else
        {
            _dbContext.Entry(existing).State = EntityState.Detached;
            _dbContext.KnowledgeDocuments.Update(document);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<KnowledgeDocument>> ListAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.EnsureCreatedAsync(cancellationToken);

        return await _dbContext.KnowledgeDocuments
            .AsNoTracking()
            .OrderBy(document => document.CreatedAt)
            .ThenBy(document => document.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<KnowledgeDocument?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Value is required.", nameof(id));
        }

        await _dbContext.Database.EnsureCreatedAsync(cancellationToken);

        return await _dbContext.KnowledgeDocuments
            .AsNoTracking()
            .FirstOrDefaultAsync(document => document.Id == id, cancellationToken);
    }
}
