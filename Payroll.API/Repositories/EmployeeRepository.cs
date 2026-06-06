using Dapper;
using Payroll.API.Data;
using Payroll.API.Models;

namespace Payroll.API.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public EmployeeRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            SELECT e.EmployeeId, e.FullName, e.Email, e.DepartmentId, 
                   d.DepartmentName, e.BasicSalary, e.IsActive, e.CreatedAt
            FROM Employees e
            INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
            WHERE e.IsActive = 1
            ORDER BY e.FullName";
        return await connection.QueryAsync<Employee>(sql);
    }

    public async Task<Employee?> GetByIdAsync(int employeeId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            SELECT e.EmployeeId, e.FullName, e.Email, e.DepartmentId, 
                   d.DepartmentName, e.BasicSalary, e.IsActive, e.CreatedAt
            FROM Employees e
            INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
            WHERE e.EmployeeId = @EmployeeId AND e.IsActive = 1";
        return await connection.QueryFirstOrDefaultAsync<Employee>(sql, new { EmployeeId = employeeId });
    }
}
