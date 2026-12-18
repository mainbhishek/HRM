using HRM.Application.Departments;
using HRM.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Api.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public sealed class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _departments;
    public DepartmentsController(IDepartmentService departments) => _departments = departments;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DepartmentDto>>> List(CancellationToken ct)
        => Ok(await _departments.ListAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DepartmentDto>> Get(Guid id, CancellationToken ct)
        => Ok(await _departments.GetAsync(id, ct));

    [HttpPost, Authorize(Roles = $"{Roles.Admin},{Roles.HR}")]
    public async Task<ActionResult<DepartmentDto>> Create([FromBody] UpsertDepartmentRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var dept = await _departments.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = dept.Id }, dept);
    }

    [HttpPut("{id:guid}"), Authorize(Roles = $"{Roles.Admin},{Roles.HR}")]
    public async Task<ActionResult<DepartmentDto>> Update(Guid id, [FromBody] UpsertDepartmentRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        return Ok(await _departments.UpdateAsync(id, request, ct));
    }
}
