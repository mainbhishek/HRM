using HRM.Application.Announcements;
using HRM.Application.Auth;
using HRM.Application.Dashboard;
using HRM.Application.Departments;
using HRM.Application.Employees;
using HRM.Application.Holidays;
using HRM.Application.Leaves;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<ILeaveService, LeaveService>();
        services.AddScoped<ILeaveBalanceService, LeaveBalanceService>();
        services.AddScoped<IAnnouncementService, AnnouncementService>();
        services.AddScoped<IHolidayService, HolidayService>();
        services.AddScoped<IDashboardService, DashboardService>();
        return services;
    }
}
