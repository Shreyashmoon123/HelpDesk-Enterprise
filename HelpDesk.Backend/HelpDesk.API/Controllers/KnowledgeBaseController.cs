using System.Security.Claims;
using HelpDesk.API.Authorization;
using HelpDesk.Application.DTOs.KnowledgeBase;
using HelpDesk.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KnowledgeBaseController : ControllerBase
{
    private readonly IKnowledgeBaseService _service;

    public KnowledgeBaseController(IKnowledgeBaseService service)
    {
        _service = service;
    }

    [HttpPost]
    [PermissionAuthorize("KnowledgeBase.Create")]
    public async Task<IActionResult> Create(
        [FromBody] CreateKnowledgeArticleRequest request)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        try
        {
            var result = await _service.CreateAsync(userId.Value, request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpGet]
    [PermissionAuthorize("KnowledgeBase.View")]
    public async Task<IActionResult> GetPublished(
        [FromQuery] string? search,
        [FromQuery] string? category)
    {
        var result = await _service.GetPublishedAsync(search, category);
        return Ok(result);
    }

    [HttpGet("my-articles")]
    [PermissionAuthorize("KnowledgeBase.View")]
    public async Task<IActionResult> GetMyArticles()
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        var result = await _service.GetMyArticlesAsync(userId.Value);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [PermissionAuthorize("KnowledgeBase.View")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = GetCurrentUserId();

        var result = await _service.GetByIdAsync(id, userId);

        if (result is null)
            return NotFound(new { message = "Knowledge article not found." });

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [PermissionAuthorize("KnowledgeBase.Edit")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateKnowledgeArticleRequest request)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        try
        {
            var result = await _service.UpdateAsync(id, userId.Value, request);

            if (result is null)
                return NotFound(new { message = "Article not found or access denied." });

            return Ok(result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpPatch("{id:guid}/publish")]
    [PermissionAuthorize("KnowledgeBase.Publish")]
    public async Task<IActionResult> Publish(Guid id)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        var result = await _service.PublishAsync(id, userId.Value);

        if (!result)
            return NotFound(new { message = "Article not found or access denied." });

        return Ok(new { message = "Knowledge article published successfully." });
    }

    [HttpDelete("{id:guid}")]
    [PermissionAuthorize("KnowledgeBase.Delete")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        var result = await _service.DeleteAsync(id, userId.Value);

        if (!result)
            return NotFound(new { message = "Article not found or access denied." });

        return NoContent();
    }

    private Guid? GetCurrentUserId()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(userIdValue, out var userId)
            ? userId
            : null;
    }
}
