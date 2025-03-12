using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApp.Models;
using WebApp.Services;

namespace WebApp.Controllers;

public class AuthController : Controller
{
    private readonly UserService userService;
    public AuthController(UserService userService)
    {
        this.userService = userService;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        var isValid = userService.ValidateUser(username, password);

        if (!isValid)
        {
            ViewBag.Error = "Invalid credentials";
            return View();
        }

        User? user = userService.GetUserByUserame(username);

        if (user == null)
        {
            ViewBag.Error = "Invalid credentials";
            return View();
        }

        IList<Role> userRoles = userService.GetRolesByUserId(user.Id);
    
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
        };

        foreach (var role in userRoles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role.RoleName));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(string username, string password)
    {
        if (userService.RegisterUser(username, password))
        {
            ViewBag.Message = "Registration successful! You can now log in.";
            return View();
        }

        ViewBag.Error = "Username already taken.";
        return View();
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
}
