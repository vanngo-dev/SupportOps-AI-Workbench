using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SupportOpsAI.Application;
using SupportOpsAI.Infrastructure.Ai;
using SupportOpsAI.Infrastructure.Rag;

namespace SupportOpsAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSupportOpsInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        _ = configuration;
        services.AddSingleton<IAiProvider, MockAiProvider>();
        services.AddSingleton<IRagProvider, MockRagProvider>();

        return services;
    }
}
