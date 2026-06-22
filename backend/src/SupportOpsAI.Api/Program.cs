using SupportOpsAI.Api;
using SupportOpsAI.Application;
using SupportOpsAI.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSupportOpsApplication();
builder.Services.AddSupportOpsInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseSupportOpsApiErrors();
app.MapSupportOpsApiEndpoints();

app.Run();

public partial class Program
{
}
