using HRM.Application.Common.Interfaces;

namespace HRM.Application.Dashboard;

public sealed class DashboardDto
{
    public int EmployeeCount { get; set; }
    public int DepartmentCount { get; set; }
    public int PendingLeaveCount { get; set; }
}

public interface IDashboardService
{
    Task<DashboardDto> GetAsync(CancellationToken ct = default);
}

public sealed class DashboardService : IDashboardService
{
    private readonly IEmployeeRepository _employees;
    private readonly IDepartmentRepository _departments;
    private readonly ILeaveRequestRepository _leaves;

    public DashboardService(
        IEmployeeRepository employees,
        IDepartmentRepository departments,
        ILeaveRequestRepository leaves)
    {
        _employees = employees;
        _departments = departments;
        _leaves = leaves;
    }

    public async Task<DashboardDto> GetAsync(CancellationToken ct = default) => new()
    {
        EmployeeCount = await _employees.CountAsync(ct),
        DepartmentCount = await _departments.CountAsync(ct),
        PendingLeaveCount = await _leaves.CountPendingAsync(ct)
    };
}
