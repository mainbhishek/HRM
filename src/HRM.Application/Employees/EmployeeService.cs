using HRM.Application.Common.Exceptions;
using HRM.Application.Common.Interfaces;
using HRM.Domain.Entities;

namespace HRM.Application.Employees;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeDto>> SearchAsync(string? search, CancellationToken ct = default);
    Task<EmployeeDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<EmployeeDto> GetMyProfileAsync(Guid userId, CancellationToken ct = default);
    Task<EmployeeDto> CreateAsync(UpsertEmployeeRequest request, CancellationToken ct = default);
    Task<EmployeeDto> UpdateAsync(Guid id, UpsertEmployeeRequest request, CancellationToken ct = default);
}

public sealed class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employees;
    private readonly IDepartmentRepository _departments;
    private readonly IUserRepository _users;

    public EmployeeService(
        IEmployeeRepository employees,
        IDepartmentRepository departments,
        IUserRepository users)
    {
        _employees = employees;
        _departments = departments;
        _users = users;
    }

    public async Task<IReadOnlyList<EmployeeDto>> SearchAsync(string? search, CancellationToken ct = default)
        => (await _employees.SearchAsync(search, ct)).Select(Map).ToList();

    public async Task<EmployeeDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var emp = await _employees.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Employee not found.");
        return Map(emp);
    }

    public async Task<EmployeeDto> GetMyProfileAsync(Guid userId, CancellationToken ct = default)
    {
        var emp = await _employees.GetByUserIdAsync(userId, ct)
            ?? throw new NotFoundException("No employee profile is linked to your account.");
        return Map(emp);
    }

    public async Task<EmployeeDto> CreateAsync(UpsertEmployeeRequest request, CancellationToken ct = default)
    {
        await EnsureDepartmentAsync(request.DepartmentId, ct);
        ValidateStatus(request.Status);
        var code = request.EmployeeCode.Trim().ToUpperInvariant();
        if (await _employees.CodeExistsAsync(code, null, ct))
            throw new ConflictException("Employee code already exists.");

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _employees.GetByEmailAsync(email, ct) is not null)
            throw new ConflictException("An employee with this email already exists.");

        var linkedUserId = request.UserId ?? (await _users.GetByEmailAsync(email, ct))?.Id;

        var emp = new Employee
        {
            Id = Guid.NewGuid(),
            UserId = linkedUserId,
            EmployeeCode = code,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            Phone = request.Phone?.Trim() ?? string.Empty,
            DepartmentId = request.DepartmentId,
            JobTitle = request.JobTitle.Trim(),
            HireDate = request.HireDate,
            Status = request.Status.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
        await _employees.AddAsync(emp, ct);
        await _employees.SaveChangesAsync(ct);

        var created = await _employees.GetByIdAsync(emp.Id, ct) ?? emp;
        return Map(created);
    }

    public async Task<EmployeeDto> UpdateAsync(Guid id, UpsertEmployeeRequest request, CancellationToken ct = default)
    {
        var emp = await _employees.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Employee not found.");
        await EnsureDepartmentAsync(request.DepartmentId, ct);
        ValidateStatus(request.Status);

        var code = request.EmployeeCode.Trim().ToUpperInvariant();
        if (await _employees.CodeExistsAsync(code, id, ct))
            throw new ConflictException("Employee code already exists.");

        var email = request.Email.Trim().ToLowerInvariant();
        var existing = await _employees.GetByEmailAsync(email, ct);
        if (existing is not null && existing.Id != id)
            throw new ConflictException("An employee with this email already exists.");

        emp.UserId = request.UserId ?? emp.UserId ?? (await _users.GetByEmailAsync(email, ct))?.Id;
        emp.EmployeeCode = code;
        emp.FirstName = request.FirstName.Trim();
        emp.LastName = request.LastName.Trim();
        emp.Email = email;
        emp.Phone = request.Phone?.Trim() ?? string.Empty;
        emp.DepartmentId = request.DepartmentId;
        emp.JobTitle = request.JobTitle.Trim();
        emp.HireDate = request.HireDate;
        emp.Status = request.Status.Trim();
        await _employees.SaveChangesAsync(ct);

        var updated = await _employees.GetByIdAsync(id, ct) ?? emp;
        return Map(updated);
    }

    private async Task EnsureDepartmentAsync(Guid departmentId, CancellationToken ct)
    {
        _ = await _departments.GetByIdAsync(departmentId, ct)
            ?? throw new ValidationAppException("Department does not exist.");
    }

    private static void ValidateStatus(string status)
    {
        if (status is not (EmployeeStatuses.Active or EmployeeStatuses.Inactive))
            throw new ValidationAppException("Status must be Active or Inactive.");
    }

    private static EmployeeDto Map(Employee e) => new()
    {
        Id = e.Id,
        UserId = e.UserId,
        EmployeeCode = e.EmployeeCode,
        FirstName = e.FirstName,
        LastName = e.LastName,
        Email = e.Email,
        Phone = e.Phone,
        DepartmentId = e.DepartmentId,
        DepartmentName = e.Department?.Name ?? string.Empty,
        JobTitle = e.JobTitle,
        HireDate = e.HireDate,
        Status = e.Status,
        CreatedAtUtc = e.CreatedAtUtc
    };
}
