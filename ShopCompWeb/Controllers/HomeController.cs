using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ShopCompWeb.Filters;
using ShopCompWeb.Models;

namespace ShopCompWeb.Controllers;

public class HomeController : Controller
{
    [RequireLogin]
    public IActionResult Index()
    {
        return View();
    }

    [RequireLogin]
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
