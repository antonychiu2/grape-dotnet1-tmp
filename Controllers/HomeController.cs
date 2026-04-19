using System.Text.Json;
using GrapeDotnet1.Services;
using Microsoft.AspNetCore.Mvc;

namespace GrapeDotnet1.Controllers;

public class HomeController : Controller
{
    private readonly DepRegistryService _depRegistry;

    public HomeController(DepRegistryService depRegistry)
    {
        _depRegistry = depRegistry;
    }

    [HttpGet("/")]
    public IActionResult Index()
    {
        var deps = _depRegistry.GetAll();
        ViewBag.Deps = deps;
        ViewBag.DepsJson = JsonSerializer.Serialize(deps);
        ViewBag.AppName = "grape-dotnet1";
        ViewBag.Ecosystem = ".NET 8";
        ViewBag.Framework = "ASP.NET Core MVC";
        ViewBag.PageTitle = "Home";
        return View();
    }

    [HttpGet("/api/search")]
    public IActionResult Search([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return Json(new List<object>());

        return Json(_depRegistry.Search(q));
    }
}
