namespace SupportOpsAI.Contracts;

public sealed record HealthResponseDto(
    string Status,
    string Service,
    string Version);

public sealed record TicketDto(
    string Id,
    string ExternalId,
    string CustomerName,
    string Email,
    string Subject,
    string Body,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset ImportedAt);

public sealed record TicketSummaryDto(
    string Id,
    string ExternalId,
    string CustomerName,
    string Subject,
    string Status,
    DateTimeOffset CreatedAt);

public sealed record ImportTicketsRequest(
    string SourceName,
    string CsvContent);

public sealed record ImportTicketsResponse(
    int ImportedCount,
    int SkippedCount,
    IReadOnlyList<TicketSummaryDto> Tickets);

public sealed record KnowledgeDocumentDto(
    string Id,
    string Title,
    string Content,
    IReadOnlyList<string> Tags,
    DateTimeOffset CreatedAt);

public sealed record CreateKnowledgeDocumentRequest(
    string Title,
    string Content,
    IReadOnlyList<string> Tags);

public sealed record CreateKnowledgeDocumentResponse(
    KnowledgeDocumentDto Document);

public sealed record TriageResultDto(
    string TicketId,
    string Category,
    string Priority,
    string Summary,
    IReadOnlyList<string> MissingInformation,
    double Confidence,
    DateTimeOffset CreatedAt);

public sealed record DraftReplyDto(
    string TicketId,
    string Body,
    IReadOnlyList<CitationDto> Citations,
    DateTimeOffset CreatedAt);

public sealed record CitationDto(
    string DocumentId,
    string Title,
    string Excerpt,
    double RelevanceScore);

public sealed record EvaluationResultDto(
    string Id,
    string CaseId,
    string Name,
    bool Passed,
    double Score,
    string Notes,
    DateTimeOffset CreatedAt);

public sealed record RunEvaluationsResponse(
    string RunId,
    DateTimeOffset StartedAt,
    DateTimeOffset CompletedAt,
    int Passed,
    int Failed,
    IReadOnlyList<EvaluationResultDto> Results);

public sealed record RedactionRequest(
    string Text);

public sealed record RedactionResultDto(
    string RedactedText,
    IReadOnlyList<string> DetectedTypes,
    int ReplacementCount);

public sealed record ApiErrorResponse(
    string Code,
    string Message,
    IReadOnlyList<string> Details);

public sealed record ApiErrorEnvelope(
    ApiErrorResponse Error);
