using Payroll.API.Models;
using Payroll.API.Models.DTOs;

namespace Payroll.API.Repositories;

public interface IPayrollRepository
{
    Task<bool> PayrollRunExistsAsync(int month, int year);
    Task<PayrollRun?> GetPayrollRunAsync(int month, int year);
    Task<PayrollRun?> GetPayrollRunByIdAsync(int runId);
    Task<IEnumerable<Payslip>> GetPayslipsByRunIdAsync(int runId);
    Task<Payslip?> GetPayslipAsync(int runId, int employeeId);
    Task<PayrollRunResponse> RunPayrollAsync(int month, int year);
}
