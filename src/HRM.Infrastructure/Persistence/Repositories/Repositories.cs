using HRM.Application.Common.Interfaces;
using HRM.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRM.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    public UserRepository(AppDbContext db) => _db = db;
    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => _db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Users.FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        => _db.Users.AnyAsync(x => x.Email == email, ct);
    public async Task AddAsync(User user, CancellationToken ct = default) => await _db.Users.AddAsync(user, ct);
    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}

public sealed class DepartmentRepository : IDepartmentRepository
{
    private readonly AppDbContext _db;
    public DepartmentRepository(AppDbContext db) => _db = db;
    public async Task<IReadOnlyList<Department>> ListAsync(CancellationToken ct = default)
        => await _db.Departments.OrderBy(x => x.Name).ToListAsync(ct);
    public Task<Department?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Departments.FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<bool> NameExistsAsync(string name, Guid? excludeId = null, CancellationToken ct = default)
        => _db.Departments.AnyAsync(x => x.Name == name && (!excludeId.HasValue || x.Id != excludeId), ct);
    public async Task AddAsync(Department department, CancellationToken ct = default) => await _db.Departments.AddAsync(department, ct);
    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
    public Task<int> CountAsync(CancellationToken ct = default) => _db.Departments.CountAsync(ct);
}

public sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _db;
    public EmployeeRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Employee>> SearchAsync(string? search, CancellationToken ct = default)
    {
        var q = _db.Employees.Include(x => x.Department).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLowerInvariant();
            q = q.Where(x =>
                x.FirstName.ToLower().Contains(s) ||
                x.LastName.ToLower().Contains(s) ||
                x.Email.ToLower().Contains(s) ||
                x.EmployeeCode.ToLower().Contains(s) ||
                x.JobTitle.ToLower().Contains(s));
        }
        return await q.OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ToListAsync(ct);
    }

    public Task<Employee?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Employees.Include(x => x.Department).FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<Employee?> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => _db.Employees.Include(x => x.Department).FirstOrDefaultAsync(x => x.UserId == userId, ct);
    public Task<Employee?> GetByEmailAsync(string email, CancellationToken ct = default)
        => _db.Employees.FirstOrDefaultAsync(x => x.Email == email, ct);
    public Task<bool> CodeExistsAsync(string code, Guid? excludeId = null, CancellationToken ct = default)
        => _db.Employees.AnyAsync(x => x.EmployeeCode == code && (!excludeId.HasValue || x.Id != excludeId), ct);
    public async Task AddAsync(Employee employee, CancellationToken ct = default) => await _db.Employees.AddAsync(employee, ct);
    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
    public Task<int> CountAsync(CancellationToken ct = default) => _db.Employees.CountAsync(ct);
}

public sealed class LeaveRequestRepository : ILeaveRequestRepository
{
    private readonly AppDbContext _db;
    public LeaveRequestRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<LeaveRequest>> GetPendingAsync(CancellationToken ct = default)
        => await _db.LeaveRequests.Include(x => x.Employee)
            .Where(x => x.Status == LeaveStatuses.Pending)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<LeaveRequest>> ListAllAsync(CancellationToken ct = default)
        => await _db.LeaveRequests.Include(x => x.Employee)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<LeaveRequest>> GetApprovedInRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
        => await _db.LeaveRequests.Include(x => x.Employee)
            .Where(x => x.Status == LeaveStatuses.Approved && x.FromDate <= to && x.ToDate >= from)
            .OrderBy(x => x.FromDate)
            .ThenBy(x => x.Employee!.FirstName)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<LeaveRequest>> GetByEmployeeAsync(Guid employeeId, CancellationToken ct = default)
        => await _db.LeaveRequests.Include(x => x.Employee)
            .Where(x => x.EmployeeId == employeeId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(ct);

    public Task<LeaveRequest?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.LeaveRequests.Include(x => x.Employee).FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(LeaveRequest request, CancellationToken ct = default) => await _db.LeaveRequests.AddAsync(request, ct);
    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
    public Task<int> CountPendingAsync(CancellationToken ct = default)
        => _db.LeaveRequests.CountAsync(x => x.Status == LeaveStatuses.Pending, ct);
}

public sealed class AnnouncementRepository : IAnnouncementRepository
{
    private readonly AppDbContext _db;
    public AnnouncementRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Announcement>> ListActiveAsync(CancellationToken ct = default)
        => await _db.Announcements.Where(x => x.IsActive)
            .OrderByDescending(x => x.IsPinned)
            .ThenByDescending(x => x.PublishedAtUtc)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Announcement>> ListAllAsync(CancellationToken ct = default)
        => await _db.Announcements
            .OrderByDescending(x => x.IsPinned)
            .ThenByDescending(x => x.PublishedAtUtc)
            .ToListAsync(ct);

    public Task<Announcement?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Announcements.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Announcement announcement, CancellationToken ct = default)
        => await _db.Announcements.AddAsync(announcement, ct);

    public void Remove(Announcement announcement) => _db.Announcements.Remove(announcement);
    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}

public sealed class HolidayRepository : IHolidayRepository
{
    private readonly AppDbContext _db;
    public HolidayRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Holiday>> ListUpcomingAsync(int take, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return await _db.Holidays.Where(x => x.Date >= today)
            .OrderBy(x => x.Date)
            .Take(take)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Holiday>> ListYearAsync(int year, CancellationToken ct = default)
        => await _db.Holidays.Where(x => x.Date.Year == year)
            .OrderBy(x => x.Date)
            .ToListAsync(ct);

    public async Task AddRangeAsync(IEnumerable<Holiday> holidays, CancellationToken ct = default)
        => await _db.Holidays.AddRangeAsync(holidays, ct);

    public Task<bool> AnyAsync(CancellationToken ct = default) => _db.Holidays.AnyAsync(ct);
    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
