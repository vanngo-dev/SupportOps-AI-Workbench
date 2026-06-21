using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using SupportOpsAI.Domain.Repositories;
using SupportOpsAI.Infrastructure.Persistence;
using SupportOpsAI.Infrastructure.Repositories;

namespace SupportOpsAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSupportOpsInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SupportOps")
            ?? configuration.GetConnectionString("SupportOpsDb")
            ?? configuration["SupportOps:SqliteConnectionString"]
            ?? "Data Source=supportops.db";

        services.AddDbContext<SupportOpsDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<IKnowledgeRepository, KnowledgeRepository>();
        services.AddScoped<IEvaluationRepository, EvaluationRepository>();

        return services;
    }
}
