using HRM.Application.Common.Interfaces;
using HRM.Domain.Entities;

namespace HRM.Application.Holidays;

public sealed class HolidayDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public string Type { get; set; } = string.Empty;
}

public interface IHolidayService
{
    Task<IReadOnlyList<HolidayDto>> GetUpcomingAsync(int take = 6, CancellationToken ct = default);
    Task<IReadOnlyList<HolidayDto>> GetYearAsync(int? year = null, CancellationToken ct = default);
}

public sealed class HolidayService : IHolidayService
{
    private readonly IHolidayRepository _holidays;
    public HolidayService(IHolidayRepository holidays) => _holidays = holidays;

    public async Task<IReadOnlyList<HolidayDto>> GetUpcomingAsync(int take = 6, CancellationToken ct = default)
        => (await _holidays.ListUpcomingAsync(take, ct)).Select(Map).ToList();

    public async Task<IReadOnlyList<HolidayDto>> GetYearAsync(int? year = null, CancellationToken ct = default)
        => (await _holidays.ListYearAsync(year ?? DateTime.UtcNow.Year, ct)).Select(Map).ToList();

    private static HolidayDto Map(Holiday h) => new()
    {
        Id = h.Id,
        Name = h.Name,
        Date = h.Date,
        Type = h.Type
    };
}
