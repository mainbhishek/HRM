using HRM.Application.Holidays;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Api.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public sealed class HolidaysController : ControllerBase
{
    private readonly IHolidayService _holidays;
    public HolidaysController(IHolidayService holidays) => _holidays = holidays;

    [HttpGet("upcoming")]
    public async Task<ActionResult<IReadOnlyList<HolidayDto>>> Upcoming([FromQuery] int take = 6, CancellationToken ct = default)
        => Ok(await _holidays.GetUpcomingAsync(Math.Clamp(take, 1, 20), ct));

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<HolidayDto>>> Year([FromQuery] int? year, CancellationToken ct = default)
        => Ok(await _holidays.GetYearAsync(year, ct));
}
