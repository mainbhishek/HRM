namespace HRM.Domain.Entities;

public class Announcement
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Priority { get; set; } = AnnouncementPriorities.Info;
    public bool IsPinned { get; set; }
    public bool IsActive { get; set; } = true;
    public Guid CreatedByUserId { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime PublishedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}

public static class AnnouncementPriorities
{
    public const string Info = "Info";
    public const string Important = "Important";
    public const string Urgent = "Urgent";
}
