namespace HRM.Domain.Entities;

public class Employee
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }
    public Department? Department { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public DateOnly HireDate { get; set; }
    public string Status { get; set; } = EmployeeStatuses.Active;
    public DateTime CreatedAtUtc { get; set; }
}

public static class EmployeeStatuses
{
    public const string Active = "Active";
    public const string Inactive = "Inactive";
}
