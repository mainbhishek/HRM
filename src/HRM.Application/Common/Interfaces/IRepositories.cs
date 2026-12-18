using HRM.Domain.Entities;

namespace HRM.Application.Common.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public interface IDepartmentRepository
{
    Task<IReadOnlyList<Department>> ListAsync(CancellationToken ct = default);
    Task<Department?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> NameExistsAsync(string name, Guid? excludeId = null, CancellationToken ct = default);
    Task AddAsync(Department department, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
}

public interface IEmployeeRepository
{
    Task<IReadOnlyList<Employee>> SearchAsync(string? search, CancellationToken ct = default);
    Task<Employee?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Employee?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<Employee?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null, CancellationToken ct = default);
    Task AddAsync(Employee employee, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
}

public interface ILeaveRequestRepository
{
    Task<IReadOnlyList<LeaveRequest>> GetPendingAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LeaveRequest>> ListAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LeaveRequest>> GetApprovedInRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
    Task<IReadOnlyList<LeaveRequest>> GetByEmployeeAsync(Guid employeeId, CancellationToken ct = default);
    Task<LeaveRequest?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(LeaveRequest request, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
    Task<int> CountPendingAsync(CancellationToken ct = default);
}

public interface IAnnouncementRepository
{
    Task<IReadOnlyList<Announcement>> ListActiveAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Announcement>> ListAllAsync(CancellationToken ct = default);
    Task<Announcement?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Announcement announcement, CancellationToken ct = default);
    void Remove(Announcement announcement);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public interface IHolidayRepository
{
    Task<IReadOnlyList<Holiday>> ListUpcomingAsync(int take, CancellationToken ct = default);
    Task<IReadOnlyList<Holiday>> ListYearAsync(int year, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<Holiday> holidays, CancellationToken ct = default);
    Task<bool> AnyAsync(CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

public interface IJwtTokenService
{
    string CreateToken(User user);
}
