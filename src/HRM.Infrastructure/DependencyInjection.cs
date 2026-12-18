using HRM.Application.Common.Interfaces;
using HRM.Domain.Entities;
using HRM.Infrastructure.Persistence;
using HRM.Infrastructure.Persistence.Repositories;
using HRM.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddDbContext<AppDbContext>(o =>
            o.UseSqlite(configuration.GetConnectionString("Default") ?? "Data Source=hrm.db"));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<ILeaveRequestRepository, LeaveRequestRepository>();
        services.AddScoped<IAnnouncementRepository, AnnouncementRepository>();
        services.AddScoped<IHolidayRepository, HolidayRepository>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        return services;
    }

    public static async Task SeedAsync(AppDbContext db, IPasswordHasher hasher)
    {
        if (!await db.Users.AnyAsync())
        {
            db.Users.AddRange(
                new User
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Email = "admin@hrm.local",
                    DisplayName = "System Admin",
                    Role = Roles.Admin,
                    PasswordHash = hasher.Hash("Admin123!"),
                    CreatedAtUtc = DateTime.UtcNow
                },
                new User
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Email = "hr@hrm.local",
                    DisplayName = "HR Manager",
                    Role = Roles.HR,
                    PasswordHash = hasher.Hash("Hr123456!"),
                    CreatedAtUtc = DateTime.UtcNow
                },
                new User
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Email = "jane.doe@hrm.local",
                    DisplayName = "Jane Doe",
                    Role = Roles.Employee,
                    PasswordHash = hasher.Hash("Employee1!"),
                    CreatedAtUtc = DateTime.UtcNow
                },
                new User
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    Email = "john.smith@hrm.local",
                    DisplayName = "John Smith",
                    Role = Roles.Employee,
                    PasswordHash = hasher.Hash("Employee1!"),
                    CreatedAtUtc = DateTime.UtcNow
                });
        }

        if (!await db.Departments.AnyAsync())
        {
            var engineering = new Department
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                Name = "Engineering",
                Description = "Product engineering and platform."
            };
            var people = new Department
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                Name = "People Operations",
                Description = "HR, recruiting, and employee experience."
            };
            var finance = new Department
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                Name = "Finance",
                Description = "Accounting, payroll, and planning."
            };
            db.Departments.AddRange(engineering, people, finance);

            db.Employees.AddRange(
                new Employee
                {
                    Id = Guid.Parse("d1111111-1111-1111-1111-111111111111"),
                    UserId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    EmployeeCode = "HR-001",
                    FirstName = "Priya",
                    LastName = "Nair",
                    Email = "hr@hrm.local",
                    Phone = "+91 98000 10001",
                    DepartmentId = people.Id,
                    JobTitle = "HR Manager",
                    HireDate = new DateOnly(2021, 3, 15),
                    Status = EmployeeStatuses.Active,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new Employee
                {
                    Id = Guid.Parse("d2222222-2222-2222-2222-222222222222"),
                    UserId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    EmployeeCode = "ENG-101",
                    FirstName = "Jane",
                    LastName = "Doe",
                    Email = "jane.doe@hrm.local",
                    Phone = "+91 98000 10002",
                    DepartmentId = engineering.Id,
                    JobTitle = "Software Engineer",
                    HireDate = new DateOnly(2022, 6, 1),
                    Status = EmployeeStatuses.Active,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new Employee
                {
                    Id = Guid.Parse("d3333333-3333-3333-3333-333333333333"),
                    UserId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    EmployeeCode = "ENG-102",
                    FirstName = "John",
                    LastName = "Smith",
                    Email = "john.smith@hrm.local",
                    Phone = "+91 98000 10003",
                    DepartmentId = engineering.Id,
                    JobTitle = "QA Engineer",
                    HireDate = new DateOnly(2023, 1, 10),
                    Status = EmployeeStatuses.Active,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new Employee
                {
                    Id = Guid.Parse("d4444444-4444-4444-4444-444444444444"),
                    UserId = null,
                    EmployeeCode = "FIN-201",
                    FirstName = "Asha",
                    LastName = "Patel",
                    Email = "asha.patel@hrm.local",
                    Phone = "+91 98000 10004",
                    DepartmentId = finance.Id,
                    JobTitle = "Accountant",
                    HireDate = new DateOnly(2020, 9, 20),
                    Status = EmployeeStatuses.Active,
                    CreatedAtUtc = DateTime.UtcNow
                });

            db.LeaveRequests.AddRange(
                new LeaveRequest
                {
                    Id = Guid.Parse("e1111111-1111-1111-1111-111111111111"),
                    EmployeeId = Guid.Parse("d2222222-2222-2222-2222-222222222222"),
                    FromDate = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(5)),
                    ToDate = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(6)),
                    LeaveType = LeaveTypes.Annual,
                    Reason = "Family function",
                    Status = LeaveStatuses.Pending,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
                },
                new LeaveRequest
                {
                    Id = Guid.Parse("e2222222-2222-2222-2222-222222222222"),
                    EmployeeId = Guid.Parse("d3333333-3333-3333-3333-333333333333"),
                    FromDate = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(2)),
                    ToDate = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(2)),
                    LeaveType = LeaveTypes.Wfh,
                    Reason = "Home broadband installation",
                    Status = LeaveStatuses.Pending,
                    CreatedAtUtc = DateTime.UtcNow.AddHours(-6)
                });
        }

        if (!await db.Announcements.AnyAsync())
        {
            db.Announcements.AddRange(
                new Announcement
                {
                    Id = Guid.Parse("f1111111-1111-1111-1111-111111111111"),
                    Title = "Welcome to PeopleHub",
                    Body = "Use the ESS dashboard for leave, WFH requests, holiday calendar, and company announcements. HR posts updates here.",
                    Priority = AnnouncementPriorities.Important,
                    IsPinned = true,
                    IsActive = true,
                    CreatedByUserId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    CreatedByName = "HR Manager",
                    PublishedAtUtc = DateTime.UtcNow.AddDays(-2)
                },
                new Announcement
                {
                    Id = Guid.Parse("f2222222-2222-2222-2222-222222222222"),
                    Title = "WFH policy reminder",
                    Body = "Work-from-home days must be applied in Leaves with type WFH. Managers and HR review pending requests within one business day.",
                    Priority = AnnouncementPriorities.Info,
                    IsPinned = false,
                    IsActive = true,
                    CreatedByUserId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    CreatedByName = "HR Manager",
                    PublishedAtUtc = DateTime.UtcNow.AddDays(-1)
                },
                new Announcement
                {
                    Id = Guid.Parse("f3333333-3333-3333-3333-333333333333"),
                    Title = "Office closed — year-end inventory",
                    Body = "Facilities will run inventory on 31 Dec. Please finish critical leave approvals before that date.",
                    Priority = AnnouncementPriorities.Urgent,
                    IsPinned = false,
                    IsActive = true,
                    CreatedByUserId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    CreatedByName = "System Admin",
                    PublishedAtUtc = DateTime.UtcNow.AddHours(-10)
                });
        }

        if (!await db.Holidays.AnyAsync())
        {
            var y = DateTime.UtcNow.Year;
            db.Holidays.AddRange(
                new Holiday { Id = Guid.NewGuid(), Name = "Republic Day", Date = new DateOnly(y, 1, 26), Type = HolidayTypes.General },
                new Holiday { Id = Guid.NewGuid(), Name = "Holi", Date = new DateOnly(y, 3, 14), Type = HolidayTypes.General },
                new Holiday { Id = Guid.NewGuid(), Name = "Independence Day", Date = new DateOnly(y, 8, 15), Type = HolidayTypes.General },
                new Holiday { Id = Guid.NewGuid(), Name = "Gandhi Jayanti", Date = new DateOnly(y, 10, 2), Type = HolidayTypes.General },
                new Holiday { Id = Guid.NewGuid(), Name = "Diwali", Date = new DateOnly(y, 11, 8), Type = HolidayTypes.General },
                new Holiday { Id = Guid.NewGuid(), Name = "Christmas", Date = new DateOnly(y, 12, 25), Type = HolidayTypes.General },
                new Holiday { Id = Guid.NewGuid(), Name = "Optional — regional festival", Date = new DateOnly(y, 9, 5), Type = HolidayTypes.Restricted });
        }

        await db.SaveChangesAsync();
    }
}
