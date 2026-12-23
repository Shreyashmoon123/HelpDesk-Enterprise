
namespace HelpDesk.Application.DTOs.Permissions;

public class RolePermissionResponse
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
    public string PermissionName { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
}
