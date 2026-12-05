#nullable disable

namespace Kerbagio.App.Forms;

partial class RequestChangesForm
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
        fldNote = new Kerbagio.App.Controls.KTextField();
        btnSave = new Kerbagio.App.Controls.KButton();
        btnCancel = new Kerbagio.App.Controls.KButton();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.Location = new Point(28, 24);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Request changes";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // lblSubtitle
        //
        lblSubtitle.Location = new Point(28, 64);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Listing";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // fldNote
        //
        fldNote.BoxHeight = 120;
        fldNote.LabelText = "What should the owner change?";
        fldNote.Location = new Point(28, 100);
        fldNote.MaxLength = 300;
        fldNote.Multiline = true;
        fldNote.Name = "fldNote";
        fldNote.Placeholder = "e.g. Please add photos of the kitchen and check the size.";
        fldNote.Size = new Size(444, 82);
        fldNote.TabIndex = 2;
        //
        // btnSave
        //
        btnSave.Location = new Point(292, 270);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(180, 44);
        btnSave.TabIndex = 3;
        btnSave.Text = "Request changes";
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(176, 270);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(104, 44);
        btnCancel.TabIndex = 4;
        btnCancel.Text = "Cancel";
        btnCancel.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // RequestChangesForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnCancel;
        ClientSize = new Size(500, 338);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(fldNote);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        Name = "RequestChangesForm";
        Text = "Request changes";
        ResumeLayout(false);
        PerformLayout();
    }

    private Kerbagio.App.Controls.KLabel lblTitle;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.KTextField fldNote;
    private Kerbagio.App.Controls.KButton btnSave;
    private Kerbagio.App.Controls.KButton btnCancel;
}
