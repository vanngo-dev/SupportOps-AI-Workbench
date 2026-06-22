using SupportOpsAI.Contracts;

namespace SupportOpsAI.Application.Ai;

public sealed class DraftReplyService(
    ITicketService ticketService,
    IRagProvider ragProvider,
    IAiProvider aiProvider) : IDraftReplyService
{
    public async Task<DraftReplyDto> DraftReplyAsync(string ticketId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ticketId);

        var ticket = await ticketService.GetTicketAsync(ticketId, cancellationToken);
        if (ticket is null)
        {
            throw new KeyNotFoundException($"Ticket '{ticketId}' was not found.");
        }

        var query = $"{ticket.Subject} {ticket.Body}";
        var citations = await ragProvider.SearchAsync(query, cancellationToken);

        return await aiProvider.DraftReplyAsync(ticket, citations, cancellationToken);
    }
}
