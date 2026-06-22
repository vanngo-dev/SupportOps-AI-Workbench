using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using SupportOpsAI.Application;
using SupportOpsAI.Domain.Repositories;
using SupportOpsAI.Infrastructure.Ai;
using SupportOpsAI.Infrastructure.Persistence;
using SupportOpsAI.Infrastructure.Rag;
using SupportOpsAI.Infrastructure.Repositories;
using SupportOpsAI.Infrastructure.Security;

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
        services.AddSingleton<IAiProvider, MockAiProvider>();
        services.AddSingleton<IRagProvider, MockRagProvider>();
        services.AddSingleton<IPiiRedactor, RegexPiiRedactor>();

        return services;
    }
}
