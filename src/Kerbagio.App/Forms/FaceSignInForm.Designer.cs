#nullable disable

namespace Kerbagio.App.Forms;

partial class FaceSignInForm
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
        components = new System.ComponentModel.Container();
        lblTitle = new Kerbagio.App.Controls.KLabel();
        lblSubtitle = new Kerbagio.App.Controls.KLabel();
        camera = new Kerbagio.App.Controls.CameraView();
        lblHint = new Kerbagio.App.Controls.KLabel();
        btnRetry = new Kerbagio.App.Controls.KButton();
        btnPassword = new Kerbagio.App.Controls.KButton();
        timeout = new System.Windows.Forms.Timer(components);
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.Location = new Point(28, 24);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Sign in with Face ID";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // lblSubtitle
        //
        lblSubtitle.Location = new Point(28, 64);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Look at the camera and hold still for a moment.";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // camera
        //
        camera.Location = new Point(28, 100);
        camera.Name = "camera";
        camera.Size = new Size(564, 400);
        camera.TabIndex = 2;
        //
        // lblHint
        //
        lblHint.AutoSize = false;
        lblHint.Location = new Point(28, 512);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(564, 28);
        lblHint.TabIndex = 3;
        lblHint.Text = "Starting camera…";
        lblHint.TextAlign = ContentAlignment.MiddleCenter;
        lblHint.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        //
        // btnRetry
        //
        btnRetry.Location = new Point(472, 560);
        btnRetry.Name = "btnRetry";
        btnRetry.Size = new Size(120, 44);
        btnRetry.TabIndex = 4;
        btnRetry.Text = "Try again";
        btnRetry.Visible = false;
        //
        // btnPassword
        //
        btnPassword.DialogResult = DialogResult.Cancel;
        btnPassword.Location = new Point(28, 560);
        btnPassword.Name = "btnPassword";
        btnPassword.Size = new Size(200, 44);
        btnPassword.TabIndex = 5;
        btnPassword.Text = "Use my password instead";
        btnPassword.Variant = Kerbagio.App.Controls.ButtonVariant.Ghost;
        //
        // timeout
        //
        timeout.Interval = 20000;
        //
        // FaceSignInForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnPassword;
        ClientSize = new Size(620, 632);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(camera);
        Controls.Add(lblHint);
        Controls.Add(btnRetry);
        Controls.Add(btnPassword);
        Name = "FaceSignInForm";
        Text = "Face ID";
        ResumeLayout(false);
        PerformLayout();
    }

    private Kerbagio.App.Controls.KLabel lblTitle;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.CameraView camera;
    private Kerbagio.App.Controls.KLabel lblHint;
    private Kerbagio.App.Controls.KButton btnRetry;
    private Kerbagio.App.Controls.KButton btnPassword;
    private System.Windows.Forms.Timer timeout;
}
