using HelpDesk.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.API.Controllers;

[ApiController]
[Route("api/Tickets/{ticketId:guid}/attachments")]
public class TicketAttachmentsController : ControllerBase
{
    private readonly ITicketAttachmentService _service;

    public TicketAttachmentsController(ITicketAttachmentService service)
    {
        _service = service;
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload(
        Guid ticketId,
        [FromQuery] Guid userId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        try
        {
            if (file == null)
                return BadRequest(new { message = "File is required." });

            await using var stream = file.OpenReadStream();

            var result = await _service.UploadAsync(
                ticketId,
                userId,
                stream,
                file.FileName,
                file.ContentType,
                file.Length,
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