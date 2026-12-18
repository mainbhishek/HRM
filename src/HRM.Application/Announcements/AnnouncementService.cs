using System.ComponentModel.DataAnnotations;
using HRM.Application.Common.Exceptions;
using HRM.Application.Common.Interfaces;
using HRM.Domain.Entities;

namespace HRM.Application.Announcements;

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

public sealed class AnnouncementRequest
{
    [Required, MinLength(3), MaxLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required, MinLength(5), MaxLength(4000)]
    public string Body { get; set; } = string.Empty;

    [Required, MaxLength(32)]
    public string Priority { get; set; } = AnnouncementPriorities.Info;

    public bool IsPinned { get; set; }
    public bool IsActive { get; set; } = true;
}

public interface IAnnouncementService
{
    Task<IReadOnlyList<AnnouncementDto>> GetFeedAsync(CancellationToken ct = default);
    Task<IReadOnlyList<AnnouncementDto>> GetAllAsync(CancellationToken ct = default);
    Task<AnnouncementDto> CreateAsync(Guid userId, string displayName, AnnouncementRequest request, CancellationToken ct = default);
    Task<AnnouncementDto> UpdateAsync(Guid id, AnnouncementRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public sealed class AnnouncementService : IAnnouncementService
{
    private readonly IAnnouncementRepository _announcements;

    public AnnouncementService(IAnnouncementRepository announcements) => _announcements = announcements;

    public async Task<IReadOnlyList<AnnouncementDto>> GetFeedAsync(CancellationToken ct = default)
        => (await _announcements.ListActiveAsync(ct)).Select(Map).ToList();

    public async Task<IReadOnlyList<AnnouncementDto>> GetAllAsync(CancellationToken ct = default)
        => (await _announcements.ListAllAsync(ct)).Select(Map).ToList();

    public async Task<AnnouncementDto> CreateAsync(Guid userId, string displayName, AnnouncementRequest request, CancellationToken ct = default)
    {
        Validate(request);
        var item = new Announcement
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Body = request.Body.Trim(),
            Priority = request.Priority.Trim(),
            IsPinned = request.IsPinned,
            IsActive = request.IsActive,
            CreatedByUserId = userId,
            CreatedByName = displayName,
            PublishedAtUtc = DateTime.UtcNow
        };
        await _announcements.AddAsync(item, ct);
        await _announcements.SaveChangesAsync(ct);
        return Map(item);
    }

    public async Task<AnnouncementDto> UpdateAsync(Guid id, AnnouncementRequest request, CancellationToken ct = default)
    {
        Validate(request);
        var item = await _announcements.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Announcement not found.");
        item.Title = request.Title.Trim();
        item.Body = request.Body.Trim();
        item.Priority = request.Priority.Trim();
        item.IsPinned = request.IsPinned;
        item.IsActive = request.IsActive;
        item.UpdatedAtUtc = DateTime.UtcNow;
        await _announcements.SaveChangesAsync(ct);
        return Map(item);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var item = await _announcements.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Announcement not found.");
        _announcements.Remove(item);
        await _announcements.SaveChangesAsync(ct);
    }

    private static void Validate(AnnouncementRequest request)
    {
        if (request.Priority is not (AnnouncementPriorities.Info or AnnouncementPriorities.Important or AnnouncementPriorities.Urgent))
            throw new ValidationAppException("Priority must be Info, Important, or Urgent.");
    }

    private static AnnouncementDto Map(Announcement a) => new()
    {
        Id = a.Id,
        Title = a.Title,
        Body = a.Body,
        Priority = a.Priority,
        IsPinned = a.IsPinned,
        IsActive = a.IsActive,
        CreatedByUserId = a.CreatedByUserId,
        CreatedByName = a.CreatedByName,
        PublishedAtUtc = a.PublishedAtUtc,
        UpdatedAtUtc = a.UpdatedAtUtc
    };
}
