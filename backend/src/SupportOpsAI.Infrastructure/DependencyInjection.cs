using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SupportOpsAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSupportOpsInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        _ = configuration;
        return services;
    }
}
