using SupportOpsAI.Application;
using SupportOpsAI.Contracts;
using SupportOpsAI.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSupportOpsApplication();
builder.Services.AddSupportOpsInfrastructure(builder.Configuration);

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new HealthResponseDto(
    Status: "ok",
    Service: "SupportOps AI Workbench",
    Version: "0.1.0")));

app.Run();

public partial class Program
{
}
