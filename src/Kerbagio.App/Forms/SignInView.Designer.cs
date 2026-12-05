#nullable disable

namespace Kerbagio.App.Forms;

partial class SignInView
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
        fldUsername = new Kerbagio.App.Controls.KTextField();
        fldPassword = new Kerbagio.App.Controls.KTextField();
        btnSignIn = new Kerbagio.App.Controls.KButton();
        lblOr = new Kerbagio.App.Controls.KLabel();
        btnFaceId = new Kerbagio.App.Controls.KButton();
        lblFaceHint = new Kerbagio.App.Controls.KLabel();
        btnCreateAccount = new Kerbagio.App.Controls.KButton();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Welcome back";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // lblSubtitle
        //
        lblSubtitle.Location = new Point(0, 42);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Sign in to browse, list and manage properties.";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // fldUsername
        //
        fldUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        fldUsername.LabelText = "Username";
        fldUsername.Location = new Point(0, 92);
        fldUsername.MaxLength = 32;
        fldUsername.Name = "fldUsername";
        fldUsername.Size = new Size(364, 82);
        fldUsername.TabIndex = 2;
        //
        // fldPassword
        //
        fldPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        fldPassword.LabelText = "Password";
        fldPassword.Location = new Point(0, 176);
        fldPassword.MaxLength = 128;
        fldPassword.Name = "fldPassword";
        fldPassword.Password = true;
        fldPassword.Size = new Size(364, 82);
        fldPassword.TabIndex = 3;
        //
        // btnSignIn
        //
        btnSignIn.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnSignIn.BusyText = "Signing in…";
        btnSignIn.Location = new Point(0, 266);
        btnSignIn.Name = "btnSignIn";
        btnSignIn.Size = new Size(364, 44);
        btnSignIn.TabIndex = 4;
        btnSignIn.Text = "Sign in";
        //
        // lblOr
        //
        lblOr.AutoSize = false;
        lblOr.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblOr.Location = new Point(0, 322);
        lblOr.Size = new Size(364, 22);
        lblOr.TextAlign = ContentAlignment.TopCenter;
        lblOr.Name = "lblOr";
        lblOr.TabIndex = 5;
        lblOr.Text = "or";
        lblOr.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // btnFaceId
        //
        btnFaceId.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnFaceId.Glyph = "";
        btnFaceId.Location = new Point(0, 348);
        btnFaceId.Name = "btnFaceId";
        btnFaceId.Size = new Size(364, 44);
        btnFaceId.TabIndex = 6;
        btnFaceId.Text = "Sign in with Face ID";
        btnFaceId.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // lblFaceHint
        //
        lblFaceHint.AutoSize = false;
        lblFaceHint.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblFaceHint.Location = new Point(0, 398);
        lblFaceHint.Name = "lblFaceHint";
        lblFaceHint.Size = new Size(364, 36);
        lblFaceHint.TabIndex = 7;
        lblFaceHint.Text = "Turn on Face ID in Settings after you sign in.";
        lblFaceHint.TextAlign = ContentAlignment.TopCenter;
        lblFaceHint.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // btnCreateAccount
        //
        btnCreateAccount.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnCreateAccount.Location = new Point(0, 448);
        btnCreateAccount.Name = "btnCreateAccount";
        btnCreateAccount.Size = new Size(364, 40);
        btnCreateAccount.TabIndex = 8;
        btnCreateAccount.Text = "New here? Create an account";
        btnCreateAccount.Variant = Kerbagio.App.Controls.ButtonVariant.Ghost;
        //
        // SignInView
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(fldUsername);
        Controls.Add(fldPassword);
        Controls.Add(btnSignIn);
        Controls.Add(lblOr);
        Controls.Add(btnFaceId);
        Controls.Add(lblFaceHint);
        Controls.Add(btnCreateAccount);
        Name = "SignInView";
        Size = new Size(364, 492);
        ResumeLayout(false);
        PerformLayout();
    }

    private Kerbagio.App.Controls.KLabel lblTitle;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.KTextField fldUsername;
    private Kerbagio.App.Controls.KTextField fldPassword;
    private Kerbagio.App.Controls.KButton btnSignIn;
    private Kerbagio.App.Controls.KLabel lblOr;
    private Kerbagio.App.Controls.KButton btnFaceId;
    private Kerbagio.App.Controls.KLabel lblFaceHint;
    private Kerbagio.App.Controls.KButton btnCreateAccount;
}
