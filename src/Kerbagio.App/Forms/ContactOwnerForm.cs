using Kerbagio.App.Controls;
using Kerbagio.Core.Models;

namespace Kerbagio.App.Forms;

/// <summary>"Contact owner": the message goes to the owner's inbox (v1 wrote it to a CSV nobody read).</summary>
public partial class ContactOwnerForm : DialogBase
{
    private readonly Property? _property;

    public ContactOwnerForm()
        : this(null)
    {
    }

    public ContactOwnerForm(Property? property)
    {
        _property = property;
        InitializeComponent();
        fldMessage.TextBox.AcceptsReturn = true;
        btnSend.Click += (_, _) => Send();
        if (property is null || !AppHost.IsRunning)
        {
            return;
        }

        var user = AppHost.Services.Session.RequireUser();
        lblSubtitle.Text = $"About \"{property.Title}\", listed by {property.OwnerName}";
        fldName.Text = user.DisplayName;
        fldEmail.Text = user.Email;
        fldMessage.Text = $"Hello, I'm interested in \"{property.Title}\" in {property.Location}. " +
                          "Is it still available? I'd like to arrange a visit.";
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        fldMessage.Focus();
    }

    private void Send()
    {
        var r = AppHost.Services.Inquiries.Send(_property!.Id, fldName.Text, fldEmail.Text, fldMessage.Text);
        if (!r.Ok)
        {
            KField field = r.Field switch
            {
                "name" => fldName,
                "email" => fldEmail,
                _ => fldMessage,
            };
            field.Error = r.Error;
            field.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
    }
}
