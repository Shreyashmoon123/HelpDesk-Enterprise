using HelpDesk.Application.DTOs.Tickets;
using HelpDesk.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.API.Controllers;

[ApiController]
[Route("api/Tickets/{ticketId:guid}/comments")]
public class TicketCommentsController : ControllerBase
{
    private readonly ITicketCommentService _service;

    public TicketCommentsController(ITicketCommentService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Add(
        Guid ticketId,
        [FromQuery] Guid userId,
        [FromBody] AddTicketCommentRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.AddAsync(
                ticketId,
                userId,
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetByTicketId(
        Guid ticketId,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByTicketIdAsync(
                ticketId,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}