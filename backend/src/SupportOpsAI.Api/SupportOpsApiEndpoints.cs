using System.Text.Json;
using SupportOpsAI.Application;
using SupportOpsAI.Contracts;

namespace SupportOpsAI.Api;

public static class SupportOpsApiEndpoints
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static IEndpointRouteBuilder MapSupportOpsApiEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/health", GetHealth)
            .Produces<HealthResponseDto>();

        endpoints.MapPost("/tickets/import", ImportTicketsAsync)
            .Accepts<ImportTicketsRequest>("application/json")
            .Produces<ImportTicketsResponse>()
            .Produces<ApiErrorEnvelope>(StatusCodes.Status400BadRequest);

        endpoints.MapGet("/tickets", ListTicketsAsync)
            .Produces<IReadOnlyList<TicketSummaryDto>>();

        endpoints.MapGet("/tickets/{id}", GetTicketAsync)
            .Produces<TicketDto>()
            .Produces<ApiErrorEnvelope>(StatusCodes.Status400BadRequest)
            .Produces<ApiErrorEnvelope>(StatusCodes.Status404NotFound);

        endpoints.MapPost("/knowledge", CreateKnowledgeDocumentAsync)
            .Accepts<CreateKnowledgeDocumentRequest>("application/json")
            .Produces<CreateKnowledgeDocumentResponse>(StatusCodes.Status201Created)
            .Produces<ApiErrorEnvelope>(StatusCodes.Status400BadRequest);

        endpoints.MapGet("/knowledge", ListKnowledgeDocumentsAsync)
            .Produces<IReadOnlyList<KnowledgeDocumentDto>>();

        endpoints.MapPost("/tickets/{id}/triage", TriageTicketAsync)
            .Produces<TriageResultDto>()
            .Produces<ApiErrorEnvelope>(StatusCodes.Status400BadRequest)
            .Produces<ApiErrorEnvelope>(StatusCodes.Status404NotFound)
            .Produces<ApiErrorEnvelope>(StatusCodes.Status502BadGateway);

        endpoints.MapPost("/tickets/{id}/draft-reply", DraftReplyAsync)
            .Produces<DraftReplyDto>()
            .Produces<ApiErrorEnvelope>(StatusCodes.Status400BadRequest)
            .Produces<ApiErrorEnvelope>(StatusCodes.Status404NotFound)
            .Produces<ApiErrorEnvelope>(StatusCodes.Status502BadGateway);

        endpoints.MapPost("/security/redact", RedactAsync)
            .Accepts<RedactionRequest>("application/json")
            .Produces<RedactionResultDto>()
            .Produces<ApiErrorEnvelope>(StatusCodes.Status400BadRequest);

        endpoints.MapPost("/evals/run", RunEvaluationsAsync)
            .Produces<RunEvaluationsResponse>();

        endpoints.MapFallback(() => ApiErrors.ResourceNotFound("The requested endpoint was not found."))
            .Produces<ApiErrorEnvelope>(StatusCodes.Status404NotFound);

        return endpoints;
    }

    private static IResult GetHealth()
    {
        return Results.Ok(new HealthResponseDto(
            Status: "ok",
            Service: "SupportOps AI Workbench",
            Version: "0.1.0"));
    }

    private static async Task<IResult> ImportTicketsAsync(
        HttpRequest httpRequest,
        ITicketService ticketService,
        CancellationToken cancellationToken)
    {
        var (request, readErrors) = await ReadJsonBodyAsync<ImportTicketsRequest>(httpRequest, cancellationToken);
        if (readErrors.Count > 0 || request is null)
        {
            return ApiErrors.Validation(readErrors);
        }

        var validationErrors = ValidateImportTicketsRequest(request);
        if (validationErrors.Count > 0)
        {
            return ApiErrors.Validation(validationErrors);
        }

        try
        {
            var response = await ticketService.ImportTicketsAsync(request, cancellationToken);
            return Results.Ok(response);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            return ApiErrors.ImportFailedResult();
        }
    }

    private static async Task<IResult> ListTicketsAsync(
        ITicketService ticketService,
        CancellationToken cancellationToken)
    {
        var tickets = await ticketService.ListTicketsAsync(cancellationToken);
        return Results.Ok(tickets);
    }

    private static async Task<IResult> GetTicketAsync(
        string id,
        ITicketService ticketService,
        CancellationToken cancellationToken)
    {
        if (!TryGetRouteId(id, out var ticketId, out var error))
        {
            return error;
        }

        var ticket = await ticketService.GetTicketAsync(ticketId, cancellationToken);
        return ticket is null
            ? ApiErrors.ResourceNotFound("The requested ticket was not found.")
            : Results.Ok(ticket);
    }

    private static async Task<IResult> CreateKnowledgeDocumentAsync(
        HttpRequest httpRequest,
        IKnowledgeService knowledgeService,
        CancellationToken cancellationToken)
    {
        var (request, readErrors) = await ReadJsonBodyAsync<CreateKnowledgeDocumentRequest>(httpRequest, cancellationToken);
        if (readErrors.Count > 0 || request is null)
        {
            return ApiErrors.Validation(readErrors);
        }

        var validationErrors = ValidateCreateKnowledgeDocumentRequest(request);
        if (validationErrors.Count > 0)
        {
            return ApiErrors.Validation(validationErrors);
        }

        try
        {
            var response = await knowledgeService.CreateKnowledgeDocumentAsync(request, cancellationToken);
            return Results.Created($"/knowledge/{response.Document.Id}", response);
        }
        catch (ArgumentException)
        {
            return ApiErrors.Validation("The request was invalid.");
        }
    }

    private static async Task<IResult> ListKnowledgeDocumentsAsync(
        IKnowledgeService knowledgeService,
        CancellationToken cancellationToken)
    {
        var documents = await knowledgeService.ListKnowledgeDocumentsAsync(cancellationToken);
        return Results.Ok(documents);
    }

    private static async Task<IResult> TriageTicketAsync(
        string id,
        ITicketService ticketService,
        ITriageService triageService,
        CancellationToken cancellationToken)
    {
        if (!TryGetRouteId(id, out var ticketId, out var error))
        {
            return error;
        }

        var ticket = await ticketService.GetTicketAsync(ticketId, cancellationToken);
        if (ticket is null)
        {
            return ApiErrors.ResourceNotFound("The requested ticket was not found.");
        }

        try
        {
            var result = await triageService.TriageTicketAsync(ticketId, cancellationToken);
            return Results.Ok(result);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (KeyNotFoundException)
        {
            return ApiErrors.ResourceNotFound("The requested ticket was not found.");
        }
        catch (Exception)
        {
            return ApiErrors.AiProviderFailed();
        }
    }

    private static async Task<IResult> DraftReplyAsync(
        string id,
        ITicketService ticketService,
        IDraftReplyService draftReplyService,
        CancellationToken cancellationToken)
    {
        if (!TryGetRouteId(id, out var ticketId, out var error))
        {
            return error;
        }

        var ticket = await ticketService.GetTicketAsync(ticketId, cancellationToken);
        if (ticket is null)
        {
            return ApiErrors.ResourceNotFound("The requested ticket was not found.");
        }

        try
        {
            var result = await draftReplyService.DraftReplyAsync(ticketId, cancellationToken);
            return Results.Ok(result);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (KeyNotFoundException)
        {
            return ApiErrors.ResourceNotFound("The requested ticket was not found.");
        }
        catch (Exception)
        {
            return ApiErrors.AiProviderFailed();
        }
    }

    private static async Task<IResult> RedactAsync(
        HttpRequest httpRequest,
        IPiiRedactor piiRedactor,
        CancellationToken cancellationToken)
    {
        var (request, readErrors) = await ReadJsonBodyAsync<RedactionRequest>(httpRequest, cancellationToken);
        if (readErrors.Count > 0 || request is null)
        {
            return ApiErrors.Validation(readErrors);
        }

        var validationErrors = ValidateRedactionRequest(request);
        if (validationErrors.Count > 0)
        {
            return ApiErrors.Validation(validationErrors);
        }

        try
        {
            var response = await piiRedactor.RedactAsync(request, cancellationToken);
            return Results.Ok(response);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            return ApiErrors.SecurityFailed();
        }
    }

    private static async Task<IResult> RunEvaluationsAsync(
        IEvaluationService evaluationService,
        CancellationToken cancellationToken)
    {
        var response = await evaluationService.RunEvaluationsAsync(cancellationToken);
        return Results.Ok(response);
    }

    private static async Task<(T? Request, IReadOnlyList<string> Errors)> ReadJsonBodyAsync<T>(
        HttpRequest httpRequest,
        CancellationToken cancellationToken)
    {
        try
        {
            var request = await JsonSerializer.DeserializeAsync<T>(
                httpRequest.Body,
                JsonOptions,
                cancellationToken);

            return request is null
                ? (default, ["request body is required."])
                : (request, Array.Empty<string>());
        }
        catch (JsonException)
        {
            return (default, ["request body must be valid JSON."]);
        }
        catch (NotSupportedException)
        {
            return (default, ["request body must be valid JSON."]);
        }
    }

    private static IReadOnlyList<string> ValidateImportTicketsRequest(ImportTicketsRequest request)
    {
        var details = new List<string>();
        AddRequired(details, "sourceName", request.SourceName);
        AddRequired(details, "csvContent", request.CsvContent);
        return details;
    }

    private static IReadOnlyList<string> ValidateCreateKnowledgeDocumentRequest(CreateKnowledgeDocumentRequest request)
    {
        var details = new List<string>();
        AddRequired(details, "title", request.Title);
        AddRequired(details, "content", request.Content);

        if (request.Tags is null)
        {
            details.Add("tags is required.");
        }
        else if (request.Tags.Any(string.IsNullOrWhiteSpace))
        {
            details.Add("tags cannot contain blank values.");
        }

        return details;
    }

    private static IReadOnlyList<string> ValidateRedactionRequest(RedactionRequest request)
    {
        var details = new List<string>();
        AddRequired(details, "text", request.Text);
        return details;
    }

    private static void AddRequired(ICollection<string> details, string fieldName, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            details.Add($"{fieldName} is required.");
        }
    }

    private static bool TryGetRouteId(string? id, out string routeId, out IResult error)
    {
        routeId = id?.Trim() ?? string.Empty;
        if (routeId.Length > 0)
        {
            error = Results.Empty;
            return true;
        }

        error = ApiErrors.Validation("id is required.");
        return false;
    }
}
