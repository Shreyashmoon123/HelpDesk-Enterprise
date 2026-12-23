using HelpDesk.API.Authorization;
using HelpDesk.Application.DTOs.SystemSettings;
using HelpDesk.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[PermissionAuthorize("Roles.Manage")]
public class SystemSettingsController : ControllerBase
{
    private readonly ISystemSettingService _service;

    public SystemSettingsController(ISystemSettingService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();

        return Ok(result);
    }

    [HttpGet("{key}")]
    public async Task<IActionResult> GetByKey(string key)
    {
        var result = await _service.GetByKeyAsync(key);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPut("{key}")]
    public async Task<IActionResult> Save(
        string key,
        [FromBody] UpdateSystemSettingRequest request)
    {
        var result = await _service.SaveAsync(key, request);

        return Ok(result);
    }
}