using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SupportOpsAI.Api;
using SupportOpsAI.Application;
using SupportOpsAI.Contracts;
using Xunit;

namespace SupportOpsAI.IntegrationTests;

public sealed class ApiEndpointTests
{
    [Fact]
    public async Task Health_ReturnsFrozenHealthResponse()
    {
        await using var host = await TestApiHost.StartAsync();

        var response = await host.Client.GetAsync("/health");
        var health = await response.Content.ReadFromJsonAsync<HealthResponseDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(health);
        Assert.Equal("ok", health.Status);
        Assert.Equal("SupportOps AI Workbench", health.Service);
        Assert.Equal("0.1.0", health.Version);
    }

    [Fact]
    public async Task TicketEndpoints_DelegateToTicketService()
    {
        await using var host = await TestApiHost.StartAsync();

        var importRequest = new ImportTicketsRequest(
            SourceName: "sample_tickets.csv",
            CsvContent: "external_id,customer_name,email,subject,body,created_at");

        var importResponse = await host.Client.PostAsJsonAsync("/tickets/import", importRequest);
        var importBody = await importResponse.Content.ReadFromJsonAsync<ImportTicketsResponse>();
        var listBody = await host.Client.GetFromJsonAsync<IReadOnlyList<TicketSummaryDto>>("/tickets");
        var ticketBody = await host.Client.GetFromJsonAsync<TicketDto>("/tickets/ticket-1");

        Assert.Equal(HttpStatusCode.OK, importResponse.StatusCode);
        Assert.NotNull(importBody);
        Assert.Equal(1, importBody.ImportedCount);
        Assert.Equal(importRequest, host.Services.LastImportRequest);
        Assert.NotNull(listBody);
        Assert.Single(listBody);
        Assert.NotNull(ticketBody);
        Assert.Equal("ticket-1", ticketBody.Id);
    }

    [Fact]
    public async Task GetTicket_WhenMissing_ReturnsNotFoundEnvelope()
    {
        await using var host = await TestApiHost.StartAsync();

        var response = await host.Client.GetAsync("/tickets/missing");
        var body = await response.Content.ReadFromJsonAsync<ApiErrorEnvelope>();

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotNull(body);
        Assert.Equal(ApiErrors.NotFound, body.Error.Code);
        Assert.Empty(body.Error.Details);
    }

    [Fact]
    public async Task KnowledgeEndpoints_DelegateToKnowledgeService()
    {
        await using var host = await TestApiHost.StartAsync();

        var request = new CreateKnowledgeDocumentRequest(
            Title: "Refund Policy",
            Content: "Customers may request a refund within 30 days.",
            Tags: ["refund", "policy"]);

        var createResponse = await host.Client.PostAsJsonAsync("/knowledge", request);
        var createBody = await createResponse.Content.ReadFromJsonAsync<CreateKnowledgeDocumentResponse>();
        var listBody = await host.Client.GetFromJsonAsync<IReadOnlyList<KnowledgeDocumentDto>>("/knowledge");

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.NotNull(createBody);
        Assert.Equal("knowledge-1", createBody.Document.Id);
        Assert.NotNull(host.Services.LastKnowledgeRequest);
        Assert.Equal(request.Title, host.Services.LastKnowledgeRequest.Title);
        Assert.Equal(request.Content, host.Services.LastKnowledgeRequest.Content);
        Assert.Equal(request.Tags, host.Services.LastKnowledgeRequest.Tags);
        Assert.NotNull(listBody);
        Assert.Single(listBody);
    }

    [Fact]
    public async Task AiWorkflowEndpoints_CheckTicketAndDelegate()
    {
        await using var host = await TestApiHost.StartAsync();

        var triageResponse = await host.Client.PostAsync("/tickets/ticket-1/triage", content: null);
        var triageBody = await triageResponse.Content.ReadFromJsonAsync<TriageResultDto>();
        var draftResponse = await host.Client.PostAsync("/tickets/ticket-1/draft-reply", content: null);
        var draftBody = await draftResponse.Content.ReadFromJsonAsync<DraftReplyDto>();

        Assert.Equal(HttpStatusCode.OK, triageResponse.StatusCode);
        Assert.NotNull(triageBody);
        Assert.Equal("ticket-1", triageBody.TicketId);
        Assert.Equal("ticket-1", host.Services.LastTriagedTicketId);
        Assert.Equal(HttpStatusCode.OK, draftResponse.StatusCode);
        Assert.NotNull(draftBody);
        Assert.Equal("ticket-1", draftBody.TicketId);
        Assert.Equal("ticket-1", host.Services.LastDraftReplyTicketId);
    }

    [Fact]
    public async Task AiWorkflowEndpoints_ReturnNotFoundBeforeProviderCall()
    {
        await using var host = await TestApiHost.StartAsync();

        var triageResponse = await host.Client.PostAsync("/tickets/missing/triage", content: null);
        var triageBody = await triageResponse.Content.ReadFromJsonAsync<ApiErrorEnvelope>();
        var draftResponse = await host.Client.PostAsync("/tickets/missing/draft-reply", content: null);
        var draftBody = await draftResponse.Content.ReadFromJsonAsync<ApiErrorEnvelope>();

        Assert.Equal(HttpStatusCode.NotFound, triageResponse.StatusCode);
        Assert.NotNull(triageBody);
        Assert.Equal(ApiErrors.NotFound, triageBody.Error.Code);
        Assert.Equal(HttpStatusCode.NotFound, draftResponse.StatusCode);
        Assert.NotNull(draftBody);
        Assert.Equal(ApiErrors.NotFound, draftBody.Error.Code);
        Assert.Null(host.Services.LastTriagedTicketId);
        Assert.Null(host.Services.LastDraftReplyTicketId);
    }

    [Fact]
    public async Task SecurityAndEvaluationEndpoints_DelegateToServices()
    {
        await using var host = await TestApiHost.StartAsync();

        var redactionRequest = new RedactionRequest("Email avery@example.com about order SO-1001.");
        var redactionResponse = await host.Client.PostAsJsonAsync("/security/redact", redactionRequest);
        var redactionBody = await redactionResponse.Content.ReadFromJsonAsync<RedactionResultDto>();
        var evaluationResponse = await host.Client.PostAsync("/evals/run", content: null);
        var evaluationBody = await evaluationResponse.Content.ReadFromJsonAsync<RunEvaluationsResponse>();

        Assert.Equal(HttpStatusCode.OK, redactionResponse.StatusCode);
        Assert.NotNull(redactionBody);
        Assert.Equal(2, redactionBody.ReplacementCount);
        Assert.Equal(redactionRequest, host.Services.LastRedactionRequest);
        Assert.Equal(HttpStatusCode.OK, evaluationResponse.StatusCode);
        Assert.NotNull(evaluationBody);
        Assert.Equal("eval-run-1", evaluationBody.RunId);
        Assert.True(host.Services.EvaluationsRan);
    }

    [Fact]
    public async Task InvalidRequestBody_ReturnsValidationEnvelope()
    {
        await using var host = await TestApiHost.StartAsync();

        var response = await host.Client.PostAsJsonAsync(
            "/tickets/import",
            new ImportTicketsRequest(SourceName: "", CsvContent: ""));
        var body = await response.Content.ReadFromJsonAsync<ApiErrorEnvelope>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(body);
        Assert.Equal(ApiErrors.ValidationError, body.Error.Code);
        Assert.Contains("sourceName is required.", body.Error.Details);
        Assert.Contains("csvContent is required.", body.Error.Details);
        Assert.Null(host.Services.LastImportRequest);
    }

    private sealed class TestApiHost : IAsyncDisposable
    {
        private readonly WebApplication _application;

        private TestApiHost(WebApplication application, HttpClient client, FakeSupportOpsServices services)
        {
            _application = application;
            Client = client;
            Services = services;
        }

        public HttpClient Client { get; }

        public FakeSupportOpsServices Services { get; }

        public static async Task<TestApiHost> StartAsync()
        {
            var fakeServices = new FakeSupportOpsServices();
            var builder = WebApplication.CreateBuilder();

            builder.Logging.ClearProviders();
            builder.WebHost.UseKestrel();
            builder.WebHost.UseUrls("http://127.0.0.1:0");
            builder.Services.AddSingleton<ITicketService>(fakeServices);
            builder.Services.AddSingleton<IKnowledgeService>(fakeServices);
            builder.Services.AddSingleton<ITriageService>(fakeServices);
            builder.Services.AddSingleton<IDraftReplyService>(fakeServices);
            builder.Services.AddSingleton<IEvaluationService>(fakeServices);
            builder.Services.AddSingleton<IPiiRedactor>(fakeServices);

            var app = builder.Build();
            app.UseSupportOpsApiErrors();
            app.MapSupportOpsApiEndpoints();
            await app.StartAsync();

            var addresses = app.Services
                .GetRequiredService<IServer>()
                .Features
                .Get<IServerAddressesFeature>()?
                .Addresses;

            var address = Assert.Single(addresses ?? []);
            var client = new HttpClient { BaseAddress = new Uri(address) };
            return new TestApiHost(app, client, fakeServices);
        }

        public async ValueTask DisposeAsync()
        {
            Client.Dispose();
            await _application.DisposeAsync();
        }
    }

    private sealed class FakeSupportOpsServices :
        ITicketService,
        IKnowledgeService,
        ITriageService,
        IDraftReplyService,
        IEvaluationService,
        IPiiRedactor
    {
        private static readonly DateTimeOffset TicketCreatedAt = new(2026, 6, 1, 9, 15, 0, TimeSpan.Zero);
        private static readonly DateTimeOffset ImportedAt = new(2026, 6, 20, 12, 0, 0, TimeSpan.Zero);
        private static readonly DateTimeOffset EvaluationCompletedAt = new(2026, 6, 20, 12, 0, 3, TimeSpan.Zero);

        private readonly TicketSummaryDto _ticketSummary = new(
            Id: "ticket-1",
            ExternalId: "TCK-1001",
            CustomerName: "Avery Stone",
            Subject: "Wrong item received",
            Status: "open",
            CreatedAt: TicketCreatedAt);

        private readonly KnowledgeDocumentDto _knowledgeDocument = new(
            Id: "knowledge-1",
            Title: "Refund Policy",
            Content: "Customers may request a refund within 30 days.",
            Tags: ["refund", "policy"],
            CreatedAt: ImportedAt);

        public ImportTicketsRequest? LastImportRequest { get; private set; }

        public CreateKnowledgeDocumentRequest? LastKnowledgeRequest { get; private set; }

        public string? LastTriagedTicketId { get; private set; }

        public string? LastDraftReplyTicketId { get; private set; }

        public RedactionRequest? LastRedactionRequest { get; private set; }

        public bool EvaluationsRan { get; private set; }

        public Task<ImportTicketsResponse> ImportTicketsAsync(
            ImportTicketsRequest request,
            CancellationToken cancellationToken = default)
        {
            LastImportRequest = request;
            return Task.FromResult(new ImportTicketsResponse(
                ImportedCount: 1,
                SkippedCount: 0,
                Tickets: [_ticketSummary]));
        }

        public Task<IReadOnlyList<TicketSummaryDto>> ListTicketsAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<TicketSummaryDto>>([_ticketSummary]);
        }

        public Task<TicketDto?> GetTicketAsync(string id, CancellationToken cancellationToken = default)
        {
            if (id != "ticket-1")
            {
                return Task.FromResult<TicketDto?>(null);
            }

            return Task.FromResult<TicketDto?>(new TicketDto(
                Id: "ticket-1",
                ExternalId: "TCK-1001",
                CustomerName: "Avery Stone",
                Email: "avery@example.com",
                Subject: "Wrong item received",
                Body: "I ordered a black backpack but received a blue lunch bag.",
                Status: "open",
                CreatedAt: TicketCreatedAt,
                ImportedAt: ImportedAt));
        }

        public Task<CreateKnowledgeDocumentResponse> CreateKnowledgeDocumentAsync(
            CreateKnowledgeDocumentRequest request,
            CancellationToken cancellationToken = default)
        {
            LastKnowledgeRequest = request;
            return Task.FromResult(new CreateKnowledgeDocumentResponse(_knowledgeDocument));
        }

        public Task<IReadOnlyList<KnowledgeDocumentDto>> ListKnowledgeDocumentsAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<KnowledgeDocumentDto>>([_knowledgeDocument]);
        }

        public Task<TriageResultDto> TriageTicketAsync(string ticketId, CancellationToken cancellationToken = default)
        {
            LastTriagedTicketId = ticketId;
            return Task.FromResult(new TriageResultDto(
                TicketId: ticketId,
                Category: "order_issue",
                Priority: "normal",
                Summary: "Customer received the wrong item.",
                MissingInformation: ["order_number"],
                Confidence: 0.86,
                CreatedAt: ImportedAt));
        }

        public Task<DraftReplyDto> DraftReplyAsync(string ticketId, CancellationToken cancellationToken = default)
        {
            LastDraftReplyTicketId = ticketId;
            return Task.FromResult(new DraftReplyDto(
                TicketId: ticketId,
                Body: "Thanks for reaching out. I am sorry you received the wrong item.",
                Citations:
                [
                    new CitationDto(
                        DocumentId: "knowledge-1",
                        Title: "Wrong Item Policy",
                        Excerpt: "When a customer receives the wrong item...",
                        RelevanceScore: 0.92)
                ],
                CreatedAt: ImportedAt));
        }

        public Task<RunEvaluationsResponse> RunEvaluationsAsync(CancellationToken cancellationToken = default)
        {
            EvaluationsRan = true;
            return Task.FromResult(new RunEvaluationsResponse(
                RunId: "eval-run-1",
                StartedAt: ImportedAt,
                CompletedAt: EvaluationCompletedAt,
                Passed: 1,
                Failed: 0,
                Results:
                [
                    new EvaluationResultDto(
                        Id: "result-1",
                        CaseId: "eval-wrong-item-triage",
                        Name: "Wrong item ticket triage",
                        Passed: true,
                        Score: 1.0,
                        Notes: "Matched expected category and priority.",
                        CreatedAt: EvaluationCompletedAt)
                ]));
        }

        public Task<RedactionResultDto> RedactAsync(
            RedactionRequest request,
            CancellationToken cancellationToken = default)
        {
            LastRedactionRequest = request;
            return Task.FromResult(new RedactionResultDto(
                RedactedText: "Email [EMAIL] about order [ORDER_NUMBER].",
                DetectedTypes: ["email", "order_number"],
                ReplacementCount: 2));
        }
    }
}
