using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using WebApp.Models;
using WebApp.Repositories;

namespace WebApp.Controllers;

[Route("api/account")]
public class AccountController : Controller
{
    private readonly UserRepository userRepository;
    public AccountController(UserRepository userRepository)
    {
        this.userRepository = userRepository;
    }

    // Storing passwords using weak hashing algorithms like MD5 or SHA1
    [HttpPost]
    [Route("v0")]
    public IActionResult CreateAccount([FromBody] AccountCreationRequest request)
    {
        using (MD5 md5 = MD5.Create())
        {
            byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(request.Password));
            User user = new()
            {
                Email = request.Email,
                PasswordHash = Convert.ToBase64String(hash)
            };

            userRepository.CreateUser(user);
        }

        return Ok();
    }

    // Fix: Use a strong hashing algorithm like PBKDF2, BCrypt, or Argon2
    [HttpPost]
    public IActionResult CreateAccount2([FromBody] AccountCreationRequest request)
    {
        User user = new()
        {
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };
        userRepository.CreateUser(user);

        return Ok();
    }

    // Insecure Design
    [HttpPost]
    [Route("v0/login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        User? user = userRepository.GetUser(request.Email, request.Password);

        if (user == null)
        {
            return Unauthorized();
        }

        return Ok();
    }

   
    [HttpPost]
    [Route("login")]
    [EnableRateLimiting("login_policy")]
    public IActionResult Login2([FromBody] LoginRequest request)
    {
        User? user = userRepository.GetUser(request.Email, request.Password);

        if (user == null)
        {
            return Unauthorized();
        }

        return Ok();
    }

    // Broken Access Control
    [HttpGet]
    [Route("v0/{userId:int}")]
    public IActionResult GetUser([FromRoute] int userId)
    {
        User? user = userRepository.GetUser(userId);

        return user != null ? Ok(user) : NotFound();
    }

    [HttpGet]
    [Route("{userId:int}")]
    public IActionResult GetUser1([FromRoute] int userId)
    {
        var userIdConnectedUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userIdConnectedUser != userId.ToString())
        {
            return Unauthorized();
        }

        User? user = userRepository.GetUser(userId);

        return user != null ? Ok(user) : NotFound();
    }
}
