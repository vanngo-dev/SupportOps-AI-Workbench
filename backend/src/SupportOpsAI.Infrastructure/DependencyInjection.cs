using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SupportOpsAI.Application;
using SupportOpsAI.Infrastructure.Security;

namespace SupportOpsAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSupportOpsInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        _ = configuration;
        services.AddSingleton<IPiiRedactor, RegexPiiRedactor>();
        return services;
    }
}
