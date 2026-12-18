namespace HRM.Domain.Entities;

public class Holiday
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public string Type { get; set; } = HolidayTypes.General;
}

public static class HolidayTypes
{
    public const string General = "General";
    public const string Restricted = "Restricted";
}
