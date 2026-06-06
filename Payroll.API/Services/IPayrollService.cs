using Payroll.API.Models.DTOs;

namespace Payroll.API.Services;

public interface IPayrollService
{
    Task<PayrollRunResponse> RunPayrollAsync(int month, int year);
    Task<PayrollRunResponse?> GetPayrollRunAsync(int month, int year);
    Task<PayslipResponse?> GetPayslipAsync(int runId, int employeeId);
}
