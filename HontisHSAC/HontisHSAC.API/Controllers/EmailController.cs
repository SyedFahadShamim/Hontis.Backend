using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using HontisHSAC.API.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HontisHSAC.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmailController : ControllerBase
{
    private readonly IEmailService _emailService;

    public EmailController(IEmailService emailService)
    {
        _emailService = emailService;
    }

    private int GetUserId()
    {
        var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(value, out var id) ? id : 0;
    }

    private string GetUsername() => User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";

    [HttpGet("folders")]
    [RequirePermission("EMAIL_ACCESS")]
    public async Task<ActionResult<List<EmailFolderDto>>> GetFolders()
    {
        try
        {
            var folders = await _emailService.GetFoldersAsync();
            return Ok(folders);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to connect to mail server.", detail = ex.Message });
        }
    }

    [HttpGet("messages")]
    [RequirePermission("EMAIL_ACCESS")]
    public async Task<ActionResult> GetMessages([FromQuery] EmailQueryParams queryParams)
    {
        try
        {
            var (messages, totalCount) = await _emailService.GetMessagesAsync(queryParams);
            return Ok(new
            {
                items = messages,
                totalCount,
                page = queryParams.Page,
                pageSize = queryParams.PageSize,
                totalPages = (int)Math.Ceiling((double)totalCount / queryParams.PageSize)
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to fetch messages.", detail = ex.Message });
        }
    }

    [HttpGet("messages/{folder}/{uniqueId}")]
    [RequirePermission("EMAIL_ACCESS")]
    public async Task<ActionResult<EmailMessageDetailDto>> GetMessage(string folder, string uniqueId)
    {
        try
        {
            var message = await _emailService.GetMessageAsync(folder, uniqueId);
            if (message == null)
                return NotFound(new { message = "Message not found." });
            return Ok(message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to fetch message.", detail = ex.Message });
        }
    }

    [HttpPost("send")]
    [RequirePermission("EMAIL_ACCESS")]
    public async Task<IActionResult> Send([FromBody] SendEmailRequest request)
    {
        try
        {
            await _emailService.SendAsync(request, GetUsername(), GetUserId());
            return Ok(new { message = "Email sent successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to send email.", detail = ex.Message });
        }
    }

    [HttpPost("reply/{folder}/{uniqueId}")]
    [RequirePermission("EMAIL_ACCESS")]
    public async Task<IActionResult> Reply(string folder, string uniqueId, [FromBody] ReplyEmailRequest request)
    {
        try
        {
            await _emailService.ReplyAsync(folder, uniqueId, request, GetUsername(), GetUserId());
            return Ok(new { message = "Reply sent successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to send reply.", detail = ex.Message });
        }
    }

    [HttpPost("forward/{folder}/{uniqueId}")]
    [RequirePermission("EMAIL_ACCESS")]
    public async Task<IActionResult> Forward(string folder, string uniqueId, [FromBody] ForwardEmailRequest request)
    {
        try
        {
            await _emailService.ForwardAsync(folder, uniqueId, request, GetUsername(), GetUserId());
            return Ok(new { message = "Email forwarded successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to forward email.", detail = ex.Message });
        }
    }

    [HttpDelete("messages/{folder}/{uniqueId}")]
    [RequirePermission("EMAIL_ACCESS")]
    public async Task<IActionResult> Delete(string folder, string uniqueId)
    {
        try
        {
            await _emailService.DeleteMessageAsync(folder, uniqueId);
            return Ok(new { message = "Message deleted." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to delete message.", detail = ex.Message });
        }
    }

    [HttpPatch("messages/{folder}/{uniqueId}/read")]
    [RequirePermission("EMAIL_ACCESS")]
    public async Task<IActionResult> MarkRead(string folder, string uniqueId, [FromBody] MarkReadRequest request)
    {
        try
        {
            await _emailService.MarkReadAsync(folder, uniqueId, request.IsRead);
            return Ok(new { message = "Message updated." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to update message.", detail = ex.Message });
        }
    }

    [HttpPatch("messages/{folder}/{uniqueId}/move")]
    [RequirePermission("EMAIL_ACCESS")]
    public async Task<IActionResult> Move(string folder, string uniqueId, [FromBody] MoveMessageRequest request)
    {
        try
        {
            await _emailService.MoveMessageAsync(folder, uniqueId, request.TargetFolder);
            return Ok(new { message = "Message moved." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to move message.", detail = ex.Message });
        }
    }

    [HttpGet("messages/{folder}/{uniqueId}/attachments/{fileName}")]
    [RequirePermission("EMAIL_ACCESS")]
    public async Task<IActionResult> DownloadAttachment(string folder, string uniqueId, string fileName)
    {
        try
        {
            var bytes = await _emailService.GetAttachmentBytesAsync(folder, uniqueId, fileName);
            return File(bytes, "application/octet-stream", fileName);
        }
        catch (FileNotFoundException)
        {
            return NotFound(new { message = "Attachment not found." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to download attachment.", detail = ex.Message });
        }
    }

    [HttpGet("drafts")]
    [RequirePermission("EMAIL_ACCESS")]
    public async Task<ActionResult<List<DraftListDto>>> GetDrafts()
    {
        var drafts = await _emailService.GetDraftsAsync(GetUserId());
        return Ok(drafts);
    }

    [HttpGet("drafts/{id:long}")]
    [RequirePermission("EMAIL_ACCESS")]
    public async Task<ActionResult<DraftDetailDto>> GetDraft(long id)
    {
        var draft = await _emailService.GetDraftAsync(id, GetUserId());
        if (draft == null)
            return NotFound(new { message = "Draft not found." });
        return Ok(draft);
    }

    [HttpPost("drafts")]
    [RequirePermission("EMAIL_ACCESS")]
    public async Task<ActionResult<DraftDetailDto>> SaveDraft([FromBody] SaveDraftRequest request)
    {
        var draft = await _emailService.SaveDraftAsync(request, GetUserId());
        return CreatedAtAction(nameof(GetDraft), new { id = draft.EmailDraftId }, draft);
    }

    [HttpPut("drafts/{id:long}")]
    [RequirePermission("EMAIL_ACCESS")]
    public async Task<ActionResult<DraftDetailDto>> UpdateDraft(long id, [FromBody] SaveDraftRequest request)
    {
        try
        {
            var draft = await _emailService.UpdateDraftAsync(id, request, GetUserId());
            return Ok(draft);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("drafts/{id:long}")]
    [RequirePermission("EMAIL_ACCESS")]
    public async Task<IActionResult> DeleteDraft(long id)
    {
        try
        {
            await _emailService.DeleteDraftAsync(id, GetUserId());
            return Ok(new { message = "Draft deleted." });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
