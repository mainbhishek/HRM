using System.ComponentModel.DataAnnotations;

namespace HRM.Web.Models;

public sealed class LoginFormModel
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}

public sealed class RegisterFormModel
{
    [Required, EmailAddress, MaxLength(256)] public string Email { get; set; } = string.Empty;
    [Required, MinLength(8), MaxLength(100)] public string Password { get; set; } = string.Empty;
    [Required, MinLength(2), MaxLength(100)] public string DisplayName { get; set; } = string.Empty;
}

public sealed class AuthResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = "Employee";
}

public sealed class DashboardDto
{
    public int EmployeeCount { get; set; }
    public int DepartmentCount { get; set; }
    public int PendingLeaveCount { get; set; }
}

public sealed class DepartmentDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public sealed class DepartmentFormModel
{
    [Required, MinLength(2), MaxLength(120)] public string Name { get; set; } = string.Empty;
    [MaxLength(500)] public string Description { get; set; } = string.Empty;
}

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

public sealed class EmployeeFormModel
{
    [Required, MaxLength(32)] public string EmployeeCode { get; set; } = string.Empty;
    [Required, MaxLength(80)] public string FirstName { get; set; } = string.Empty;
    [Required, MaxLength(80)] public string LastName { get; set; } = string.Empty;
    [Required, EmailAddress, MaxLength(256)] public string Email { get; set; } = string.Empty;
    [MaxLength(40)] public string Phone { get; set; } = string.Empty;
    [Required] public Guid DepartmentId { get; set; }
    [Required, MaxLength(120)] public string JobTitle { get; set; } = string.Empty;
    [Required] public DateOnly HireDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Required, MaxLength(32)] public string Status { get; set; } = "Active";
    public Guid? UserId { get; set; }
}

public sealed class LeaveRequestDto
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public int DayCount { get; set; }
    public string LeaveType { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string ApplicantRole { get; set; } = "Employee";
    public Guid? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public sealed class ApplyLeaveFormModel
{
    [Required] public DateOnly FromDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Required] public DateOnly ToDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Required, MaxLength(32)] public string LeaveType { get; set; } = "Annual";
    [Required, MinLength(3), MaxLength(500)] public string Reason { get; set; } = string.Empty;
}

public sealed class LeaveBalanceDto
{
    public string LeaveType { get; set; } = string.Empty;
    public int Allocated { get; set; }
    public int Used { get; set; }
    public int Pending { get; set; }
    public int Remaining { get; set; }
}

public sealed class AnnouncementDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public bool IsPinned { get; set; }
    public bool IsActive { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime PublishedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}

public sealed class AnnouncementFormModel
{
    [Required, MinLength(3), MaxLength(160)] public string Title { get; set; } = string.Empty;
    [Required, MinLength(5), MaxLength(4000)] public string Body { get; set; } = string.Empty;
    [Required, MaxLength(32)] public string Priority { get; set; } = "Info";
    public bool IsPinned { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class HolidayDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public string Type { get; set; } = string.Empty;
}

public sealed class ApiErrorDto
{
    public int Status { get; set; }
    public string? Error { get; set; }
    public string? Title { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
}
