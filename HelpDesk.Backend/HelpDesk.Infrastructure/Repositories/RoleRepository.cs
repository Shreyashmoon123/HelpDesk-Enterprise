
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly ApplicationDbContext _context;

    public RoleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Role>> GetAllAsync()
    {
        return _context.Roles.AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public Task<Role?> GetByIdAsync(Guid id)
    {
        return _context.Roles
            .Include(x => x.RolePermissions)
                .ThenInclude(x => x.Permission)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null)
    {
        return _context.Roles.AnyAsync(x =>
            x.Name.ToLower() == name.ToLower() &&
            (!excludeId.HasValue || x.Id != excludeId.Value));
    }

    public Task<bool> UserExistsAsync(Guid userId)
    {
        return _context.Users.AnyAsync(x => x.Id == userId);
    }

    public Task<bool> RoleExistsAsync(Guid roleId)
    {
        return _context.Roles.AnyAsync(x => x.Id == roleId);
    }

    public Task<bool> PermissionExistsAsync(Guid permissionId)
    {
        return _context.Permissions.AnyAsync(x => x.Id == permissionId);
    }

    public Task<List<UserRole>> GetUserRolesAsync(Guid userId)
    {
        return _context.UserRoles.AsNoTracking()
            .Include(x => x.Role)
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Role.Name)
            .ToListAsync();
    }

    public Task<List<RolePermission>> GetRolePermissionsAsync(Guid roleId)
    {
        return _context.RolePermissions.AsNoTracking()
            .Include(x => x.Permission)
            .Where(x => x.RoleId == roleId)
            .OrderBy(x => x.Permission.Module)
            .ThenBy(x => x.Permission.Name)
            .ToListAsync();
    }

    public Task<bool> UserHasRoleAsync(Guid userId, Guid roleId)
    {
        return _context.UserRoles.AnyAsync(x =>
            x.UserId == userId && x.RoleId == roleId);
    }

    public Task<bool> RoleHasPermissionAsync(Guid roleId, Guid permissionId)
    {
        return _context.RolePermissions.AnyAsync(x =>
            x.RoleId == roleId && x.PermissionId == permissionId);
    }

    public async Task AddAsync(Role role)
    {
        await _context.Roles.AddAsync(role);
    }

    public async Task AssignRoleAsync(UserRole userRole)
    {
        await _context.UserRoles.AddAsync(userRole);
    }

    public void RemoveRole(UserRole userRole)
    {
        _context.UserRoles.Remove(userRole);
    }

    public void RemovePermission(RolePermission rolePermission)
    {
        _context.RolePermissions.Remove(rolePermission);
    }

    public async Task AssignPermissionAsync(RolePermission rolePermission)
    {
        await _context.RolePermissions.AddAsync(rolePermission);
    }

    public Task<List<Permission>> GetAllPermissionsAsync()
    {
        return _context.Permissions.AsNoTracking()
            .OrderBy(x => x.Module)
            .ThenBy(x => x.Name)
            .ToListAsync();
    }

    public Task<Permission?> GetPermissionByIdAsync(Guid id)
    {
        return _context.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    Task IRoleRepository.RemoveRoleAsync(UserRole userRole)
    {
        RemoveRole(userRole);
        return Task.CompletedTask;
    }

    Task IRoleRepository.RemovePermissionAsync(RolePermission rolePermission)
    {
        RemovePermission(rolePermission);
        return Task.CompletedTask;
    }
}
