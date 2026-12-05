#nullable disable

namespace Kerbagio.App.Pages;

partial class SettingsPage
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
        header = new Panel();
        lblSubtitle = new Kerbagio.App.Controls.KLabel();
        lblTitle = new Kerbagio.App.Controls.KLabel();
        body = new Panel();
        grid = new TableLayoutPanel();
        leftColumn = new FlowLayoutPanel();
        cardProfile = new Kerbagio.App.Controls.KCard();
        lblProfile = new Kerbagio.App.Controls.KLabel();
        fldFullName = new Kerbagio.App.Controls.KTextField();
        fldEmail = new Kerbagio.App.Controls.KTextField();
        btnSaveProfile = new Kerbagio.App.Controls.KButton();
        cardPassword = new Kerbagio.App.Controls.KCard();
        lblPassword = new Kerbagio.App.Controls.KLabel();
        fldCurrent = new Kerbagio.App.Controls.KTextField();
        fldNew = new Kerbagio.App.Controls.KTextField();
        fldConfirm = new Kerbagio.App.Controls.KTextField();
        btnChangePassword = new Kerbagio.App.Controls.KButton();
        rightColumn = new FlowLayoutPanel();
        cardFace = new Kerbagio.App.Controls.KCard();
        lblFace = new Kerbagio.App.Controls.KLabel();
        badgeFace = new Kerbagio.App.Controls.KBadge();
        lblFaceInfo = new Kerbagio.App.Controls.KLabel();
        btnFaceSetup = new Kerbagio.App.Controls.KButton();
        btnFaceRemove = new Kerbagio.App.Controls.KButton();
        cardAppearance = new Kerbagio.App.Controls.KCard();
        lblAppearance = new Kerbagio.App.Controls.KLabel();
        segTheme = new Kerbagio.App.Controls.KSegmented();
        cardAbout = new Kerbagio.App.Controls.KCard();
        lblAbout = new Kerbagio.App.Controls.KLabel();
        lblVersion = new Kerbagio.App.Controls.KLabel();
        lblAboutText = new Kerbagio.App.Controls.KLabel();
        btnGithub = new Kerbagio.App.Controls.KButton();
        header.SuspendLayout();
        body.SuspendLayout();
        grid.SuspendLayout();
        leftColumn.SuspendLayout();
        cardProfile.SuspendLayout();
        cardPassword.SuspendLayout();
        rightColumn.SuspendLayout();
        cardFace.SuspendLayout();
        cardAppearance.SuspendLayout();
        cardAbout.SuspendLayout();
        SuspendLayout();
        //
        // header
        //
        header.Controls.Add(lblSubtitle);
        header.Controls.Add(lblTitle);
        header.Dock = DockStyle.Top;
        header.Location = new Point(32, 28);
        header.Name = "header";
        header.Size = new Size(968, 92);
        header.TabIndex = 0;
        //
        // lblSubtitle
        //
        lblSubtitle.Location = new Point(0, 44);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Your account, Face ID and how the app looks.";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // lblTitle
        //
        lblTitle.Location = new Point(0, 4);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Settings";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // body
        //
        body.AutoScroll = true;
        body.Controls.Add(grid);
        body.Dock = DockStyle.Fill;
        body.Location = new Point(32, 120);
        body.Name = "body";
        body.Size = new Size(968, 652);
        body.TabIndex = 1;
        //
        // grid
        //
        grid.ColumnCount = 2;
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        grid.Controls.Add(leftColumn, 0, 0);
        grid.Controls.Add(rightColumn, 1, 0);
        grid.Dock = DockStyle.Top;
        grid.Location = new Point(0, 0);
        grid.Name = "grid";
        grid.RowCount = 1;
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 720F));
        grid.Size = new Size(951, 720);
        grid.TabIndex = 0;
        //
        // leftColumn
        //
        leftColumn.Controls.Add(cardProfile);
        leftColumn.Controls.Add(cardPassword);
        leftColumn.Dock = DockStyle.Fill;
        leftColumn.FlowDirection = FlowDirection.TopDown;
        leftColumn.Margin = new Padding(0, 0, 8, 0);
        leftColumn.Name = "leftColumn";
        leftColumn.TabIndex = 0;
        leftColumn.WrapContents = false;
        //
        // cardProfile
        //
        cardProfile.Controls.Add(lblProfile);
        cardProfile.Controls.Add(fldFullName);
        cardProfile.Controls.Add(fldEmail);
        cardProfile.Controls.Add(btnSaveProfile);
        cardProfile.Margin = new Padding(0, 0, 0, 16);
        cardProfile.Name = "cardProfile";
        cardProfile.Padding = new Padding(24);
        cardProfile.Size = new Size(460, 300);
        cardProfile.TabIndex = 0;
        //
        // lblProfile
        //
        lblProfile.Location = new Point(24, 20);
        lblProfile.Name = "lblProfile";
        lblProfile.TabIndex = 0;
        lblProfile.Text = "Profile";
        lblProfile.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        //
        // fldFullName
        //
        fldFullName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        fldFullName.LabelText = "Full name";
        fldFullName.Location = new Point(24, 56);
        fldFullName.MaxLength = 80;
        fldFullName.Name = "fldFullName";
        fldFullName.Size = new Size(412, 82);
        fldFullName.TabIndex = 1;
        //
        // fldEmail
        //
        fldEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        fldEmail.LabelText = "Email";
        fldEmail.Location = new Point(24, 140);
        fldEmail.MaxLength = 254;
        fldEmail.Name = "fldEmail";
        fldEmail.Size = new Size(412, 82);
        fldEmail.TabIndex = 2;
        //
        // btnSaveProfile
        //
        btnSaveProfile.AutoSize = true;
        btnSaveProfile.Location = new Point(24, 232);
        btnSaveProfile.Name = "btnSaveProfile";
        btnSaveProfile.Size = new Size(120, 40);
        btnSaveProfile.TabIndex = 3;
        btnSaveProfile.Text = "Save profile";
        //
        // cardPassword
        //
        cardPassword.Controls.Add(lblPassword);
        cardPassword.Controls.Add(fldCurrent);
        cardPassword.Controls.Add(fldNew);
        cardPassword.Controls.Add(fldConfirm);
        cardPassword.Controls.Add(btnChangePassword);
        cardPassword.Margin = new Padding(0);
        cardPassword.Name = "cardPassword";
        cardPassword.Padding = new Padding(24);
        cardPassword.Size = new Size(460, 384);
        cardPassword.TabIndex = 1;
        //
        // lblPassword
        //
        lblPassword.Location = new Point(24, 20);
        lblPassword.Name = "lblPassword";
        lblPassword.TabIndex = 0;
        lblPassword.Text = "Password";
        lblPassword.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        //
        // fldCurrent
        //
        fldCurrent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        fldCurrent.LabelText = "Current password";
        fldCurrent.Location = new Point(24, 56);
        fldCurrent.Name = "fldCurrent";
        fldCurrent.Password = true;
        fldCurrent.Size = new Size(412, 82);
        fldCurrent.TabIndex = 1;
        //
        // fldNew
        //
        fldNew.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        fldNew.LabelText = "New password";
        fldNew.Location = new Point(24, 140);
        fldNew.Name = "fldNew";
        fldNew.Password = true;
        fldNew.Size = new Size(412, 82);
        fldNew.TabIndex = 2;
        //
        // fldConfirm
        //
        fldConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        fldConfirm.LabelText = "Confirm new password";
        fldConfirm.Location = new Point(24, 224);
        fldConfirm.Name = "fldConfirm";
        fldConfirm.Password = true;
        fldConfirm.Size = new Size(412, 82);
        fldConfirm.TabIndex = 3;
        //
        // btnChangePassword
        //
        btnChangePassword.AutoSize = true;
        btnChangePassword.BusyText = "Saving…";
        btnChangePassword.Location = new Point(24, 316);
        btnChangePassword.Name = "btnChangePassword";
        btnChangePassword.Size = new Size(164, 40);
        btnChangePassword.TabIndex = 4;
        btnChangePassword.Text = "Change password";
        btnChangePassword.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // rightColumn
        //
        rightColumn.Controls.Add(cardFace);
        rightColumn.Controls.Add(cardAppearance);
        rightColumn.Controls.Add(cardAbout);
        rightColumn.Dock = DockStyle.Fill;
        rightColumn.FlowDirection = FlowDirection.TopDown;
        rightColumn.Margin = new Padding(8, 0, 0, 0);
        rightColumn.Name = "rightColumn";
        rightColumn.TabIndex = 1;
        rightColumn.WrapContents = false;
        //
        // cardFace
        //
        cardFace.Controls.Add(lblFace);
        cardFace.Controls.Add(badgeFace);
        cardFace.Controls.Add(lblFaceInfo);
        cardFace.Controls.Add(btnFaceSetup);
        cardFace.Controls.Add(btnFaceRemove);
        cardFace.Margin = new Padding(0, 0, 0, 16);
        cardFace.Name = "cardFace";
        cardFace.Padding = new Padding(24);
        cardFace.Size = new Size(460, 300);
        cardFace.TabIndex = 0;
        //
        // lblFace
        //
        lblFace.Location = new Point(24, 20);
        lblFace.Name = "lblFace";
        lblFace.TabIndex = 0;
        lblFace.Text = "Face ID";
        lblFace.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        //
        // badgeFace
        //
        badgeFace.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        badgeFace.Location = new Point(356, 22);
        badgeFace.Name = "badgeFace";
        badgeFace.Size = new Size(80, 24);
        badgeFace.TabIndex = 4;
        badgeFace.Text = "Off";
        //
        // lblFaceInfo
        //
        lblFaceInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblFaceInfo.AutoSize = false;
        lblFaceInfo.Location = new Point(24, 60);
        lblFaceInfo.Name = "lblFaceInfo";
        lblFaceInfo.Size = new Size(412, 150);
        lblFaceInfo.TabIndex = 1;
        lblFaceInfo.Text = "Sign in by looking at your camera.";
        lblFaceInfo.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // btnFaceSetup
        //
        btnFaceSetup.AutoSize = true;
        btnFaceSetup.Glyph = "";
        btnFaceSetup.Location = new Point(24, 232);
        btnFaceSetup.Name = "btnFaceSetup";
        btnFaceSetup.Size = new Size(150, 40);
        btnFaceSetup.TabIndex = 2;
        btnFaceSetup.Text = "Set up Face ID";
        //
        // btnFaceRemove
        //
        btnFaceRemove.AutoSize = true;
        btnFaceRemove.Location = new Point(196, 232);
        btnFaceRemove.Name = "btnFaceRemove";
        btnFaceRemove.Size = new Size(150, 40);
        btnFaceRemove.TabIndex = 3;
        btnFaceRemove.Text = "Turn off Face ID";
        btnFaceRemove.Variant = Kerbagio.App.Controls.ButtonVariant.Ghost;
        //
        // cardAppearance
        //
        cardAppearance.Controls.Add(lblAppearance);
        cardAppearance.Controls.Add(segTheme);
        cardAppearance.Margin = new Padding(0, 0, 0, 16);
        cardAppearance.Name = "cardAppearance";
        cardAppearance.Padding = new Padding(24);
        cardAppearance.Size = new Size(460, 140);
        cardAppearance.TabIndex = 1;
        //
        // lblAppearance
        //
        lblAppearance.Location = new Point(24, 20);
        lblAppearance.Name = "lblAppearance";
        lblAppearance.TabIndex = 0;
        lblAppearance.Text = "Appearance";
        lblAppearance.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        //
        // segTheme
        //
        segTheme.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        segTheme.Location = new Point(24, 64);
        segTheme.Name = "segTheme";
        segTheme.Size = new Size(412, 40);
        segTheme.TabIndex = 1;
        //
        // cardAbout
        //
        cardAbout.Controls.Add(lblAbout);
        cardAbout.Controls.Add(lblVersion);
        cardAbout.Controls.Add(lblAboutText);
        cardAbout.Controls.Add(btnGithub);
        cardAbout.Margin = new Padding(0);
        cardAbout.Name = "cardAbout";
        cardAbout.Padding = new Padding(24);
        cardAbout.Size = new Size(460, 228);
        cardAbout.TabIndex = 2;
        //
        // lblAbout
        //
        lblAbout.Location = new Point(24, 20);
        lblAbout.Name = "lblAbout";
        lblAbout.TabIndex = 0;
        lblAbout.Text = "About";
        lblAbout.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        //
        // lblVersion
        //
        lblVersion.Location = new Point(24, 56);
        lblVersion.Name = "lblVersion";
        lblVersion.TabIndex = 1;
        lblVersion.Text = "Kerbagio Properties 2.0";
        lblVersion.TextStyle = Kerbagio.App.Controls.TextStyle.BodyStrong;
        //
        // lblAboutText
        //
        lblAboutText.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblAboutText.AutoSize = false;
        lblAboutText.Location = new Point(24, 82);
        lblAboutText.Name = "lblAboutText";
        lblAboutText.Size = new Size(412, 80);
        lblAboutText.TabIndex = 2;
        lblAboutText.Text = "First built in May 2025 as a first-year computer science project, rebuilt in 2026.";
        lblAboutText.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // btnGithub
        //
        btnGithub.AutoSize = true;
        btnGithub.Glyph = "";
        btnGithub.Location = new Point(16, 168);
        btnGithub.Name = "btnGithub";
        btnGithub.Size = new Size(170, 40);
        btnGithub.TabIndex = 3;
        btnGithub.Text = "Project on GitHub";
        btnGithub.Variant = Kerbagio.App.Controls.ButtonVariant.Ghost;
        //
        // SettingsPage
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        Controls.Add(body);
        Controls.Add(header);
        Name = "SettingsPage";
        Padding = new Padding(32, 28, 32, 28);
        Size = new Size(1032, 800);
        header.ResumeLayout(false);
        header.PerformLayout();
        body.ResumeLayout(false);
        grid.ResumeLayout(false);
        leftColumn.ResumeLayout(false);
        cardProfile.ResumeLayout(false);
        cardProfile.PerformLayout();
        cardPassword.ResumeLayout(false);
        cardPassword.PerformLayout();
        rightColumn.ResumeLayout(false);
        cardFace.ResumeLayout(false);
        cardFace.PerformLayout();
        cardAppearance.ResumeLayout(false);
        cardAppearance.PerformLayout();
        cardAbout.ResumeLayout(false);
        cardAbout.PerformLayout();
        ResumeLayout(false);
    }

    private Panel header;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.KLabel lblTitle;
    private Panel body;
    private TableLayoutPanel grid;
    private FlowLayoutPanel leftColumn;
    private Kerbagio.App.Controls.KCard cardProfile;
    private Kerbagio.App.Controls.KLabel lblProfile;
    private Kerbagio.App.Controls.KTextField fldFullName;
    private Kerbagio.App.Controls.KTextField fldEmail;
    private Kerbagio.App.Controls.KButton btnSaveProfile;
    private Kerbagio.App.Controls.KCard cardPassword;
    private Kerbagio.App.Controls.KLabel lblPassword;
    private Kerbagio.App.Controls.KTextField fldCurrent;
    private Kerbagio.App.Controls.KTextField fldNew;
    private Kerbagio.App.Controls.KTextField fldConfirm;
    private Kerbagio.App.Controls.KButton btnChangePassword;
    private FlowLayoutPanel rightColumn;
    private Kerbagio.App.Controls.KCard cardFace;
    private Kerbagio.App.Controls.KLabel lblFace;
    private Kerbagio.App.Controls.KBadge badgeFace;
    private Kerbagio.App.Controls.KLabel lblFaceInfo;
    private Kerbagio.App.Controls.KButton btnFaceSetup;
    private Kerbagio.App.Controls.KButton btnFaceRemove;
    private Kerbagio.App.Controls.KCard cardAppearance;
    private Kerbagio.App.Controls.KLabel lblAppearance;
    private Kerbagio.App.Controls.KSegmented segTheme;
    private Kerbagio.App.Controls.KCard cardAbout;
    private Kerbagio.App.Controls.KLabel lblAbout;
    private Kerbagio.App.Controls.KLabel lblVersion;
    private Kerbagio.App.Controls.KLabel lblAboutText;
    private Kerbagio.App.Controls.KButton btnGithub;
}
