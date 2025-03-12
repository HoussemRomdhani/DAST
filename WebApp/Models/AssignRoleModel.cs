namespace WebApp.Models;

public class AssignOrUnassignRoleModel
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public List<Role> Roles { get; set; } = new();
}