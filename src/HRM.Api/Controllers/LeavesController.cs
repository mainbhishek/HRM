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
    private readonly ILeaveBalanceService _balances;

    public LeavesController(ILeaveService leaves, ILeaveBalanceService balances)
    {
        _leaves = leaves;
        _balances = balances;
    }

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

    [HttpGet("balances")]
    public async Task<ActionResult<IReadOnlyList<LeaveBalanceDto>>> Balances(CancellationToken ct)
        => Ok(await _balances.GetMineAsync(User.GetUserId(), ct));

    [HttpGet("away")]
    public async Task<ActionResult<IReadOnlyList<LeaveRequestDto>>> Away([FromQuery] int days = 14, CancellationToken ct = default)
        => Ok(await _leaves.GetAwayAsync(days, ct));

    [HttpGet("pending"), Authorize(Roles = $"{Roles.Admin},{Roles.HR}")]
    public async Task<ActionResult<IReadOnlyList<LeaveRequestDto>>> Pending(CancellationToken ct)
        => Ok(await _leaves.GetPendingAsync(User.GetUserId(), ct));

    [HttpGet, Authorize(Roles = $"{Roles.Admin},{Roles.HR}")]
    public async Task<ActionResult<IReadOnlyList<LeaveRequestDto>>> All(CancellationToken ct)
        => Ok(await _leaves.GetAllAsync(ct));

    [HttpPost("{id:guid}/review"), Authorize(Roles = $"{Roles.Admin},{Roles.HR}")]
    public async Task<ActionResult<LeaveRequestDto>> Review(Guid id, [FromBody] ReviewLeaveRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        return Ok(await _leaves.ReviewAsync(id, User.GetUserId(), request, ct));
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<LeaveRequestDto>> Cancel(Guid id, CancellationToken ct)
        => Ok(await _leaves.CancelAsync(id, User.GetUserId(), ct));
}