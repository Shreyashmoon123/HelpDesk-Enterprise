using HelpDesk.API.Authorization;
using HelpDesk.Application.DTOs.Reports;
using HelpDesk.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[PermissionAuthorize("Reports.View")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("tickets")]
    public async Task<IActionResult> GetTickets(
        [FromQuery] TicketReportFilterRequest filter)
    {
        var result = await _reportService.GetTicketsAsync(filter);

        return Ok(result);
    }

    [HttpGet("tickets/export")]
    public async Task<IActionResult> ExportTickets(
        [FromQuery] TicketReportFilterRequest filter)
    {
        var file = await _reportService.ExportTicketsCsvAsync(filter);

        var fileName =
            $"TicketReport_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv";

        return File(file, "text/csv", fileName);
    }
}