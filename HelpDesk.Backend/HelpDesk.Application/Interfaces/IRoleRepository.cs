
using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Interfaces;

public interface IRoleRepository
{
    Task<List<Role>> GetAllAsync();
    Task<Role?> GetByIdAsync(Guid id);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null);
    Task<bool> UserExistsAsync(Guid userId);
    Task<bool> RoleExistsAsync(Guid roleId);
    Task<bool> PermissionExistsAsync(Guid permissionId);
    Task<List<UserRole>> GetUserRolesAsync(Guid userId);
    Task<List<RolePermission>> GetRolePermissionsAsync(Guid roleId);
    Task<bool> UserHasRoleAsync(Guid userId, Guid roleId);
    Task<bool> RoleHasPermissionAsync(Guid roleId, Guid permissionId);
    Task AddAsync(Role role);
    Task AssignRoleAsync(UserRole userRole);
    Task RemoveRoleAsync(UserRole userRole);
    Task AssignPermissionAsync(RolePermission rolePermission);
    Task RemovePermissionAsync(RolePermission rolePermission);
    Task<List<Permission>> GetAllPermissionsAsync();
    Task<Permission?> GetPermissionByIdAsync(Guid id);
    Task SaveChangesAsync();
}
