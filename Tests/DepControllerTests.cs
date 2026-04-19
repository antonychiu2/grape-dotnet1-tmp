using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace GrapeDotnet1.Tests;

public class DepControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public DepControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Detail_ExistingDep_ReturnsOk()
    {
        var response = await _client.GetAsync("/dep/Polly/8.3.1");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Detail_ExistingDep_ContainsSonatypeLink()
    {
        var response = await _client.GetAsync("/dep/Polly/8.3.1");
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("ossindex.sonatype.org", content);
    }

    [Fact]
    public async Task Detail_NonExistentDep_Returns404()
    {
        var response = await _client.GetAsync("/dep/NonExistent/0.0.0");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
