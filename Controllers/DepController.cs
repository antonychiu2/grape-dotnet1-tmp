using System.Net;
using GrapeDotnet1.Services;
using Microsoft.AspNetCore.Mvc;

namespace GrapeDotnet1.Controllers;

public class DepController : Controller
{
    private readonly DepRegistryService _depRegistry;

    public DepController(DepRegistryService depRegistry)
    {
        _depRegistry = depRegistry;
    }

    [HttpGet("/dep/{name}/{version}")]
    public IActionResult Detail(string name, string version)
    {
        var dep = _depRegistry.FindByNameAndVersion(name, version);
        if (dep == null)
            return NotFound();

        var sonatypeUrl = "https://ossindex.sonatype.org/component/"
            + WebUtility.UrlEncode(dep.Purl);

        ViewBag.Dep = dep;
        ViewBag.SonatypeUrl = sonatypeUrl;
        ViewBag.AppName = "grape-dotnet1";
        ViewBag.Ecosystem = ".NET 8";
        ViewBag.Framework = "ASP.NET Core MVC";
        ViewBag.PageTitle = dep.Name;
        return View();
    }
}
