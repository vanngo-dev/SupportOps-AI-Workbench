using Microsoft.Extensions.DependencyInjection;
using SupportOpsAI.Application.Ai;

namespace SupportOpsAI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddSupportOpsApplication(this IServiceCollection services)
    {
        services.AddScoped<ITriageService, TriageService>();
        services.AddScoped<IDraftReplyService, DraftReplyService>();

        return services;
    }
}
