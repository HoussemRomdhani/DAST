using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Constants;
using WebApp.Models;
using WebApp.Services;
using WebApp.ViewModels;

[Authorize(Roles =(Roles.ADMIN))]
public class UserController : Controller
{
	private readonly UserService userService;
	public UserController(UserService userService)
	{
		this.userService = userService;
	}

	public IActionResult Index()
	{
		IList<UserWithRolesViewModel> vm = [];

		var users = userService.GetAllUsers().Where(user => !user.Username.Equals("admin", StringComparison.OrdinalIgnoreCase)).ToList();

		var allRoles = userService.GetRoles();

		foreach (var user in users)
		{
			IList<Role> userRoles = userService.GetRolesByUserId(user.Id);

			string roles = string.Join(",", userRoles.Select(role => role.RoleName).ToList());

			vm.Add(new UserWithRolesViewModel
			{
				Id = user.Id,
				Username = user.Username,
				Roles = roles,
				CanAssignRole = userRoles.Count < allRoles.Count,
				CanUnAssignRole = userRoles.Count > 0
			});
		}

		return View(vm);
	}

	public IActionResult AssignRole(int id)
	{
		var user = userService.GetUserById(id);

        if (user == null)
        {
            return NotFound();
        }

		var roles = userService.GetRolesNotAssignedToUser(id);

		AssignOrUnassignRoleModel assignRoleModel = new()
		{
			UserId = user.Id,
			Roles = roles
		};

		return View(assignRoleModel);
	}

	public IActionResult UnassignRole(int id)
	{
		var user = userService.GetUserById(id);

		if (user == null)
		{
			return NotFound();
		}

		var roles = userService.GetRolesByUserId(id);

		AssignOrUnassignRoleModel assignRoleModel = new()
		{
			UserId = user.Id,
			Roles = roles
		};

		return View(assignRoleModel);
	}

	[HttpPost]
	public IActionResult AssignRole(int userId, int roleId)
	{
		var success = userService.AssignRoleToUser(userId, roleId);
		
		if (!success)
        {
			ViewBag.Error = "Role assignment failed.";
			return View();
        }

        return RedirectToAction(nameof(Index));

	}

	[HttpPost]
	public IActionResult UnassignRole(int userId, int roleId)
	{
		var success = userService.UnassignRoleToUser(userId, roleId);
		if (!success)
        {
			ViewBag.Error = "Role unassignment failed.";
			return View();
        }
		return RedirectToAction(nameof(Index));
	}
}
