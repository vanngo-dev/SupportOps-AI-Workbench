using SupportOpsAI.Contracts;

namespace SupportOpsAI.Application;

public interface ITicketService
{
    Task<ImportTicketsResponse> ImportTicketsAsync(ImportTicketsRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TicketSummaryDto>> ListTicketsAsync(CancellationToken cancellationToken = default);

    Task<TicketDto?> GetTicketAsync(string id, CancellationToken cancellationToken = default);
}

public interface IKnowledgeService
{
    Task<CreateKnowledgeDocumentResponse> CreateKnowledgeDocumentAsync(CreateKnowledgeDocumentRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KnowledgeDocumentDto>> ListKnowledgeDocumentsAsync(CancellationToken cancellationToken = default);
}

public interface ITriageService
{
    Task<TriageResultDto> TriageTicketAsync(string ticketId, CancellationToken cancellationToken = default);
}

public interface IDraftReplyService
{
    Task<DraftReplyDto> DraftReplyAsync(string ticketId, CancellationToken cancellationToken = default);
}

public interface IEvaluationService
{
    Task<RunEvaluationsResponse> RunEvaluationsAsync(CancellationToken cancellationToken = default);
}

public interface IPiiRedactor
{
    Task<RedactionResultDto> RedactAsync(RedactionRequest request, CancellationToken cancellationToken = default);
}

public interface IAiProvider
{
    Task<TriageResultDto> TriageAsync(TicketDto ticket, CancellationToken cancellationToken = default);

    Task<DraftReplyDto> DraftReplyAsync(TicketDto ticket, IReadOnlyList<CitationDto> citations, CancellationToken cancellationToken = default);
}

public interface IRagProvider
{
    Task<IReadOnlyList<CitationDto>> SearchAsync(string query, CancellationToken cancellationToken = default);
}
