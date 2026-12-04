namespace Kerbagio.Core.Services;

public sealed record MortgageInput(decimal Price, decimal DownPayment, double AnnualRatePercent, int Years);

public sealed record MortgageResult(
    decimal LoanAmount,
    decimal MonthlyPayment,
    decimal TotalPaid,
    decimal TotalInterest,
    int Months);

public enum RentVerdict
{
    BuyingCheaper,
    RentingCheaper,
    Equal,
}

public sealed record RentComparison(RentVerdict Verdict, decimal MonthlyDifference);

/// <summary>Standard fixed-rate amortization (same formula as v1, plus down payment and totals).</summary>
public static class MortgageCalculator
{
    public static Result<MortgageResult> Calculate(MortgageInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (input.Price <= 0)
        {
            return Result<MortgageResult>.Fail("Enter a property price greater than 0.", nameof(input.Price));
        }

        if (input.DownPayment < 0 || input.DownPayment >= input.Price)
        {
            return Result<MortgageResult>.Fail("The down payment must be at least 0 and less than the price.", nameof(input.DownPayment));
        }

        if (input.AnnualRatePercent is < 0 or > 50 || double.IsNaN(input.AnnualRatePercent))
        {
            return Result<MortgageResult>.Fail("Enter an interest rate between 0 and 50 %.", nameof(input.AnnualRatePercent));
        }

        if (input.Years is < 1 or > 50)
        {
            return Result<MortgageResult>.Fail("Enter a loan term between 1 and 50 years.", nameof(input.Years));
        }

        var loan = input.Price - input.DownPayment;
        var months = input.Years * 12;
        var r = input.AnnualRatePercent / 100.0 / 12.0;

        double payment;
        if (r == 0)
        {
            payment = (double)loan / months;
        }
        else
        {
            var factor = Math.Pow(1 + r, months);
            payment = (double)loan * r * factor / (factor - 1);
        }

        var monthly = Math.Round((decimal)payment, 2, MidpointRounding.AwayFromZero);
        var total = Math.Round((decimal)payment * months, 2, MidpointRounding.AwayFromZero);
        return Result<MortgageResult>.Success(new MortgageResult(loan, monthly, total, total - loan, months));
    }

    public static RentComparison CompareWithRent(decimal monthlyPayment, decimal monthlyRent)
    {
        var diff = monthlyPayment - monthlyRent;
        var verdict = diff switch
        {
            > 0 => RentVerdict.RentingCheaper,
            < 0 => RentVerdict.BuyingCheaper,
            _ => RentVerdict.Equal,
        };
        return new RentComparison(verdict, Math.Abs(diff));
    }
}
