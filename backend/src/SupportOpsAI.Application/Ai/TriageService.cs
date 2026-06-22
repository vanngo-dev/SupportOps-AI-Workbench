using SupportOpsAI.Contracts;

namespace SupportOpsAI.Application.Ai;

public sealed class TriageService(ITicketService ticketService, IAiProvider aiProvider) : ITriageService
{
    public async Task<TriageResultDto> TriageTicketAsync(string ticketId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ticketId);

        var ticket = await ticketService.GetTicketAsync(ticketId, cancellationToken);
        if (ticket is null)
        {
            throw new KeyNotFoundException($"Ticket '{ticketId}' was not found.");
        }

        return await aiProvider.TriageAsync(ticket, cancellationToken);
    }
}
