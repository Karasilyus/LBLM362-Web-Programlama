using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BasicLoginMVC.Models;

namespace BasicLoginMVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Dashboard()
    {
        string? username = HttpContext.Session.GetString("Username");
        string? fullName = HttpContext.Session.GetString("FullName");
        if (string.IsNullOrEmpty(username))
        {
            return RedirectToAction("Login", "Account");
        }
        ViewBag.Username = username;
        ViewBag.FullName = fullName;
        return View();
    }

    public IActionResult Index()
    {
      return View();
    }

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
