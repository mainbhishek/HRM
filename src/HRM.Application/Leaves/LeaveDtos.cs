using System.ComponentModel.DataAnnotations;

namespace HRM.Application.Leaves;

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

public sealed class ApplyLeaveRequest
{
    [Required] public DateOnly FromDate { get; set; }
    [Required] public DateOnly ToDate { get; set; }
    [Required, MaxLength(32)] public string LeaveType { get; set; } = "Annual";
    [Required, MinLength(3), MaxLength(500)] public string Reason { get; set; } = string.Empty;
}

public sealed class ReviewLeaveRequest
{
    [Required, MaxLength(32)] public string Status { get; set; } = string.Empty;
}
