using Kerbagio.Core.Models;

namespace Kerbagio.App.Forms;

/// <summary>Sends a listing back to its owner with a note saying what to fix.</summary>
public partial class RequestChangesForm : DialogBase
{
    private readonly Property? _property;

    public RequestChangesForm()
        : this(null)
    {
    }

    public RequestChangesForm(Property? property)
    {
        _property = property;
        InitializeComponent();
        btnSave.Click += (_, _) => Save();
        if (property is null)
        {
            return;
        }

        lblSubtitle.Text = $"{property.Title}  ·  listed by {property.OwnerName}";
        fldNote.Text = property.ReviewNote; // asking again starts from the last request
    }

    private void Save()
    {
        var r = AppHost.Services.Listings.RequestChanges(_property!.Id, fldNote.Text);
        if (!r.Ok)
        {
            fldNote.Error = r.Error;
            fldNote.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
    }
}
