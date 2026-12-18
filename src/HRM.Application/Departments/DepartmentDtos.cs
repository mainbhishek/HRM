using System.ComponentModel.DataAnnotations;

namespace HRM.Application.Departments;

public sealed class DepartmentDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public sealed class UpsertDepartmentRequest
{
    [Required, MinLength(2), MaxLength(120)] public string Name { get; set; } = string.Empty;
    [MaxLength(500)] public string Description { get; set; } = string.Empty;
}
