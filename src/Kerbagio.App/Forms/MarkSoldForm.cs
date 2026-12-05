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

        lblSubtitle.Text = $"{property.Title}  ·  asking {Fmt.Money(property.Price)}";
        fldAmount.Text = property.Price.ToString("#,0", Fmt.Us);
        fldDate.Value = DateTime.Today;
    }

    private void Save()
    {
        if (!Fmt.TryMoney(fldAmount.Text, out var amount))
        {
            fldAmount.Error = "Enter the amount as a number";
            fldAmount.Focus();
            return;
        }

        if (fldDate.Value is not { } soldOn)
        {
            fldDate.Error = "Enter a date like " + DateTime.Today.ToString("MMM d, yyyy", Fmt.Us);
            fldDate.Focus();
            return;
        }

        var r = AppHost.Services.Listings.MarkSold(_property!.Id, fldBuyer.Text, amount, soldOn);
        if (!r.Ok)
        {
            KField field = r.Field switch
            {
                "amount" => fldAmount,
                "soldOn" => fldDate,
                _ => fldBuyer,
            };
            field.Error = r.Error;
            field.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
    }
}
