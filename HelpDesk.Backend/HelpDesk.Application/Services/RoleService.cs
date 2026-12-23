using HelpDesk.Application.DTOs.Permissions;
using HelpDesk.Application.DTOs.Roles;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _repository;

    public RoleService(IRoleRepository repository)
    {
        _repository = repository;
    }

    public async Task<RoleResponse> CreateAsync(CreateRoleRequest request)
    {
        var name = request.Name.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Role name is required.");

        if (name.Length > 100)
            throw new ArgumentException("Role name cannot exceed 100 characters.");

        if (request.Description?.Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        if (await _repository.ExistsByNameAsync(name))
            throw new ArgumentException("Role name already exists.");

        var role = new Role
        {
            Name = name,
            Description = request.Description?.Trim(),
            IsSystemRole = false,
            IsActive = true
        };

        await _repository.AddAsync(role);
        await _repository.SaveChangesAsync();

        return MapRole(role);
    }

    public async Task<List<RoleResponse>> GetAllAsync()
    {
        var roles = await _repository.GetAllAsync();
        return roles.Select(MapRole).ToList();
    }

    public async Task<RoleResponse> GetByIdAsync(Guid id)
    {
        var role = await _repository.GetByIdAsync(id);

        if (role == null)
            throw new KeyNotFoundException("Role not found.");

        return MapRole(role);
    }

    public async Task<RoleResponse> UpdateAsync(Guid id, UpdateRoleRequest request)
    {
        var role = await _repository.GetByIdAsync(id);

        if (role == null)
            throw new KeyNotFoundException("Role not found.");

        var name = request.Name.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Role name is required.");

        if (name.Length > 100)
            throw new ArgumentException("Role name cannot exceed 100 characters.");

        if (request.Description?.Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        if (await _repository.ExistsByNameAsync(name, id))
            throw new ArgumentException("Role name already exists.");

        if (role.IsSystemRole && !request.IsActive)
            throw new ArgumentException("System roles cannot be deactivated.");

        role.Name = name;
        role.Description = request.Description?.Trim();
        role.IsActive = request.IsActive;
        role.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync();

        return MapRole(role);
    }

    public async Task DeleteAsync(Guid id)
    {
        var role = await _repository.GetByIdAsync(id);

        if (role == null)
            throw new KeyNotFoundException("Role not found.");

        if (role.IsSystemRole)
            throw new ArgumentException("System roles cannot be deleted.");

        role.IsActive = false;
        role.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync();
    }

    public async Task<List<UserRoleResponse>> GetUserRolesAsync(Guid userId)
    {
        if (!await _repository.UserExistsAsync(userId))
            throw new KeyNotFoundException("User not found.");

        var userRoles = await _repository.GetUserRolesAsync(userId);

        return userRoles.Select(x => new UserRoleResponse
        {
            UserId = x.UserId,
            RoleId = x.RoleId,
            RoleName = x.Role.Name,
            AssignedAt = x.AssignedAt
        }).ToList();
    }

    public async Task AssignRoleAsync(Guid userId, Guid roleId)
    {
        if (!await _repository.UserExistsAsync(userId))
            throw new KeyNotFoundException("User not found.");

        var role = await _repository.GetByIdAsync(roleId);

        if (role == null || !role.IsActive)
            throw new KeyNotFoundException("Active role not found.");

        if (await _repository.UserHasRoleAsync(userId, roleId))
            throw new ArgumentException("Role is already assigned to this user.");

        await _repository.AssignRoleAsync(new UserRole
        {
            UserId = userId,
            RoleId = roleId
        });

        await _repository.SaveChangesAsync();
    }

    public async Task RemoveRoleAsync(Guid userId, Guid roleId)
    {
        if (!await _repository.UserExistsAsync(userId))
            throw new KeyNotFoundException("User not found.");

        var userRole = (await _repository.GetUserRolesAsync(userId))
            .FirstOrDefault(x => x.RoleId == roleId);

        if (userRole == null)
            throw new KeyNotFoundException("Role assignment not found.");

        if (userRole.Role.IsSystemRole && userRole.Role.Name == "Admin")
            throw new ArgumentException("Admin role assignment cannot be removed here.");

        await _repository.RemoveRoleAsync(userRole);
        await _repository.SaveChangesAsync();
    }

    public async Task<List<RolePermissionResponse>> GetRolePermissionsAsync(Guid roleId)
    {
        if (!await _repository.RoleExistsAsync(roleId))
            throw new KeyNotFoundException("Role not found.");

        var items = await _repository.GetRolePermissionsAsync(roleId);

        return items.Select(x => new RolePermissionResponse
        {
            RoleId = x.RoleId,
            PermissionId = x.PermissionId,
            PermissionName = x.Permission.Name,
            Module = x.Permission.Module
        }).ToList();
    }

    public async Task AssignPermissionAsync(Guid roleId, Guid permissionId)
    {
        if (!await _repository.RoleExistsAsync(roleId))
            throw new KeyNotFoundException("Role not found.");

        if (!await _repository.PermissionExistsAsync(permissionId))
            throw new KeyNotFoundException("Permission not found.");

        if (await _repository.RoleHasPermissionAsync(roleId, permissionId))
            throw new ArgumentException("Permission is already assigned to this role.");

        await _repository.AssignPermissionAsync(new RolePermission
        {
            RoleId = roleId,
            PermissionId = permissionId
        });

        await _repository.SaveChangesAsync();
    }

    public async Task RemovePermissionAsync(Guid roleId, Guid permissionId)
    {
        if (!await _repository.RoleExistsAsync(roleId))
            throw new KeyNotFoundException("Role not found.");

        var permission = (await _repository.GetRolePermissionsAsync(roleId))
            .FirstOrDefault(x => x.PermissionId == permissionId);

        if (permission == null)
            throw new KeyNotFoundException("Role permission assignment not found.");

        await _repository.RemovePermissionAsync(permission);
        await _repository.SaveChangesAsync();
    }

    private static RoleResponse MapRole(Role role)
    {
        return new RoleResponse
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description,
            IsSystemRole = role.IsSystemRole,
            IsActive = role.IsActive,
            CreatedAt = role.CreatedAt
        };
    }
}
