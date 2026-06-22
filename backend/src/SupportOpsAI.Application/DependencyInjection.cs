using Microsoft.Extensions.DependencyInjection;
using SupportOpsAI.Application.Ai;
using SupportOpsAI.Application.Evaluations;
using SupportOpsAI.Application.Knowledge;
using SupportOpsAI.Application.Tickets;

namespace SupportOpsAI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddSupportOpsApplication(this IServiceCollection services)
    {
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IKnowledgeService, KnowledgeService>();
        services.AddScoped<ITriageService, TriageService>();
        services.AddScoped<IDraftReplyService, DraftReplyService>();
        services.AddScoped<IEvaluationService, EvaluationService>();

        return services;
    }
}
