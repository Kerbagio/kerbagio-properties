using Kerbagio.App.Controls;
using Kerbagio.App.Theme;
using Kerbagio.Core.Services;

namespace Kerbagio.App.Pages;

/// <summary>Mortgage estimate that updates as you type (v1 needed a button press and accepted any text).</summary>
public partial class MortgagePage : PageBase
{
    private static readonly int[] TermYears = [10, 15, 20, 25, 30];

    private bool _filling;

    public MortgagePage()
    {
        InitializeComponent();
        header.BackColor = AppTheme.Current.Background;
        lblMonthly.Font = new Font("Segoe UI Semibold", 34F);
        selYears.SetItems(TermYears.Select(y => (object)new Choice<int>($"{y} years", y)), 4);
        foreach (var f in new[] { fldPrice, fldDown, fldRate, fldRent })
        {
            f.TextChanged += (_, _) => Recalculate();
        }

        selYears.SelectedIndexChanged += (_, _) => Recalculate();
    }

    public override void RefreshData() => Recalculate();

    /// <summary>Starts from a listing's price with a 20 % down payment.</summary>
    public void Prefill(decimal price)
    {
        _filling = true;
        fldPrice.Text = price.ToString("#,0", Fmt.Us);
        fldDown.Text = Math.Round(price * 0.2m, 0).ToString("#,0", Fmt.Us);
        _filling = false;
        Recalculate();
    }

    private void Recalculate()
    {
        if (_filling)
        {
            return;
        }

        fldPrice.Error = null;
        fldDown.Error = null;
        fldRate.Error = null;
        fldRent.Error = null;
        if (!Fmt.TryMoney(fldPrice.Text, out var price))
        {
            lblDownShare.Text = "";
            ShowInvalid(fldPrice, "Enter the price as a number, e.g. 250,000");
            return;
        }

        if (!Fmt.TryMoney(fldDown.Text.Length == 0 ? "0" : fldDown.Text, out var down))
        {
            lblDownShare.Text = "";
            ShowInvalid(fldDown, "Enter a number (0 is fine)");
            return;
        }

        if (!double.TryParse(fldRate.Text.Replace("%", "", StringComparison.Ordinal).Trim(),
                System.Globalization.NumberStyles.Number, Fmt.Us, out var rate))
        {
            ShowInvalid(fldRate, "Enter a rate, e.g. 6.5");
            return;
        }

        var years = (selYears.SelectedItem as Choice<int>)?.Value ?? 30;
        lblDownShare.Text = price > 0 ? (down / price).ToString("P0", Fmt.Us) + " down" : "";
        lblDownShare.Left = fldDown.Right - lblDownShare.Width;
        lblDownShare.Top = fldDown.Top + Math.Max(0, (Fonts.BodyStrong.Height - lblDownShare.Height) / 2);
        lblDownShare.BringToFront(); // it sits on the field's label row, so it must be drawn over the field

        var result = MortgageCalculator.Calculate(new MortgageInput(price, down, rate, years));
        if (!result.Ok)
        {
            var field = result.Field switch
            {
                "DownPayment" => fldDown,
                "AnnualRatePercent" => fldRate,
                _ => fldPrice,
            };
            ShowInvalid(field, result.Error!);
            return;
        }

        var m = result.Value!;
        lblMonthly.Text = Fmt.MoneyCents(m.MonthlyPayment);
        lblMonthlyHint.Text = $"Principal and interest, for {m.Months} months";
        lblLoan.Text = Fmt.Money(m.LoanAmount);
        lblInterest.Text = Fmt.Money(m.TotalInterest);
        lblTotal.Text = Fmt.Money(m.TotalPaid);
        splitBar.SetParts("Principal ", m.LoanAmount, "Interest ", m.TotalInterest);

        if (fldRent.Text.Trim().Length == 0)
        {
            ResetRentVerdict();
        }
        else if (Fmt.TryMoney(fldRent.Text, out var rent) && rent >= 0)
        {
            var cmp = MortgageCalculator.CompareWithRent(m.MonthlyPayment, rent);
            lblRentVerdict.Text = cmp.Verdict switch
            {
                RentVerdict.BuyingCheaper => "Buying costs less each month",
                RentVerdict.RentingCheaper => "Renting costs less each month",
                _ => "They cost the same each month",
            };
            lblRentDetail.Text = cmp.Verdict == RentVerdict.Equal
                ? "The payment equals the rent."
                : $"The difference is {Fmt.MoneyCents(cmp.MonthlyDifference)} per month. " +
                  "Buying also builds equity, while renting keeps your down payment free.";
        }
        else
        {
            fldRent.Error = "Enter a number";
            ResetRentVerdict();
        }
    }

    private void ShowInvalid(KField field, string message)
    {
        field.Error = message;
        lblMonthly.Text = "—";
        lblLoan.Text = lblInterest.Text = lblTotal.Text = "—";
        splitBar.Clear();
        ResetRentVerdict(); // never leave a comparison from an earlier, valid calculation on screen
    }

    private void ResetRentVerdict()
    {
        lblRentVerdict.Text = "Buy or rent?";
        lblRentDetail.Text = "Enter the monthly rent of a similar place to compare it with this payment.";
    }
}
