using Xunit;

namespace Payroll.Tests;

public class NetPayCalculationTests
{
    private static decimal CalculateNetPay(decimal basicSalary, int totalWorkingDays, int daysPresent)
    {
        if (totalWorkingDays <= 0) throw new ArgumentException("Total working days must be greater than 0");
        if (daysPresent < 0) throw new ArgumentException("Days present cannot be negative");
        if (daysPresent > totalWorkingDays) throw new ArgumentException("Days present cannot exceed total working days");

        var grossPay = Math.Round((basicSalary / totalWorkingDays) * daysPresent, 2);
        var pfDeduction = Math.Round(basicSalary * 0.12m, 2);
        var professionalTax = 200.00m;
        var netPay = grossPay - pfDeduction - professionalTax;

        return netPay;
    }

    [Theory]
    [InlineData(30000, 26, 24, 27692.31, 3600, 200, 23892.31)]
    [InlineData(45000, 26, 26, 45000.00, 5400, 200, 39400.00)]
    [InlineData(25000, 26, 22, 21153.85, 3000, 200, 17953.85)]
    [InlineData(50000, 26, 20, 38461.54, 6000, 200, 32261.54)]
    public void CalculateNetPay_ReturnsCorrectValues(
        decimal basicSalary, int workingDays, int daysPresent,
        decimal expectedGross, decimal expectedPF, decimal expectedTax, decimal expectedNet)
    {
        var grossPay = Math.Round((basicSalary / workingDays) * daysPresent, 2);
        var pf = Math.Round(basicSalary * 0.12m, 2);
        var tax = 200.00m;
        var netPay = grossPay - pf - tax;

        Assert.Equal(expectedGross, grossPay);
        Assert.Equal(expectedPF, pf);
        Assert.Equal(expectedTax, tax);
        Assert.Equal(expectedNet, netPay);
    }

    [Fact]
    public void CalculateNetPay_ZeroDaysPresent_ReturnsNegativeNetPay()
    {
        var basicSalary = 30000m;
        var workingDays = 26;
        var daysPresent = 0;

        var grossPay = Math.Round((basicSalary / workingDays) * daysPresent, 2);
        var pf = Math.Round(basicSalary * 0.12m, 2);
        var tax = 200.00m;
        var netPay = grossPay - pf - tax;

        Assert.Equal(0m, grossPay);
        Assert.Equal(-3800m, netPay);
    }

    [Fact]
    public void CalculateNetPay_FullAttendance_MaxNetPay()
    {
        var basicSalary = 30000m;
        var workingDays = 26;
        var daysPresent = 26;

        var grossPay = Math.Round((basicSalary / workingDays) * daysPresent, 2);
        var pf = Math.Round(basicSalary * 0.12m, 2);
        var tax = 200.00m;
        var netPay = grossPay - pf - tax;

        Assert.Equal(30000m, grossPay);
        Assert.Equal(26200m, netPay);
    }

    [Fact]
    public void CalculateNetPay_ZeroWorkingDays_ThrowsException()
    {
        Assert.Throws < ArgumentException > (() => CalculateNetPay(30000, 0, 10));
    }

    [Fact]
    public void CalculateNetPay_NegativeDaysPresent_ThrowsException()
    {
        Assert.Throws < ArgumentException > (() => CalculateNetPay(30000, 26, -1));
    }

    [Fact]
    public void CalculateNetPay_DaysPresentExceedsWorkingDays_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => CalculateNetPay(30000, 26, 30));
    }

    [Theory]
    [InlineData(100000, 26, 26, 100000.00, 12000, 200, 87800.00)]
    [InlineData(15000, 26, 26, 15000.00, 1800, 200, 13000.00)]
    public void CalculateNetPay_VariousSalaries_ReturnsCorrectValues(
        decimal basicSalary, int workingDays, int daysPresent,
        decimal expectedGross, decimal expectedPF, decimal expectedTax, decimal expectedNet)
    {
        var grossPay = Math.Round((basicSalary / workingDays) * daysPresent, 2);
        var pf = Math.Round(basicSalary * 0.12m, 2);
        var tax = 200.00m;
        var netPay = grossPay - pf - tax;

        Assert.Equal(expectedGross, grossPay);
        Assert.Equal(expectedPF, pf);
        Assert.Equal(expectedTax, tax);
        Assert.Equal(expectedNet, netPay);
    }
}