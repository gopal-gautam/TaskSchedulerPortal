using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskSchedulerPortal.Data.Repositories;
using TaskSchedulerPortal.Services;

namespace TaskSchedulerPortal.Web.Controllers;

[Route("admin")]
public class AdminAuthController : Controller
{
    private readonly AdminUserRepository _repo;
    private readonly PasswordService _password;

    public AdminAuthController(AdminUserRepository repo, PasswordService password)
    {
        _repo = repo;
        _password = password;
    }

    [HttpGet("login")]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(string username, string password)
    {
        var user = _repo.GetByUsername(username);

        if (user == null || !_password.Verify(password, user.PasswordHash))
        {
            ViewBag.Error = "Invalid login";
            return View();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim("admin","true")
        };

        var identity = new ClaimsIdentity(claims, "cookie");

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return Redirect(Request.Query["ReturnUrl"].FirstOrDefault() ?? "/admin/published-tasks");
    }

    [HttpGet("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return Redirect("/");
    }
}