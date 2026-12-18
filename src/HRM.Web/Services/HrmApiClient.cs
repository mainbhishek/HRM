using System.Net.Http.Json;
using System.Text.Json;
using HRM.Web.Models;

namespace HRM.Web.Services;

public sealed class HrmApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly HttpClient _http;
    public HrmApiClient(HttpClient http) => _http = http;

    public Task<AuthResponseDto> RegisterAsync(RegisterFormModel m) =>
        SendAsync<AuthResponseDto>(() => _http.PostAsJsonAsync("api/auth/register", new { m.Email, m.Password, m.DisplayName }));

    public Task<AuthResponseDto> LoginAsync(LoginFormModel m) =>
        SendAsync<AuthResponseDto>(() => _http.PostAsJsonAsync("api/auth/login", new { m.Email, m.Password }));

    public Task<DashboardDto> GetDashboardAsync() =>
        SendAsync<DashboardDto>(() => _http.GetAsync("api/dashboard"));

    public async Task<IReadOnlyList<DepartmentDto>> GetDepartmentsAsync() =>
        await SendAsync<List<DepartmentDto>>(() => _http.GetAsync("api/departments"));

    public Task<DepartmentDto> CreateDepartmentAsync(DepartmentFormModel m) =>
        SendAsync<DepartmentDto>(() => _http.PostAsJsonAsync("api/departments", m));

    public Task<DepartmentDto> UpdateDepartmentAsync(Guid id, DepartmentFormModel m) =>
        SendAsync<DepartmentDto>(() => _http.PutAsJsonAsync($"api/departments/{id}", m));

    public async Task<IReadOnlyList<EmployeeDto>> GetEmployeesAsync(string? search = null)
    {
        var url = string.IsNullOrWhiteSpace(search) ? "api/employees" : $"api/employees?search={Uri.EscapeDataString(search)}";
        return await SendAsync<List<EmployeeDto>>(() => _http.GetAsync(url));
    }

    public Task<EmployeeDto> GetMyProfileAsync() =>
        SendAsync<EmployeeDto>(() => _http.GetAsync("api/employees/me"));

    public Task<EmployeeDto> GetEmployeeAsync(Guid id) =>
        SendAsync<EmployeeDto>(() => _http.GetAsync($"api/employees/{id}"));

    public Task<EmployeeDto> CreateEmployeeAsync(EmployeeFormModel m) =>
        SendAsync<EmployeeDto>(() => _http.PostAsJsonAsync("api/employees", m));

    public Task<EmployeeDto> UpdateEmployeeAsync(Guid id, EmployeeFormModel m) =>
        SendAsync<EmployeeDto>(() => _http.PutAsJsonAsync($"api/employees/{id}", m));

    public Task<LeaveRequestDto> ApplyLeaveAsync(ApplyLeaveFormModel m) =>
        SendAsync<LeaveRequestDto>(() => _http.PostAsJsonAsync("api/leaves", m));

    public async Task<IReadOnlyList<LeaveRequestDto>> GetMyLeavesAsync() =>
        await SendAsync<List<LeaveRequestDto>>(() => _http.GetAsync("api/leaves/mine"));

    public async Task<IReadOnlyList<LeaveRequestDto>> GetPendingLeavesAsync() =>
        await SendAsync<List<LeaveRequestDto>>(() => _http.GetAsync("api/leaves/pending"));

    public Task<LeaveRequestDto> ReviewLeaveAsync(Guid id, string status) =>
        SendAsync<LeaveRequestDto>(() => _http.PostAsJsonAsync($"api/leaves/{id}/review", new { Status = status }));

    private async Task<T> SendAsync<T>(Func<Task<HttpResponseMessage>> send)
    {
        var response = await send();
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<T>(JsonOptions))
            ?? throw new InvalidOperationException("Empty API response.");
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var body = await response.Content.ReadAsStringAsync();
        var message = TryExtractError(body);
        if (string.IsNullOrWhiteSpace(message))
            message = (int)response.StatusCode == 401
                ? "Unauthorized. Please sign in again."
                : $"Request failed ({(int)response.StatusCode}).";
        throw new ApiClientException(message, (int)response.StatusCode);
    }

    private static string? TryExtractError(string body)
    {
        try
        {
            var error = JsonSerializer.Deserialize<ApiErrorDto>(body, JsonOptions);
            if (!string.IsNullOrWhiteSpace(error?.Error)) return error.Error;
            if (error?.Errors is { Count: > 0 }) return string.Join(" ", error.Errors.SelectMany(x => x.Value));
            return error?.Title;
        }
        catch { return null; }
    }
}

public sealed class ApiClientException : Exception
{
    public ApiClientException(string message, int statusCode) : base(message) => StatusCode = statusCode;
    public int StatusCode { get; }
}
