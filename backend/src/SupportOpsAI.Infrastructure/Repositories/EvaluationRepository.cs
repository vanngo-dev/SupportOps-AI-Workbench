using Microsoft.EntityFrameworkCore;
using SupportOpsAI.Domain.Entities;
using SupportOpsAI.Domain.Repositories;
using SupportOpsAI.Infrastructure.Persistence;

namespace SupportOpsAI.Infrastructure.Repositories;

public sealed class EvaluationRepository : IEvaluationRepository
{
    private readonly SupportOpsDbContext _dbContext;

    public EvaluationRepository(SupportOpsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SaveAsync(EvaluationResult result, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(result);

        await _dbContext.Database.EnsureCreatedAsync(cancellationToken);
        var existing = await _dbContext.EvaluationResults.FindAsync([result.Id], cancellationToken);

        if (existing is null)
        {
            await _dbContext.EvaluationResults.AddAsync(result, cancellationToken);
        }
        else
        {
            _dbContext.Entry(existing).State = EntityState.Detached;
            _dbContext.EvaluationResults.Update(result);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<EvaluationResult>> ListAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.EnsureCreatedAsync(cancellationToken);

        return await _dbContext.EvaluationResults
            .AsNoTracking()
            .OrderBy(result => result.CreatedAt)
            .ThenBy(result => result.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<EvaluationResult?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Value is required.", nameof(id));
        }

        await _dbContext.Database.EnsureCreatedAsync(cancellationToken);

        return await _dbContext.EvaluationResults
            .AsNoTracking()
            .FirstOrDefaultAsync(result => result.Id == id, cancellationToken);
    }
}
