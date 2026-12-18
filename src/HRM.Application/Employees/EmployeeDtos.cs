using System.ComponentModel.DataAnnotations;

namespace HRM.Application.Employees;

public sealed class EmployeeDto
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public DateOnly HireDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public sealed class UpsertEmployeeRequest
{
    [Required, MaxLength(32)] public string EmployeeCode { get; set; } = string.Empty;
    [Required, MaxLength(80)] public string FirstName { get; set; } = string.Empty;
    [Required, MaxLength(80)] public string LastName { get; set; } = string.Empty;
    [Required, EmailAddress, MaxLength(256)] public string Email { get; set; } = string.Empty;
    [MaxLength(40)] public string Phone { get; set; } = string.Empty;
    [Required] public Guid DepartmentId { get; set; }
    [Required, MaxLength(120)] public string JobTitle { get; set; } = string.Empty;
    [Required] public DateOnly HireDate { get; set; }
    [Required, MaxLength(32)] public string Status { get; set; } = "Active";
    public Guid? UserId { get; set; }
}
