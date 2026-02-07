using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission_5_Jaewon_Shim.Models;

namespace Mission5.Controllers; // Check your namespace

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    // GET: Home Page (Hobby Introduction)
    public IActionResult Index()
    {
        return View();
    }

    // GET: Calculator Page
    [HttpGet]
    public IActionResult Calculator()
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