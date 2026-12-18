using HRM.Api.Extensions;
using HRM.Application.Leaves;
using HRM.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Api.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public sealed class LeavesController : ControllerBase
{
    private readonly ILeaveService _leaves;
    public LeavesController(ILeaveService leaves) => _leaves = leaves;

    [HttpPost]
    public async Task<ActionResult<LeaveRequestDto>> Apply([FromBody] ApplyLeaveRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var leave = await _leaves.ApplyAsync(User.GetUserId(), request, ct);
        return CreatedAtAction(nameof(Mine), null, leave);
    }

    [HttpGet("mine")]
    public async Task<ActionResult<IReadOnlyList<LeaveRequestDto>>> Mine(CancellationToken ct)
        => Ok(await _leaves.GetMineAsync(User.GetUserId(), ct));

    [HttpGet("pending"), Authorize(Roles = $"{Roles.Admin},{Roles.HR}")]
    public async Task<ActionResult<IReadOnlyList<LeaveRequestDto>>> Pending(CancellationToken ct)
        => Ok(await _leaves.GetPendingAsync(ct));

    [HttpPost("{id:guid}/review"), Authorize(Roles = $"{Roles.Admin},{Roles.HR}")]
    public async Task<ActionResult<LeaveRequestDto>> Review(Guid id, [FromBody] ReviewLeaveRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        return Ok(await _leaves.ReviewAsync(id, User.GetUserId(), request, ct));
    }
}
