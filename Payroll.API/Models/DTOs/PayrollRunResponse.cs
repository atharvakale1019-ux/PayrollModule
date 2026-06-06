namespace Payroll.API.Models.DTOs;

public class PayrollRunResponse
{
    public int RunId { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public DateTime RunDate { get; set; }
    public int TotalEmployees { get; set; }
    public decimal TotalGrossPay { get; set; }
    public decimal TotalNetPay { get; set; }
    public bool IsFinalized { get; set; }
    public List<PayslipSummaryDto> Payslips { get; set; } = new();
}

public class PayslipSummaryDto
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public decimal BasicSalary { get; set; }
    public int WorkingDays { get; set; }
    public int DaysPresent { get; set; }
    public decimal GrossPay { get; set; }
    public decimal PFDeduction { get; set; }
    public decimal ProfessionalTax { get; set; }
    public decimal NetPay { get; set; }
}
