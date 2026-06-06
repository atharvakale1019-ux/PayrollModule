using Microsoft.AspNetCore.Mvc;
using Payroll.API.Models.DTOs;
using Payroll.API.Services;

namespace Payroll.API.Controllers;

[ApiController]
[Route("api/payroll")]
public class PayrollController : ControllerBase
{
    private readonly IPayrollService _payrollService;
    private readonly ILogger<PayrollController> _logger;

    public PayrollController(IPayrollService payrollService, ILogger<PayrollController> logger)
    {
        _payrollService = payrollService;
        _logger = logger;
    }

    [HttpPost("run")]
    public async Task<ActionResult<ApiResponse<PayrollRunResponse>>> RunPayroll([FromBody] PayrollRunRequest request)
    {
        try
        {
            if (request.Month < 1 || request.Month > 12)
            {
                return BadRequest(new ApiResponse<PayrollRunResponse>
                {
                    Success = false,
                    Message = "Invalid month. Must be between 1 and 12."
                });
            }

            var result = await _payrollService.RunPayrollAsync(request.Month, request.Year);
            return StatusCode(201, new ApiResponse<PayrollRunResponse>
            {
                Success = true,
                Message = "Payroll run completed successfully.",
                Data = result
            });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already exists"))
        {
            _logger.LogWarning("Conflict: {Message}", ex.Message);
            return Conflict(new ApiResponse<PayrollRunResponse>
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error running payroll for {Month}/{Year}", request.Month, request.Year);
            return StatusCode(500, new ApiResponse<PayrollRunResponse>
            {
                Success = false,
                Message = "An error occurred while processing the payroll run."
            });
        }
    }

    [HttpGet("{month}/{year}")]
    public async Task<ActionResult<ApiResponse<PayrollRunResponse>>> GetPayrollRun(int month, int year)
    {
        var result = await _payrollService.GetPayrollRunAsync(month, year);
        if (result == null)
        {
            return NotFound(new ApiResponse<PayrollRunResponse>
            {
                Success = false,
                Message = $"No payroll run found for {month}/{year}."
            });
        }

        return Ok(new ApiResponse<PayrollRunResponse>
        {
            Success = true,
            Data = result
        });
    }

    [HttpGet("{runId}/slip/{employeeId}")]
    public async Task<ActionResult<ApiResponse<PayslipResponse>>> GetPayslip(int runId, int employeeId)
    {
        var result = await _payrollService.GetPayslipAsync(runId, employeeId);
        if (result == null)
        {
            return NotFound(new ApiResponse<PayslipResponse>
            {
                Success = false,
                Message = "Payslip not found."
            });
        }

        return Ok(new ApiResponse<PayslipResponse>
        {
            Success = true,
            Data = result
        });
    }
}
