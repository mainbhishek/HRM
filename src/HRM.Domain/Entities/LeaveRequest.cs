namespace HRM.Domain.Entities;

public class LeaveRequest
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public string LeaveType { get; set; } = LeaveTypes.Annual;
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = LeaveStatuses.Pending;
    public Guid? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public static class LeaveTypes
{
    public const string Annual = "Annual";
    public const string Sick = "Sick";
    public const string Personal = "Personal";
    public const string Wfh = "WFH";

    public static readonly string[] All = [Annual, Sick, Personal, Wfh];
}

public static class LeaveStatuses
{
    public const string Pending = "Pending";
    public const string Approved = "Approved";
    public const string Rejected = "Rejected";
    public const string Cancelled = "Cancelled";
}
