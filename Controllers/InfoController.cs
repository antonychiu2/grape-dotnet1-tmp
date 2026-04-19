using GrapeDotnet1.Services;
using Microsoft.AspNetCore.Mvc;

namespace GrapeDotnet1.Controllers;

[ApiController]
public class InfoController : ControllerBase
{
    private readonly DepRegistryService _depRegistry;

    public InfoController(DepRegistryService depRegistry)
    {
        _depRegistry = depRegistry;
    }

    [HttpGet("/info")]
    public IActionResult Info()
    {
        return Ok(new
        {
            name = "grape-dotnet1",
            ecosystem = ".NET 8",
            framework = "ASP.NET Core MVC",
            dependencyCount = _depRegistry.GetAll().Count
        });
    }
}
