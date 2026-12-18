using HRM.Application.Common.Interfaces;
using HRM.Application.Leaves;

namespace HRM.Application.Dashboard;

public sealed class DashboardDto
{
    public int EmployeeCount { get; set; }
    public int DepartmentCount { get; set; }
    public int PendingLeaveCount { get; set; }
}

public interface IDashboardService
{
    Task<DashboardDto> GetAsync(Guid userId, CancellationToken ct = default);
}

public sealed class DashboardService : IDashboardService
{
    private readonly IEmployeeRepository _employees;
    private readonly IDepartmentRepository _departments;
    private readonly ILeaveService _leaves;
    private readonly IUserRepository _users;

    public DashboardService(
        IEmployeeRepository employees,
        IDepartmentRepository departments,
        ILeaveService leaves,
        IUserRepository users)
    {
        _employees = employees;
        _departments = departments;
        _leaves = leaves;
        _users = users;
    }

    public async Task<DashboardDto> GetAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(userId, ct);
        var pending = 0;
        if (user is not null && (user.Role is Domain.Entities.Roles.Admin or Domain.Entities.Roles.HR))
            pending = (await _leaves.GetPendingAsync(userId, ct)).Count;

        return new DashboardDto
        {
            EmployeeCount = await _employees.CountAsync(ct),
            DepartmentCount = await _departments.CountAsync(ct),
            PendingLeaveCount = pending
        };
    }
}
