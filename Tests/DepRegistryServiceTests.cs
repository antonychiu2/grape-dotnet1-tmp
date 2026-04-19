using GrapeDotnet1.Services;
using Xunit;

namespace GrapeDotnet1.Tests;

public class DepRegistryServiceTests
{
    private readonly DepRegistryService _service;

    public DepRegistryServiceTests()
    {
        _service = new DepRegistryService();
    }

    [Fact]
    public void GetAll_ReturnsAllDependencies()
    {
        var deps = _service.GetAll();
        Assert.Equal(19, deps.Count);
    }

    [Fact]
    public void FindByNameAndVersion_ExistingDep_ReturnsDep()
    {
        var dep = _service.FindByNameAndVersion("Polly", "8.3.1");
        Assert.NotNull(dep);
        Assert.Equal("Polly", dep.Name);
        Assert.Equal("8.3.1", dep.Version);
    }

    [Fact]
    public void FindByNameAndVersion_NonExistent_ReturnsNull()
    {
        var dep = _service.FindByNameAndVersion("NonExistent", "0.0.0");
        Assert.Null(dep);
    }

    [Fact]
    public void Search_ByName_ReturnsMatches()
    {
        var results = _service.Search("json");
        Assert.True(results.Count >= 2); // Newtonsoft.Json and System.Text.Json
    }

    [Fact]
    public void Search_ByVersion_ReturnsMatches()
    {
        var results = _service.Search("8.0");
        Assert.True(results.Count >= 1);
    }

    [Fact]
    public void Search_NoMatch_ReturnsEmpty()
    {
        var results = _service.Search("zzzznotfound");
        Assert.Empty(results);
    }
}
