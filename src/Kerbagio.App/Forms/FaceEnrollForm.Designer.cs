#nullable disable

namespace Kerbagio.App.Forms;

partial class FaceEnrollForm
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
        passwordPanel = new Panel();
        fldPassword = new Kerbagio.App.Controls.KTextField();
        btnContinue = new Kerbagio.App.Controls.KButton();
        lblNextTitle = new Kerbagio.App.Controls.KLabel();
        lblNext = new Kerbagio.App.Controls.KLabel();
        camera = new Kerbagio.App.Controls.CameraView();
        lblHint = new Kerbagio.App.Controls.KLabel();
        lblProgress = new Kerbagio.App.Controls.KLabel();
        btnCancel = new Kerbagio.App.Controls.KButton();
        passwordPanel.SuspendLayout();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.Location = new Point(28, 24);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Set up Face ID";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // lblSubtitle
        //
        lblSubtitle.Location = new Point(28, 64);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "First, confirm it's you.";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // passwordPanel
        //
        passwordPanel.Controls.Add(fldPassword);
        passwordPanel.Controls.Add(btnContinue);
        passwordPanel.Controls.Add(lblNextTitle);
        passwordPanel.Controls.Add(lblNext);
        passwordPanel.Location = new Point(28, 100);
        passwordPanel.Name = "passwordPanel";
        passwordPanel.Size = new Size(564, 400);
        passwordPanel.TabIndex = 2;
        //
        // fldPassword
        //
        fldPassword.LabelText = "Your password";
        fldPassword.Location = new Point(0, 0);
        fldPassword.Name = "fldPassword";
        fldPassword.Password = true;
        fldPassword.Size = new Size(564, 82);
        fldPassword.TabIndex = 0;
        //
        // btnContinue
        //
        btnContinue.Location = new Point(444, 90);
        btnContinue.Name = "btnContinue";
        btnContinue.Size = new Size(120, 44);
        btnContinue.TabIndex = 1;
        btnContinue.Text = "Continue";
        //
        // lblNextTitle
        //
        lblNextTitle.Location = new Point(0, 176);
        lblNextTitle.Name = "lblNextTitle";
        lblNextTitle.TabIndex = 2;
        lblNextTitle.Text = "What happens next";
        lblNextTitle.TextStyle = Kerbagio.App.Controls.TextStyle.BodyStrong;
        //
        // lblNext
        //
        lblNext.AutoSize = false;
        lblNext.Location = new Point(0, 206);
        lblNext.Name = "lblNext";
        lblNext.Size = new Size(564, 150);
        lblNext.TabIndex = 3;
        lblNext.Text = "1.  The camera turns on and takes 5 quick captures of your face.\r\n\r\n2.  Each capture becomes 128 numbers saved on this computer. No photo is kept.\r\n\r\n3.  Next time, choose \"Sign in with Face ID\" on the sign-in screen.";
        lblNext.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // camera
        //
        camera.Location = new Point(28, 100);
        camera.Name = "camera";
        camera.Size = new Size(564, 400);
        camera.TabIndex = 3;
        camera.Visible = false;
        //
        // lblHint
        //
        lblHint.AutoSize = false;
        lblHint.Location = new Point(28, 512);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(564, 28);
        lblHint.TabIndex = 4;
        lblHint.TextAlign = ContentAlignment.MiddleCenter;
        lblHint.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        lblHint.Visible = false;
        //
        // lblProgress
        //
        lblProgress.AutoSize = false;
        lblProgress.Location = new Point(28, 540);
        lblProgress.Name = "lblProgress";
        lblProgress.Size = new Size(564, 22);
        lblProgress.TabIndex = 5;
        lblProgress.TextAlign = ContentAlignment.MiddleCenter;
        lblProgress.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        lblProgress.Visible = false;
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(28, 572);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(104, 44);
        btnCancel.TabIndex = 6;
        btnCancel.Text = "Cancel";
        btnCancel.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // FaceEnrollForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AcceptButton = btnContinue;
        CancelButton = btnCancel;
        ClientSize = new Size(620, 644);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(passwordPanel);
        Controls.Add(camera);
        Controls.Add(lblHint);
        Controls.Add(lblProgress);
        Controls.Add(btnCancel);
        Name = "FaceEnrollForm";
        Text = "Face ID";
        passwordPanel.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private Kerbagio.App.Controls.KLabel lblTitle;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Panel passwordPanel;
    private Kerbagio.App.Controls.KTextField fldPassword;
    private Kerbagio.App.Controls.KButton btnContinue;
    private Kerbagio.App.Controls.KLabel lblNextTitle;
    private Kerbagio.App.Controls.KLabel lblNext;
    private Kerbagio.App.Controls.CameraView camera;
    private Kerbagio.App.Controls.KLabel lblHint;
    private Kerbagio.App.Controls.KLabel lblProgress;
    private Kerbagio.App.Controls.KButton btnCancel;
}
