using System.Text.Json;
using GrapeDotnet1.Models;

namespace GrapeDotnet1.Services;

public class DepRegistryService
{
    private readonly List<Dependency> _dependencies;

    public DepRegistryService()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "dep-registry.json");
        if (!File.Exists(path))
        {
            path = Path.Combine(Directory.GetCurrentDirectory(), "dep-registry.json");
        }

        var json = File.ReadAllText(path);
        _dependencies = JsonSerializer.Deserialize<List<Dependency>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new List<Dependency>();
    }

    public List<Dependency> GetAll() => _dependencies;

    public Dependency? FindByNameAndVersion(string name, string version)
    {
        return _dependencies.FirstOrDefault(d =>
            d.Name.Equals(name, StringComparison.OrdinalIgnoreCase) &&
            d.Version.Equals(version, StringComparison.OrdinalIgnoreCase));
    }

    public List<Dependency> Search(string query)
    {
        var q = query.ToLowerInvariant();
        return _dependencies
            .Where(d => d.Name.ToLowerInvariant().Contains(q) || d.Version.Contains(q))
            .ToList();
    }
}
