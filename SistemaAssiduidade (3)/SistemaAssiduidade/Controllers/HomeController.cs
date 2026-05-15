using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using SistemaAssiduidade.Models;

namespace SistemaAssiduidade.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (!User.Identity?.IsAuthenticated ?? true)
            return RedirectToAction("Login", "Auth");

        if (User.IsInRole("Admin"))
            return RedirectToAction("Dashboard", "Admin");

        if (User.IsInRole("Professor"))
            return RedirectToAction("Dashboard", "Professor");

        return RedirectToAction("Login", "Auth");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
