namespace Payroll.API.Models;

public class PayrollRun
{
    public int RunId { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public DateTime RunDate { get; set; }
    public int TotalEmployees { get; set; }
    public decimal TotalGrossPay { get; set; }
    public decimal TotalNetPay { get; set; }
    public bool IsFinalized { get; set; }
}
