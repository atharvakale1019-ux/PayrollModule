using Payroll.API.Models.DTOs;
using Payroll.API.Repositories;

namespace Payroll.API.Services;

public class PayrollService : IPayrollService
{
    private readonly IPayrollRepository _payrollRepository;

    public PayrollService(IPayrollRepository payrollRepository)
    {
        _payrollRepository = payrollRepository;
    }

    public async Task<PayrollRunResponse> RunPayrollAsync(int month, int year)
    {
       
        if (await _payrollRepository.PayrollRunExistsAsync(month, year))
        {
            throw new InvalidOperationException($"Payroll run already exists for {month}/{year}.");
        }

        return await _payrollRepository.RunPayrollAsync(month, year);
    }

    public async Task<PayrollRunResponse?> GetPayrollRunAsync(int month, int year)
    {
        var run = await _payrollRepository.GetPayrollRunAsync(month, year);
        if (run == null) return null;

        var payslips = await _payrollRepository.GetPayslipsByRunIdAsync(run.RunId);

        return new PayrollRunResponse
        {
            RunId = run.RunId,
            Year = run.Year,
            Month = run.Month,
            RunDate = run.RunDate,
            TotalEmployees = run.TotalEmployees,
            TotalGrossPay = run.TotalGrossPay,
            TotalNetPay = run.TotalNetPay,
            IsFinalized = run.IsFinalized,
            Payslips = payslips.Select(p => new PayslipSummaryDto
            {
                EmployeeId = p.EmployeeId,
                EmployeeName = p.EmployeeName,
                BasicSalary = p.BasicSalary,
                WorkingDays = p.WorkingDays,
                DaysPresent = p.DaysPresent,
                GrossPay = p.GrossPay,
                PFDeduction = p.PFDeduction,
                ProfessionalTax = p.ProfessionalTax,
                NetPay = p.NetPay
            }).ToList()
        };
    }

    public async Task<PayslipResponse?> GetPayslipAsync(int runId, int employeeId)
    {
        var payslip = await _payrollRepository.GetPayslipAsync(runId, employeeId);
        if (payslip == null) return null;

        var run = await _payrollRepository.GetPayrollRunByIdAsync(runId);

        return new PayslipResponse
        {
            PayslipId = payslip.PayslipId,
            RunId = payslip.RunId,
            EmployeeId = payslip.EmployeeId,
            EmployeeName = payslip.EmployeeName,
            DepartmentName = payslip.DepartmentName,
            Year = run?.Year ?? 0,
            Month = run?.Month ?? 0,
            BasicSalary = payslip.BasicSalary,
            WorkingDays = payslip.WorkingDays,
            DaysPresent = payslip.DaysPresent,
            GrossPay = payslip.GrossPay,
            PFDeduction = payslip.PFDeduction,
            ProfessionalTax = payslip.ProfessionalTax,
            NetPay = payslip.NetPay,
            RunDate = run?.RunDate ?? DateTime.Now
        };
    }
}
