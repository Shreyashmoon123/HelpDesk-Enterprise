using HelpDesk.API.Authorization;
using HelpDesk.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[PermissionAuthorize("Reports.View")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service)
    {
        _service = service;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var result = await _service.GetSummaryAsync();
        return Ok(result);
    }

    [HttpGet("tickets-by-status")]
    public async Task<IActionResult> GetTicketsByStatus()
    {
        var result = await _service.GetStatusStatisticsAsync();
        return Ok(result);
    }

    [HttpGet("tickets-by-priority")]
    public async Task<IActionResult> GetTicketsByPriority()
    {
        var result = await _service.GetPriorityStatisticsAsync();
        return Ok(result);
    }

    [HttpGet("agent-statistics")]
    public async Task<IActionResult> GetAgentStatistics()
    {
        var result = await _service.GetAgentStatisticsAsync();
        return Ok(result);
    }

    [HttpGet("monthly-trends")]
    public async Task<IActionResult> GetMonthlyTrends(
        [FromQuery] int months = 6)
    {
        try
        {
            var result = await _service.GetMonthlyTrendsAsync(months);
            return Ok(result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpGet("recent-tickets")]
    public async Task<IActionResult> GetRecentTickets(
        [FromQuery] int count = 10)
    {
        try
        {
            var result = await _service.GetRecentTicketsAsync(count);
            return Ok(result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }
}