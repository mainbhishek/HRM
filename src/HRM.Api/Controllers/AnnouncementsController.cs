using HRM.Api.Extensions;
using HRM.Application.Announcements;
using HRM.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Api.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public sealed class AnnouncementsController : ControllerBase
{
    private readonly IAnnouncementService _announcements;
    public AnnouncementsController(IAnnouncementService announcements) => _announcements = announcements;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AnnouncementDto>>> Feed(CancellationToken ct)
        => Ok(await _announcements.GetFeedAsync(ct));

    [HttpGet("manage"), Authorize(Roles = $"{Roles.Admin},{Roles.HR}")]
    public async Task<ActionResult<IReadOnlyList<AnnouncementDto>>> Manage(CancellationToken ct)
        => Ok(await _announcements.GetAllAsync(ct));

    [HttpPost, Authorize(Roles = $"{Roles.Admin},{Roles.HR}")]
    public async Task<ActionResult<AnnouncementDto>> Create([FromBody] AnnouncementRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var name = User.Identity?.Name ?? "HR";
        var created = await _announcements.CreateAsync(User.GetUserId(), name, request, ct);
        return CreatedAtAction(nameof(Feed), created);
    }

    [HttpPut("{id:guid}"), Authorize(Roles = $"{Roles.Admin},{Roles.HR}")]
    public async Task<ActionResult<AnnouncementDto>> Update(Guid id, [FromBody] AnnouncementRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        return Ok(await _announcements.UpdateAsync(id, request, ct));
    }

    [HttpDelete("{id:guid}"), Authorize(Roles = $"{Roles.Admin},{Roles.HR}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _announcements.DeleteAsync(id, ct);
        return NoContent();
    }
}
