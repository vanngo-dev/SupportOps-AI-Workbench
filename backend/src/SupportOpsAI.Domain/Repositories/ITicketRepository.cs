using SupportOpsAI.Domain.Entities;

namespace SupportOpsAI.Domain.Repositories;

public interface ITicketRepository
{
    Task SaveAsync(Ticket ticket, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Ticket>> ListAsync(CancellationToken cancellationToken = default);

    Task<Ticket?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
}
