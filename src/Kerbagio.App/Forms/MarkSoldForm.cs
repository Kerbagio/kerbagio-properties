using Kerbagio.App.Controls;
using Kerbagio.Core.Models;

namespace Kerbagio.App.Forms;

/// <summary>Records who bought the listing, for how much and when.</summary>
public partial class MarkSoldForm : DialogBase
{
    private readonly Property? _property;

    public MarkSoldForm()
        : this(null)
    {
    }

    public MarkSoldForm(Property? property)
    {
        _property = property;
        InitializeComponent();
        btnSave.Click += (_, _) => Save();
        if (property is null)
        {
            return;
        }

        lblSubtitle.Text = $"{property.Title}  Â·  asking {Fmt.Money(property.Price)}";
        fldAmount.Text = property.Price.ToString("#,0", Fmt.Us);
        fldDate.Value = DateTime.Today;
    }

    private void Save()
    {
        // Check everything first so every problem shows at once, not one per click.
        var amountOk = Fmt.TryMoney(fldAmount.Text, out var amount);
        var soldOn = fldDate.Value;
        var listings = AppHost.Services.Listings;
        var failed = new List<KField>();
        foreach (var e in listings.ValidateSale(fldBuyer.Text, amountOk ? amount : null, soldOn))
        {
            var f = FieldFor(e.Field);
            f.Error = e.Error;
            failed.Add(f);
        }

        if (!amountOk)
        {
            fldAmount.Error = "Enter the amount as a number";
            failed.Add(fldAmount);
        }

        if (soldOn is null)
        {
            fldDate.Error = "Enter a date like " + DateTime.Today.ToString("MMM d, yyyy", Fmt.Us);
            failed.Add(fldDate);
        }

        if (failed.Count > 0)
        {
            new KField[] { fldBuyer, fldAmount, fldDate }.First(failed.Contains).Focus();
            return;
        }

        var r = listings.MarkSold(_property!.Id, fldBuyer.Text, amount, soldOn!.Value);
        if (!r.Ok)
        {
            var field = FieldFor(r.Field);
            field.Error = r.Error;
            field.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
    }

    private KTextField FieldFor(string? name) => name switch
    {
        "amount" => fldAmount,
        "soldOn" => fldDate,
        _ => fldBuyer,
    };
}
