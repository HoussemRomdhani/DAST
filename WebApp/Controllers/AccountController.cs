using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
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

