# Interface Contract

Status: frozen for `v0.1-contract-anchor`.

Application interfaces are owned by `SupportOpsAI.Application`. Implementations belong in `SupportOpsAI.Infrastructure` or feature-owned application folders.

## ITicketService

Owns ticket import and lookup use cases.

```csharp
Task<ImportTicketsResponse> ImportTicketsAsync(ImportTicketsRequest request, CancellationToken cancellationToken = default);
Task<IReadOnlyList<TicketSummaryDto>> ListTicketsAsync(CancellationToken cancellationToken = default);
Task<TicketDto?> GetTicketAsync(string id, CancellationToken cancellationToken = default);
```

## IKnowledgeService

Owns knowledge document creation and listing.

```csharp
Task<CreateKnowledgeDocumentResponse> CreateKnowledgeDocumentAsync(CreateKnowledgeDocumentRequest request, CancellationToken cancellationToken = default);
Task<IReadOnlyList<KnowledgeDocumentDto>> ListKnowledgeDocumentsAsync(CancellationToken cancellationToken = default);
```

## ITriageService

Owns ticket triage orchestration.

```csharp
Task<TriageResultDto> TriageTicketAsync(string ticketId, CancellationToken cancellationToken = default);
```

## IDraftReplyService

Owns draft reply orchestration.

```csharp
Task<DraftReplyDto> DraftReplyAsync(string ticketId, CancellationToken cancellationToken = default);
```

## IEvaluationService

Owns local evaluation execution.

```csharp
Task<RunEvaluationsResponse> RunEvaluationsAsync(CancellationToken cancellationToken = default);
```

## IPiiRedactor

Owns sensitive-data detection and redaction.

```csharp
Task<RedactionResultDto> RedactAsync(RedactionRequest request, CancellationToken cancellationToken = default);
```

## IAiProvider

Owns AI classification and reply generation provider behavior.

```csharp
Task<TriageResultDto> TriageAsync(TicketDto ticket, CancellationToken cancellationToken = default);
Task<DraftReplyDto> DraftReplyAsync(TicketDto ticket, IReadOnlyList<CitationDto> citations, CancellationToken cancellationToken = default);
```

## IRagProvider

Owns retrieval behavior for knowledge citations.

```csharp
Task<IReadOnlyList<CitationDto>> SearchAsync(string query, CancellationToken cancellationToken = default);
```

## Dependency Injection

Application and Infrastructure expose extension methods:

```csharp
IServiceCollection AddSupportOpsApplication(this IServiceCollection services);
IServiceCollection AddSupportOpsInfrastructure(this IServiceCollection services, IConfiguration configuration);
```
