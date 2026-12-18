using HRM.Api.Extensions;
using HRM.Application.Employees;
using HRM.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Api.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public sealed class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employees;
    public EmployeesController(IEmployeeService employees) => _employees = employees;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EmployeeDto>>> Search([FromQuery] string? search, CancellationToken ct)
        => Ok(await _employees.SearchAsync(search, ct));

    [HttpGet("me")]
    public async Task<ActionResult<EmployeeDto>> Me(CancellationToken ct)
        => Ok(await _employees.GetMyProfileAsync(User.GetUserId(), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EmployeeDto>> Get(Guid id, CancellationToken ct)
        => Ok(await _employees.GetAsync(id, ct));

    [HttpPost, Authorize(Roles = $"{Roles.Admin},{Roles.HR}")]
    public async Task<ActionResult<EmployeeDto>> Create([FromBody] UpsertEmployeeRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var emp = await _employees.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = emp.Id }, emp);
    }

    [HttpPut("{id:guid}"), Authorize(Roles = $"{Roles.Admin},{Roles.HR}")]
    public async Task<ActionResult<EmployeeDto>> Update(Guid id, [FromBody] UpsertEmployeeRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        return Ok(await _employees.UpdateAsync(id, request, ct));
    }
}
