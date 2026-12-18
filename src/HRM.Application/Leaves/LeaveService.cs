using HRM.Application.Common.Exceptions;
using HRM.Application.Common.Interfaces;
using HRM.Domain.Entities;

namespace HRM.Application.Leaves;

public interface ILeaveService
{
    Task<LeaveRequestDto> ApplyAsync(Guid userId, ApplyLeaveRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<LeaveRequestDto>> GetMineAsync(Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<LeaveRequestDto>> GetPendingAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LeaveRequestDto>> GetAllAsync(CancellationToken ct = default);
    Task<LeaveRequestDto> ReviewAsync(Guid leaveId, Guid reviewerUserId, ReviewLeaveRequest request, CancellationToken ct = default);
}

public sealed class LeaveService : ILeaveService
{
    private readonly ILeaveRequestRepository _leaves;
    private readonly IEmployeeRepository _employees;

    public LeaveService(ILeaveRequestRepository leaves, IEmployeeRepository employees)
    {
        _leaves = leaves;
        _employees = employees;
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
        return Map(saved);
    }

    public async Task<IReadOnlyList<LeaveRequestDto>> GetMineAsync(Guid userId, CancellationToken ct = default)
    {
        var employee = await _employees.GetByUserIdAsync(userId, ct);
        if (employee is null) return Array.Empty<LeaveRequestDto>();
        return (await _leaves.GetByEmployeeAsync(employee.Id, ct)).Select(Map).ToList();
    }

    public async Task<IReadOnlyList<LeaveRequestDto>> GetPendingAsync(CancellationToken ct = default)
        => (await _leaves.GetPendingAsync(ct)).Select(Map).ToList();

    public async Task<IReadOnlyList<LeaveRequestDto>> GetAllAsync(CancellationToken ct = default)
        => (await _leaves.ListAllAsync(ct)).Select(Map).ToList();

    public async Task<LeaveRequestDto> ReviewAsync(Guid leaveId, Guid reviewerUserId, ReviewLeaveRequest request, CancellationToken ct = default)
    {
        var leave = await _leaves.GetByIdAsync(leaveId, ct)
            ?? throw new NotFoundException("Leave request not found.");
        if (leave.Status != LeaveStatuses.Pending)
            throw new ConflictException("Only pending leave requests can be reviewed.");
        if (request.Status is not (LeaveStatuses.Approved or LeaveStatuses.Rejected))
            throw new ValidationAppException("Review status must be Approved or Rejected.");

        var reviewerEmployee = await _employees.GetByUserIdAsync(reviewerUserId, ct);
        if (reviewerEmployee is not null && reviewerEmployee.Id == leave.EmployeeId)
            throw new ForbiddenAppException("You cannot review your own leave request.");

        leave.Status = request.Status;
        leave.ReviewedByUserId = reviewerUserId;
        leave.ReviewedAtUtc = DateTime.UtcNow;
        await _leaves.SaveChangesAsync(ct);

        var updated = await _leaves.GetByIdAsync(leaveId, ct) ?? leave;
        return Map(updated);
    }

    private static LeaveRequestDto Map(LeaveRequest l) => new()
    {
        Id = l.Id,
        EmployeeId = l.EmployeeId,
        EmployeeName = l.Employee is null ? string.Empty : $"{l.Employee.FirstName} {l.Employee.LastName}",
        EmployeeCode = l.Employee?.EmployeeCode ?? string.Empty,
        FromDate = l.FromDate,
        ToDate = l.ToDate,
        LeaveType = l.LeaveType,
        Reason = l.Reason,
        Status = l.Status,
        ReviewedByUserId = l.ReviewedByUserId,
        ReviewedAtUtc = l.ReviewedAtUtc,
        CreatedAtUtc = l.CreatedAtUtc
    };
}