using Microsoft.AspNetCore.Mvc;
using Payroll.API.Models.DTOs;
using Payroll.API.Services;

namespace Payroll.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<EmployeeDto>>>> GetAll()
    {
        var employees = await _employeeService.GetAllEmployeesAsync();
        var dto = employees.Select(e => new EmployeeDto
        {
            EmployeeId = e.EmployeeId,
            FullName = e.FullName,
            Email = e.Email,
            DepartmentName = e.DepartmentName,
            BasicSalary = e.BasicSalary,
            IsActive = e.IsActive
        });

        return Ok(new ApiResponse<IEnumerable<EmployeeDto>>
        {
            Success = true,
            Data = dto
        });
    }
}

public class EmployeeDto
{
    public int EmployeeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public decimal BasicSalary { get; set; }
    public bool IsActive { get; set; }
}
