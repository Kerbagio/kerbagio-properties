#nullable disable

namespace Kerbagio.App.Forms;

partial class ContactOwnerForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Kerbagio.App.Controls.KLabel();
        lblSubtitle = new Kerbagio.App.Controls.KLabel();
        fldName = new Kerbagio.App.Controls.KTextField();
        fldEmail = new Kerbagio.App.Controls.KTextField();
        fldMessage = new Kerbagio.App.Controls.KTextField();
        btnSend = new Kerbagio.App.Controls.KButton();
        btnCancel = new Kerbagio.App.Controls.KButton();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.Location = new Point(28, 24);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Contact the owner";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // lblSubtitle
        //
        lblSubtitle.Location = new Point(28, 64);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "About this listing";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // fldName
        //
        fldName.LabelText = "Your name";
        fldName.Location = new Point(28, 100);
        fldName.MaxLength = 80;
        fldName.Name = "fldName";
        fldName.Size = new Size(240, 82);
        fldName.TabIndex = 2;
        //
        // fldEmail
        //
        fldEmail.LabelText = "Your email";
        fldEmail.Location = new Point(280, 100);
        fldEmail.MaxLength = 254;
        fldEmail.Name = "fldEmail";
        fldEmail.Size = new Size(252, 82);
        fldEmail.TabIndex = 3;
        //
        // fldMessage
        //
        fldMessage.BoxHeight = 140;
        fldMessage.LabelText = "Message";
        fldMessage.Location = new Point(28, 184);
        fldMessage.MaxLength = 2000;
        fldMessage.Multiline = true;
        fldMessage.Name = "fldMessage";
        fldMessage.Size = new Size(504, 182);
        fldMessage.TabIndex = 4;
        //
        // btnSend
        //
        btnSend.Glyph = "";
        btnSend.Location = new Point(392, 384);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(140, 44);
        btnSend.TabIndex = 5;
        btnSend.Text = "Send message";
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(276, 384);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(104, 44);
        btnCancel.TabIndex = 6;
        btnCancel.Text = "Cancel";
        btnCancel.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // ContactOwnerForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnCancel;
        ClientSize = new Size(560, 452);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(fldName);
        Controls.Add(fldEmail);
        Controls.Add(fldMessage);
        Controls.Add(btnSend);
        Controls.Add(btnCancel);
        Name = "ContactOwnerForm";
        Text = "Contact the owner";
        ResumeLayout(false);
        PerformLayout();
    }

    private Kerbagio.App.Controls.KLabel lblTitle;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.KTextField fldName;
    private Kerbagio.App.Controls.KTextField fldEmail;
    private Kerbagio.App.Controls.KTextField fldMessage;
    private Kerbagio.App.Controls.KButton btnSend;
    private Kerbagio.App.Controls.KButton btnCancel;
}
