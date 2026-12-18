using HRM.Application.Common.Exceptions;
using HRM.Application.Common.Interfaces;
using HRM.Domain.Entities;

namespace HRM.Application.Leaves;

public interface ILeaveService
{
    Task<LeaveRequestDto> ApplyAsync(Guid userId, ApplyLeaveRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<LeaveRequestDto>> GetMineAsync(Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<LeaveRequestDto>> GetPendingAsync(Guid reviewerUserId, CancellationToken ct = default);
    Task<IReadOnlyList<LeaveRequestDto>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LeaveRequestDto>> GetAwayAsync(int daysAhead = 14, CancellationToken ct = default);
    Task<LeaveRequestDto> ReviewAsync(Guid leaveId, Guid reviewerUserId, ReviewLeaveRequest request, CancellationToken ct = default);
    Task<LeaveRequestDto> CancelAsync(Guid leaveId, Guid userId, CancellationToken ct = default);
}

public sealed class LeaveService : ILeaveService
{
    private readonly ILeaveRequestRepository _leaves;
    private readonly IEmployeeRepository _employees;
    private readonly IUserRepository _users;

    public LeaveService(ILeaveRequestRepository leaves, IEmployeeRepository employees, IUserRepository users)
    {
        _leaves = leaves;
        _employees = employees;
        _users = users;
    }

    public async Task<LeaveRequestDto> ApplyAsync(Guid userId, ApplyLeaveRequest request, CancellationToken ct = default)
    {
        var employee = await _employees.GetByUserIdAsync(userId, ct)
            ?? throw new ValidationAppException("No employee profile is linked to your account. Contact HR.");
        if (employee.Status != EmployeeStatuses.Active)
            throw new ValidationAppException("Inactive employees cannot apply for leave.");
        if (request.ToDate < request.FromDate)
            throw new ValidationAppException("To date must be on or after from date.");
        if (!LeaveTypes.All.Contains(request.LeaveType))
            throw new ValidationAppException("Leave type must be Annual, Sick, Personal, or WFH.");

        var leave = new LeaveRequest
        {
            Id = Guid.NewGuid(),
            EmployeeId = employee.Id,
            FromDate = request.FromDate,
            ToDate = request.ToDate,
            LeaveType = request.LeaveType,
            Reason = request.Reason.Trim(),
            Status = LeaveStatuses.Pending,
            CreatedAtUtc = DateTime.UtcNow
        };
        await _leaves.AddAsync(leave, ct);
        await _leaves.SaveChangesAsync(ct);

        var saved = await _leaves.GetByIdAsync(leave.Id, ct) ?? leave;
        return await MapAsync(saved, ct);
    }

    public async Task<IReadOnlyList<LeaveRequestDto>> GetMineAsync(Guid userId, CancellationToken ct = default)
    {
        var employee = await _employees.GetByUserIdAsync(userId, ct);
        if (employee is null) return Array.Empty<LeaveRequestDto>();
        var list = await _leaves.GetByEmployeeAsync(employee.Id, ct);
        var mapped = new List<LeaveRequestDto>();
        foreach (var l in list) mapped.Add(await MapAsync(l, ct));
        return mapped;
    }

    public async Task<IReadOnlyList<LeaveRequestDto>> GetPendingAsync(Guid reviewerUserId, CancellationToken ct = default)
    {
        var reviewer = await _users.GetByIdAsync(reviewerUserId, ct)
            ?? throw new UnauthorizedAppException("Authenticated user was not found.");
        var reviewerEmployee = await _employees.GetByUserIdAsync(reviewerUserId, ct);
        var pending = await _leaves.GetPendingAsync(ct);

        var result = new List<LeaveRequestDto>();
        foreach (var leave in pending)
        {
            if (reviewerEmployee is not null && leave.EmployeeId == reviewerEmployee.Id)
                continue; // never show own leave in the review queue

            var applicantRole = await GetApplicantRoleAsync(leave, ct);
            if (!CanReviewApplicant(reviewer.Role, applicantRole))
                continue;

            result.Add(await MapAsync(leave, ct));
        }
        return result;
    }

    public async Task<IReadOnlyList<LeaveRequestDto>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _leaves.ListAllAsync(ct);
        var mapped = new List<LeaveRequestDto>();
        foreach (var l in list) mapped.Add(await MapAsync(l, ct));
        return mapped;
    }

    public async Task<IReadOnlyList<LeaveRequestDto>> GetAwayAsync(int daysAhead = 14, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var until = today.AddDays(Math.Clamp(daysAhead, 1, 60));
        var list = await _leaves.GetApprovedInRangeAsync(today, until, ct);
        var mapped = new List<LeaveRequestDto>();
        foreach (var l in list) mapped.Add(await MapAsync(l, ct));
        return mapped;
    }

    public async Task<LeaveRequestDto> ReviewAsync(Guid leaveId, Guid reviewerUserId, ReviewLeaveRequest request, CancellationToken ct = default)
    {
        var leave = await _leaves.GetByIdAsync(leaveId, ct)
            ?? throw new NotFoundException("Leave request not found.");
        if (leave.Status != LeaveStatuses.Pending)
            throw new ConflictException("Only pending leave requests can be reviewed.");
        if (request.Status is not (LeaveStatuses.Approved or LeaveStatuses.Rejected))
            throw new ValidationAppException("Review status must be Approved or Rejected.");

        var reviewer = await _users.GetByIdAsync(reviewerUserId, ct)
            ?? throw new UnauthorizedAppException("Authenticated user was not found.");
        var reviewerEmployee = await _employees.GetByUserIdAsync(reviewerUserId, ct);
        if (reviewerEmployee is not null && reviewerEmployee.Id == leave.EmployeeId)
            throw new ForbiddenAppException("You cannot review your own leave request.");

        var applicantRole = await GetApplicantRoleAsync(leave, ct);
        if (!CanReviewApplicant(reviewer.Role, applicantRole))
        {
            throw new ForbiddenAppException(
                applicantRole is Roles.HR or Roles.Admin
                    ? "HR and Admin leave requests can only be approved or rejected by Admin."
                    : "You are not allowed to review this leave request.");
        }

        leave.Status = request.Status;
        leave.ReviewedByUserId = reviewerUserId;
        leave.ReviewedAtUtc = DateTime.UtcNow;
        await _leaves.SaveChangesAsync(ct);

        var updated = await _leaves.GetByIdAsync(leaveId, ct) ?? leave;
        return await MapAsync(updated, ct);
    }

    public async Task<LeaveRequestDto> CancelAsync(Guid leaveId, Guid userId, CancellationToken ct = default)
    {
        var leave = await _leaves.GetByIdAsync(leaveId, ct)
            ?? throw new NotFoundException("Leave request not found.");
        if (leave.Status != LeaveStatuses.Pending)
            throw new ConflictException("Only pending leave requests can be cancelled.");

        var employee = await _employees.GetByUserIdAsync(userId, ct)
            ?? throw new ForbiddenAppException("No employee profile is linked to your account.");
        if (leave.EmployeeId != employee.Id)
            throw new ForbiddenAppException("You can only cancel your own leave requests.");

        leave.Status = LeaveStatuses.Cancelled;
        leave.ReviewedAtUtc = DateTime.UtcNow;
        await _leaves.SaveChangesAsync(ct);

        var updated = await _leaves.GetByIdAsync(leaveId, ct) ?? leave;
        return await MapAsync(updated, ct);
    }

    private async Task<string> GetApplicantRoleAsync(LeaveRequest leave, CancellationToken ct)
    {
        var employee = leave.Employee ?? await _employees.GetByIdAsync(leave.EmployeeId, ct);
        if (employee?.UserId is not Guid userId)
            return Roles.Employee;
        var user = await _users.GetByIdAsync(userId, ct);
        return user?.Role ?? Roles.Employee;
    }

    /// <summary>
    /// Employees: Admin or HR. HR/Admin applicants: Admin only.
    /// </summary>
    private static bool CanReviewApplicant(string reviewerRole, string applicantRole)
    {
        if (applicantRole is Roles.HR or Roles.Admin)
            return reviewerRole == Roles.Admin;
        return reviewerRole is Roles.Admin or Roles.HR;
    }

    private async Task<LeaveRequestDto> MapAsync(LeaveRequest l, CancellationToken ct)
    {
        var applicantRole = await GetApplicantRoleAsync(l, ct);
        return new LeaveRequestDto
        {
            Id = l.Id,
            EmployeeId = l.EmployeeId,
            EmployeeName = l.Employee is null ? string.Empty : $"{l.Employee.FirstName} {l.Employee.LastName}",
            EmployeeCode = l.Employee?.EmployeeCode ?? string.Empty,
            FromDate = l.FromDate,
            ToDate = l.ToDate,
            DayCount = Math.Max(1, l.ToDate.DayNumber - l.FromDate.DayNumber + 1),
            LeaveType = l.LeaveType,
            Reason = l.Reason,
            Status = l.Status,
            ApplicantRole = applicantRole,
            ReviewedByUserId = l.ReviewedByUserId,
            ReviewedAtUtc = l.ReviewedAtUtc,
            CreatedAtUtc = l.CreatedAtUtc
        };
    }
}
