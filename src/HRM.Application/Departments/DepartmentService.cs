using HRM.Application.Common.Exceptions;
using HRM.Application.Common.Interfaces;
using HRM.Domain.Entities;

namespace HRM.Application.Departments;

public interface IDepartmentService
{
    Task<IReadOnlyList<DepartmentDto>> ListAsync(CancellationToken ct = default);
    Task<DepartmentDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<DepartmentDto> CreateAsync(UpsertDepartmentRequest request, CancellationToken ct = default);
    Task<DepartmentDto> UpdateAsync(Guid id, UpsertDepartmentRequest request, CancellationToken ct = default);
}

public sealed class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departments;

    public DepartmentService(IDepartmentRepository departments) => _departments = departments;

    public async Task<IReadOnlyList<DepartmentDto>> ListAsync(CancellationToken ct = default)
        => (await _departments.ListAsync(ct)).Select(Map).ToList();

    public async Task<DepartmentDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var dept = await _departments.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Department not found.");
        return Map(dept);
    }

    public async Task<DepartmentDto> CreateAsync(UpsertDepartmentRequest request, CancellationToken ct = default)
    {
        var name = request.Name.Trim();
        if (await _departments.NameExistsAsync(name, null, ct))
            throw new ConflictException("A department with this name already exists.");

        var dept = new Department
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = request.Description?.Trim() ?? string.Empty
        };
        await _departments.AddAsync(dept, ct);
        await _departments.SaveChangesAsync(ct);
        return Map(dept);
    }

    public async Task<DepartmentDto> UpdateAsync(Guid id, UpsertDepartmentRequest request, CancellationToken ct = default)
    {
        var dept = await _departments.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Department not found.");
        var name = request.Name.Trim();
        if (await _departments.NameExistsAsync(name, id, ct))
            throw new ConflictException("A department with this name already exists.");

        dept.Name = name;
        dept.Description = request.Description?.Trim() ?? string.Empty;
        await _departments.SaveChangesAsync(ct);
        return Map(dept);
    }

    private static DepartmentDto Map(Department d) => new()
    {
        Id = d.Id,
        Name = d.Name,
        Description = d.Description
    };
}
