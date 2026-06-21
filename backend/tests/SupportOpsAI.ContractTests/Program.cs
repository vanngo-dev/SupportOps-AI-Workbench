using System.Text.Json;
using SupportOpsAI.Contracts;
using Xunit;

namespace SupportOpsAI.ContractTests;

public sealed class HealthResponseContractTests
{
    [Fact]
    public void HealthResponseUsesFrozenJsonShape()
    {
        var response = new HealthResponseDto(
            Status: "ok",
            Service: "SupportOps AI Workbench",
            Version: "0.1.0");

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        Assert.True(root.TryGetProperty("status", out var status));
        Assert.Equal("ok", status.GetString());

        Assert.True(root.TryGetProperty("service", out var service));
        Assert.Equal("SupportOps AI Workbench", service.GetString());

        Assert.True(root.TryGetProperty("version", out var version));
        Assert.Equal("0.1.0", version.GetString());
    }
}
