using HRM.Application.Common.Interfaces;
using HRM.Domain.Entities;

namespace HRM.Application.Leaves;

public sealed class LeaveBalanceDto
{
    public string LeaveType { get; set; } = string.Empty;
    public int Allocated { get; set; }
    public int Used { get; set; }
    public int Pending { get; set; }
    public int Remaining { get; set; }
}

public interface ILeaveBalanceService
{
    Task<IReadOnlyList<LeaveBalanceDto>> GetMineAsync(Guid userId, CancellationToken ct = default);
}

public sealed class LeaveBalanceService : ILeaveBalanceService
{
    private static readonly Dictionary<string, int> Allocations = new()
    {
        [LeaveTypes.Annual] = 18,
        [LeaveTypes.Sick] = 12,
        [LeaveTypes.Personal] = 6,
        [LeaveTypes.Wfh] = 24
    };

    private readonly IEmployeeRepository _employees;
    private readonly ILeaveRequestRepository _leaves;

    public LeaveBalanceService(IEmployeeRepository employees, ILeaveRequestRepository leaves)
    {
        _employees = employees;
        _leaves = leaves;
    }

    public async Task<IReadOnlyList<LeaveBalanceDto>> GetMineAsync(Guid userId, CancellationToken ct = default)
    {
        var employee = await _employees.GetByUserIdAsync(userId, ct);
        if (employee is null)
            return Allocations.Select(x => new LeaveBalanceDto
            {
                LeaveType = x.Key,
                Allocated = x.Value,
                Remaining = x.Value
            }).ToList();

        var year = DateTime.UtcNow.Year;
        var mine = await _leaves.GetByEmployeeAsync(employee.Id, ct);
        var yearLeaves = mine.Where(l => l.FromDate.Year == year || l.ToDate.Year == year).ToList();

        return Allocations.Select(pair =>
        {
            var used = yearLeaves
                .Where(l => l.LeaveType == pair.Key && l.Status == LeaveStatuses.Approved)
                .Sum(Days);
            var pending = yearLeaves
                .Where(l => l.LeaveType == pair.Key && l.Status == LeaveStatuses.Pending)
                .Sum(Days);
            return new LeaveBalanceDto
            {
                LeaveType = pair.Key,
                Allocated = pair.Value,
                Used = used,
                Pending = pending,
                Remaining = Math.Max(0, pair.Value - used)
            };
        }).ToList();
    }

    private static int Days(LeaveRequest l)
        => Math.Max(1, l.ToDate.DayNumber - l.FromDate.DayNumber + 1);
}