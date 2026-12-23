using HelpDesk.Application.DTOs.Permissions;
using HelpDesk.Application.DTOs.Roles;

namespace HelpDesk.Application.Interfaces;

public interface IRoleService
{
    Task<RoleResponse> CreateAsync(CreateRoleRequest request);
    Task<List<RoleResponse>> GetAllAsync();
    Task<RoleResponse> GetByIdAsync(Guid id);
    Task<RoleResponse> UpdateAsync(Guid id, UpdateRoleRequest request);
    Task DeleteAsync(Guid id);
    Task<List<UserRoleResponse>> GetUserRolesAsync(Guid userId);
    Task AssignRoleAsync(Guid userId, Guid roleId);
    Task RemoveRoleAsync(Guid userId, Guid roleId);
    Task<List<RolePermissionResponse>> GetRolePermissionsAsync(Guid roleId);
    Task AssignPermissionAsync(Guid roleId, Guid permissionId);
    Task RemovePermissionAsync(Guid roleId, Guid permissionId);
}
