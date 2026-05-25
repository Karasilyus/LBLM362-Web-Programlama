using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BasicLoginMVC.Models;
using Microsoft.Extensions.Caching.Memory;


namespace BasicLoginMVC.Controllers;

public class AccountController : Controller
{
    private readonly IMemoryCache _memoryCache;

    public AccountController(IMemoryCache cache)
    {
        _memoryCache = cache;
        if (!_memoryCache.TryGetValue("users", out List<UserModel> users))
        {
            users = new List<UserModel>
            {
                new UserModel { Username = "admin", Password = "1234", FullName = "Admin User" },
                new UserModel { Username = "student", Password = "12345", FullName = "Student User" }
            };
            _memoryCache.Set("users", users);
        }
    }

    [HttpGet]
    public IActionResult Login()
    {
        string? username = HttpContext.Session.GetString("Username");
        if (!string.IsNullOrEmpty(username))
        {
            return RedirectToAction("Dashboard", "Home");
        }
        return View();
    }
    [HttpPost]


    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        var users = _memoryCache.Get<List<UserModel>>("users");
        var user = users?.FirstOrDefault(u => u.Username == model.Username && u.Password == model.Password);
        if (user == null)
        {
            ViewBag.ErrorMessage = "Invalid username or password.";
            return View(model);
        }
        HttpContext.Session.SetString("Username", user.Username);
        HttpContext.Session.SetString("FullName", user.FullName);
        return RedirectToAction("Dashboard", "Home");
    }
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}