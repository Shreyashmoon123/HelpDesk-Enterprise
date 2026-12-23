using HelpDesk.API.Authorization;
using HelpDesk.Application.DTOs.AuditLogs;
using HelpDesk.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[PermissionAuthorize("Roles.Manage")]
public class AuditLogsController : ControllerBase
{
    private readonly IAuditLogService _auditLogService;

    public AuditLogsController(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] AuditLogFilterRequest filter)
    {
        var result = await _auditLogService.GetAllAsync(filter);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _auditLogService.GetByIdAsync(id);

        if (result == null)
            return NotFound();

        return Ok(result);
    }
}