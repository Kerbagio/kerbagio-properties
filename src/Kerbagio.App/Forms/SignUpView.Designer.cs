#nullable disable

namespace Kerbagio.App.Forms;

partial class SignUpView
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
        fldFullName = new Kerbagio.App.Controls.KTextField();
        fldUsername = new Kerbagio.App.Controls.KTextField();
        fldEmail = new Kerbagio.App.Controls.KTextField();
        fldPassword = new Kerbagio.App.Controls.KTextField();
        fldConfirm = new Kerbagio.App.Controls.KTextField();
        lblPasswordRule = new Kerbagio.App.Controls.KLabel();
        chkSampleData = new CheckBox();
        btnCreate = new Kerbagio.App.Controls.KButton();
        btnBack = new Kerbagio.App.Controls.KButton();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Create your account";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // lblSubtitle
        //
        lblSubtitle.AutoSize = false;
        lblSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSubtitle.Location = new Point(0, 42);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(364, 40);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "List your properties and contact owners.";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // fldFullName
        //
        fldFullName.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        fldFullName.LabelText = "Full name";
        fldFullName.Location = new Point(0, 88);
        fldFullName.MaxLength = 80;
        fldFullName.Name = "fldFullName";
        fldFullName.Size = new Size(364, 82);
        fldFullName.TabIndex = 2;
        //
        // fldUsername
        //
        fldUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        fldUsername.LabelText = "Username";
        fldUsername.Location = new Point(0, 170);
        fldUsername.MaxLength = 32;
        fldUsername.Name = "fldUsername";
        fldUsername.Size = new Size(364, 82);
        fldUsername.TabIndex = 3;
        //
        // fldEmail
        //
        fldEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        fldEmail.LabelText = "Email";
        fldEmail.Location = new Point(0, 252);
        fldEmail.MaxLength = 254;
        fldEmail.Name = "fldEmail";
        fldEmail.Placeholder = "name@example.com";
        fldEmail.Size = new Size(364, 82);
        fldEmail.TabIndex = 4;
        //
        // fldPassword
        //
        fldPassword.LabelText = "Password";
        fldPassword.Location = new Point(0, 334);
        fldPassword.MaxLength = 128;
        fldPassword.Name = "fldPassword";
        fldPassword.Password = true;
        fldPassword.Size = new Size(176, 82);
        fldPassword.TabIndex = 5;
        //
        // fldConfirm
        //
        fldConfirm.LabelText = "Confirm password";
        fldConfirm.Location = new Point(188, 334);
        fldConfirm.MaxLength = 128;
        fldConfirm.Name = "fldConfirm";
        fldConfirm.Password = true;
        fldConfirm.Size = new Size(176, 82);
        fldConfirm.TabIndex = 6;
        //
        // lblPasswordRule
        //
        lblPasswordRule.Location = new Point(0, 414);
        lblPasswordRule.Name = "lblPasswordRule";
        lblPasswordRule.TabIndex = 7;
        lblPasswordRule.Text = "At least 8 characters, with a letter and a number.";
        lblPasswordRule.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // chkSampleData
        //
        chkSampleData.AutoSize = true;
        chkSampleData.Checked = true;
        chkSampleData.CheckState = CheckState.Checked;
        chkSampleData.Location = new Point(0, 442);
        chkSampleData.Name = "chkSampleData";
        chkSampleData.TabIndex = 8;
        chkSampleData.Text = "Add sample listings so I can explore the app";
        chkSampleData.UseVisualStyleBackColor = false;
        chkSampleData.Visible = false;
        //
        // btnCreate
        //
        btnCreate.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnCreate.BusyText = "Creating account…";
        btnCreate.Location = new Point(0, 476);
        btnCreate.Name = "btnCreate";
        btnCreate.Size = new Size(364, 44);
        btnCreate.TabIndex = 9;
        btnCreate.Text = "Create account";
        //
        // btnBack
        //
        btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnBack.Location = new Point(0, 528);
        btnBack.Name = "btnBack";
        btnBack.Size = new Size(364, 40);
        btnBack.TabIndex = 10;
        btnBack.Text = "Already have an account? Sign in";
        btnBack.Variant = Kerbagio.App.Controls.ButtonVariant.Ghost;
        //
        // SignUpView
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(fldFullName);
        Controls.Add(fldUsername);
        Controls.Add(fldEmail);
        Controls.Add(fldPassword);
        Controls.Add(fldConfirm);
        Controls.Add(lblPasswordRule);
        Controls.Add(chkSampleData);
        Controls.Add(btnCreate);
        Controls.Add(btnBack);
        Name = "SignUpView";
        Size = new Size(364, 572);
        ResumeLayout(false);
        PerformLayout();
    }

    private Kerbagio.App.Controls.KLabel lblTitle;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.KTextField fldFullName;
    private Kerbagio.App.Controls.KTextField fldUsername;
    private Kerbagio.App.Controls.KTextField fldEmail;
    private Kerbagio.App.Controls.KTextField fldPassword;
    private Kerbagio.App.Controls.KTextField fldConfirm;
    private Kerbagio.App.Controls.KLabel lblPasswordRule;
    private CheckBox chkSampleData;
    private Kerbagio.App.Controls.KButton btnCreate;
    private Kerbagio.App.Controls.KButton btnBack;
}
