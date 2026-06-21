using Microsoft.EntityFrameworkCore;
using SupportOpsAI.Domain.Entities;
using SupportOpsAI.Domain.Repositories;
using SupportOpsAI.Infrastructure.Persistence;

namespace SupportOpsAI.Infrastructure.Repositories;

public sealed class TicketRepository : ITicketRepository
{
    private readonly SupportOpsDbContext _dbContext;

    public TicketRepository(SupportOpsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SaveAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ticket);

        await _dbContext.Database.EnsureCreatedAsync(cancellationToken);
        var existing = await _dbContext.Tickets.FindAsync([ticket.Id], cancellationToken);

        if (existing is null)
        {
            await _dbContext.Tickets.AddAsync(ticket, cancellationToken);
        }
        else
        {
            _dbContext.Entry(existing).State = EntityState.Detached;
            _dbContext.Tickets.Update(ticket);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Ticket>> ListAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.EnsureCreatedAsync(cancellationToken);

        return await _dbContext.Tickets
            .AsNoTracking()
            .OrderBy(ticket => ticket.CreatedAt)
            .ThenBy(ticket => ticket.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Ticket?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Value is required.", nameof(id));
        }

        await _dbContext.Database.EnsureCreatedAsync(cancellationToken);

        return await _dbContext.Tickets
            .AsNoTracking()
            .FirstOrDefaultAsync(ticket => ticket.Id == id, cancellationToken);
    }
}
