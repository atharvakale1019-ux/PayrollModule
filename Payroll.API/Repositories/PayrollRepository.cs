using Dapper;
using Payroll.API.Data;
using Payroll.API.Models;
using Payroll.API.Models.DTOs;
using Microsoft.Data.SqlClient;

namespace Payroll.API.Repositories;

public class PayrollRepository : IPayrollRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public PayrollRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<bool> PayrollRunExistsAsync(int month, int year)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT COUNT(1) FROM PayrollRuns WHERE [Year] = @Year AND [Month] = @Month";
        var count = await connection.ExecuteScalarAsync<int>(sql, new { Year = year, Month = month });
        return count > 0;
    }

    public async Task<PayrollRun?> GetPayrollRunAsync(int month, int year)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM PayrollRuns WHERE [Year] = @Year AND [Month] = @Month";
        return await connection.QueryFirstOrDefaultAsync<PayrollRun>(sql, new { Year = year, Month = month });
    }

    public async Task<PayrollRun?> GetPayrollRunByIdAsync(int runId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM PayrollRuns WHERE RunId = @RunId";
        return await connection.QueryFirstOrDefaultAsync<PayrollRun>(sql, new { RunId = runId });
    }

    public async Task<IEnumerable<Payslip>> GetPayslipsByRunIdAsync(int runId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            SELECT p.*, e.FullName AS EmployeeName
            FROM PayslipDetails p
            INNER JOIN Employees e ON p.EmployeeId = e.EmployeeId
            WHERE p.RunId = @RunId
            ORDER BY e.FullName";
        return await connection.QueryAsync<Payslip>(sql, new { RunId = runId });
    }

    public async Task<Payslip?> GetPayslipAsync(int runId, int employeeId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            SELECT p.*, e.FullName AS EmployeeName, d.DepartmentName
            FROM PayslipDetails p
            INNER JOIN Employees e ON p.EmployeeId = e.EmployeeId
            INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
            WHERE p.RunId = @RunId AND p.EmployeeId = @EmployeeId";
        return await connection.QueryFirstOrDefaultAsync<Payslip>(sql, new { RunId = runId, EmployeeId = employeeId });
    }

    public async Task<PayrollRunResponse> RunPayrollAsync(int month, int year)
    {
        using var connection = _connectionFactory.CreateConnection();

       
        var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
            "usp_RunPayroll",
            new { Month = month, Year = year },
            commandType: System.Data.CommandType.StoredProcedure);

        if (result == null)
            throw new InvalidOperationException("Payroll run failed.");

        
        var runId = (int)result.RunId;
        var payrollRun = await GetPayrollRunByIdAsync(runId);
        var payslips = await GetPayslipsByRunIdAsync(runId);

        return new PayrollRunResponse
        {
            RunId = runId,
            Year = year,
            Month = month,
            RunDate = payrollRun?.RunDate ?? DateTime.Now,
            TotalEmployees = payrollRun?.TotalEmployees ?? 0,
            TotalGrossPay = payrollRun?.TotalGrossPay ?? 0,
            TotalNetPay = payrollRun?.TotalNetPay ?? 0,
            IsFinalized = true,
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
}
