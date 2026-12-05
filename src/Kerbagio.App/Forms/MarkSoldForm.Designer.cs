#nullable disable

namespace Kerbagio.App.Forms;

partial class MarkSoldForm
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
        fldBuyer = new Kerbagio.App.Controls.KTextField();
        fldAmount = new Kerbagio.App.Controls.KTextField();
        fldDate = new Kerbagio.App.Controls.KDateField();
        btnSave = new Kerbagio.App.Controls.KButton();
        btnCancel = new Kerbagio.App.Controls.KButton();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.Location = new Point(28, 24);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Mark as sold";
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
        // fldBuyer
        //
        fldBuyer.LabelText = "Buyer's name";
        fldBuyer.Location = new Point(28, 100);
        fldBuyer.MaxLength = 80;
        fldBuyer.Name = "fldBuyer";
        fldBuyer.Size = new Size(404, 82);
        fldBuyer.TabIndex = 2;
        //
        // fldAmount
        //
        fldAmount.LabelText = "Sale amount (USD)";
        fldAmount.Location = new Point(28, 184);
        fldAmount.Name = "fldAmount";
        fldAmount.Size = new Size(196, 82);
        fldAmount.TabIndex = 3;
        //
        // fldDate
        //
        fldDate.LabelText = "Date of sale";
        fldDate.Location = new Point(236, 184);
        fldDate.Name = "fldDate";
        fldDate.Size = new Size(196, 82);
        fldDate.TabIndex = 4;
        //
        // btnSave
        //
        btnSave.Glyph = "";
        btnSave.Location = new Point(292, 288);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(140, 44);
        btnSave.TabIndex = 5;
        btnSave.Text = "Record sale";
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(176, 288);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(104, 44);
        btnCancel.TabIndex = 6;
        btnCancel.Text = "Cancel";
        btnCancel.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // MarkSoldForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AcceptButton = btnSave;
        CancelButton = btnCancel;
        ClientSize = new Size(460, 356);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(fldBuyer);
        Controls.Add(fldAmount);
        Controls.Add(fldDate);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        Name = "MarkSoldForm";
        Text = "Mark as sold";
        ResumeLayout(false);
        PerformLayout();
    }

    private Kerbagio.App.Controls.KLabel lblTitle;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.KTextField fldBuyer;
    private Kerbagio.App.Controls.KTextField fldAmount;
    private Kerbagio.App.Controls.KDateField fldDate;
    private Kerbagio.App.Controls.KButton btnSave;
    private Kerbagio.App.Controls.KButton btnCancel;
}
