using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAssiduidade.Data;
using SistemaAssiduidade.Models;
using System.Security.Claims;

namespace SistemaAssiduidade.Controllers;

public class AuthController : Controller
{
    private readonly ApplicationDbContext _context;

    public AuthController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated ?? false)
            return RedirectToAction("Index", "Home");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var admin = await _context.Administradores
            .FirstOrDefaultAsync(a => a.Login == model.Login);

        if (admin != null && BCrypt.Net.BCrypt.Verify(model.Senha, admin.SenhaHash))
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
                new Claim(ClaimTypes.Name, admin.Nome),
                new Claim(ClaimTypes.Role, "Admin"),
                new Claim("Login", admin.Login)
            };
            var identity = new ClaimsIdentity(claims, "CookieAuth");
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync("CookieAuth", principal);
            return RedirectToAction("Dashboard", "Admin");
        }

        var professor = await _context.Professores
            .FirstOrDefaultAsync(p => p.Login == model.Login && p.Ativo);

        if (professor != null && BCrypt.Net.BCrypt.Verify(model.Senha, professor.SenhaHash))
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, professor.Id.ToString()),
                new Claim(ClaimTypes.Name, professor.Nome),
                new Claim(ClaimTypes.Role, "Professor"),
                new Claim("Login", professor.Login)
            };
            var identity = new ClaimsIdentity(claims, "CookieAuth");
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync("CookieAuth", principal);
            return RedirectToAction("Dashboard", "Professor");
        }

        ModelState.AddModelError("", "Login ou senha inválidos.");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("CookieAuth");
        return RedirectToAction("Login");
    }

    public IActionResult AcessoNegado()
    {
        return View();
    }
}
