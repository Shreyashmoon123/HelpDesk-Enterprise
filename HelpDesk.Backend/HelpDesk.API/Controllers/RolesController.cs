using HelpDesk.API.Authorization;
using HelpDesk.Application.DTOs.Roles;
using HelpDesk.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[PermissionAuthorize("Roles.Manage")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _service;

    public RolesController(IRoleService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateRoleRequest request)
    {
        var result = await _service.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateRoleRequest request)
    {
        var result = await _service.UpdateAsync(id, request);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("users/{userId:guid}")]
    public async Task<IActionResult> GetUserRoles(Guid userId)
    {
        var result = await _service.GetUserRolesAsync(userId);
        return Ok(result);
    }

    [HttpPost("{roleId:guid}/users/{userId:guid}")]
    public async Task<IActionResult> AssignRole(
        Guid roleId,
        Guid userId)
    {
        await _service.AssignRoleAsync(roleId, userId);
        return NoContent();
    }

    [HttpDelete("{roleId:guid}/users/{userId:guid}")]
    public async Task<IActionResult> RemoveRole(
        Guid roleId,
        Guid userId)
    {
        await _service.RemoveRoleAsync(roleId, userId);
        return NoContent();
    }

    [HttpGet("{roleId:guid}/permissions")]
    public async Task<IActionResult> GetRolePermissions(Guid roleId)
    {
        var result = await _service.GetRolePermissionsAsync(roleId);
        return Ok(result);
    }

    [HttpPost("{roleId:guid}/permissions/{permissionId:guid}")]
    public async Task<IActionResult> AssignPermission(
        Guid roleId,
        Guid permissionId)
    {
        await _service.AssignPermissionAsync(roleId, permissionId);
        return NoContent();
    }

    [HttpDelete("{roleId:guid}/permissions/{permissionId:guid}")]
    public async Task<IActionResult> RemovePermission(
        Guid roleId,
        Guid permissionId)
    {
        await _service.RemovePermissionAsync(roleId, permissionId);
        return NoContent();
    }
}