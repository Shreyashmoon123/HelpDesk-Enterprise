
using System.Security.Claims;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.API.Authorization;

public class PermissionAuthorizationHandler
    : AuthorizationHandler<PermissionRequirement>
{
    private readonly ApplicationDbContext _context;

    public PermissionAuthorizationHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var userIdValue = context.User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return;

        var hasPermission = await _context.UserRoles
            .AnyAsync(userRole =>
                userRole.UserId == userId &&
                userRole.Role.IsActive &&
                userRole.Role.RolePermissions.Any(rolePermission =>
                    rolePermission.Permission.Name == requirement.Permission));

        if (hasPermission)
            context.Succeed(requirement);
    }
}
