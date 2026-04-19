using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace GrapeDotnet1.Tests;

public class InfoControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public InfoControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Info_ReturnsOk()
    {
        var response = await _client.GetAsync("/info");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Info_ContainsAppName()
    {
        var response = await _client.GetAsync("/info");
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("grape-dotnet1", content);
    }

    [Fact]
    public async Task Info_ContainsDependencyCount()
    {
        var response = await _client.GetAsync("/info");
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("dependencyCount", content);
    }
}
