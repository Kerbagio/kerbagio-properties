using Kerbagio.App.Controls;
using Kerbagio.App.Forms;
using Kerbagio.App.Theme;
using Kerbagio.FaceId;

namespace Kerbagio.App.Pages;

public partial class SettingsPage : PageBase
{
    private const string RepositoryUrl = "https://github.com/Kerbagio/kerbagio-properties";
    private bool _loading;

    public SettingsPage()
    {
        InitializeComponent();
        header.BackColor = AppTheme.Current.Background;
        segTheme.Items = ["Match Windows", "Light", "Dark"];
        segTheme.SelectedIndexChanged += (_, _) => ChangeTheme();
        btnSaveProfile.Click += (_, _) => SaveProfile();
        btnChangePassword.Click += async (_, _) => await ChangePasswordAsync();
        btnFaceSetup.Click += (_, _) => SetUpFaceId();
        btnFaceRemove.Click += (_, _) => RemoveFaceId();
        btnGithub.Click += (_, _) => AppHost.OpenExternal(RepositoryUrl);
        body.Resize += (_, _) => FitColumns();

        var version = typeof(SettingsPage).Assembly.GetName().Version;
        lblVersion.Text = $"Kerbagio Properties {version?.ToString(2)}";
        lblAboutText.Text = "First built in May 2025 as a first-year computer science project, and rebuilt in 2026 " +
                            "with a real database, secure accounts, listing approval and a working Face ID.";
    }

    public override void RefreshData()
    {
        _loading = true;
        var user = Services.Session.RequireUser();
        fldFullName.Text = user.FullName;
        fldEmail.Text = user.Email;
        segTheme.SelectedIndex = (int)AppHost.Settings.Theme;
        _loading = false;
        UpdateFaceCard();
        FitColumns();
    }

    private void FitColumns()
    {
        var width = Math.Max(360, (body.ClientSize.Width - 24) / 2);
        foreach (var card in new[] { cardProfile, cardPassword, cardFace, cardAppearance, cardAbout })
        {
            card.Width = width;
        }
    }

    private void UpdateFaceCard()
    {
        var models = FaceEngine.ModelsAvailable();
        var enrolled = Services.Faces.IsEnrolled();
        badgeFace.Text = enrolled ? "On" : "Off";
        badgeFace.Kind = enrolled ? BadgeKind.Success : BadgeKind.Neutral;
        badgeFace.Left = cardFace.Width - cardFace.Padding.Right - badgeFace.Width;
        btnFaceSetup.Text = enrolled ? "Set up again" : "Set up Face ID";
        btnFaceSetup.Enabled = models;
        btnFaceRemove.Visible = enrolled;
        btnFaceRemove.Left = btnFaceSetup.Right + 12;
        lblFaceInfo.Text = !models
            ? "The face models are missing. Build the app once with internet access so they can be downloaded."
            : "Sign in by looking at your camera. Kerbagio keeps a numeric face template (128 numbers per capture) " +
              "on this computer, never a photo of you. It is not a liveness check, so keep using a strong password too.";
    }

    private void SaveProfile()
    {
        var r = Services.Auth.UpdateProfile(fldFullName.Text, fldEmail.Text);
        if (!r.Ok)
        {
            (r.Field == "email" ? fldEmail : fldFullName).Error = r.Error;
            return;
        }

        Toast("Profile saved.");
    }

    private async Task ChangePasswordAsync()
    {
        if (fldNew.Text != fldConfirm.Text)
        {
            fldConfirm.Error = "The passwords don't match.";
            return;
        }

        var (current, next) = (fldCurrent.Text, fldNew.Text);
        btnChangePassword.IsBusy = true;
        var r = await Task.Run(() => Services.Auth.ChangePassword(current, next));
        btnChangePassword.IsBusy = false;
        if (!r.Ok)
        {
            (r.Field == "currentPassword" ? fldCurrent : fldNew).Error = r.Error;
            return;
        }

        fldCurrent.Text = fldNew.Text = fldConfirm.Text = "";
        Toast("Password changed.");
    }

    private void SetUpFaceId()
    {
        using var enroll = new FaceEnrollForm();
        if (enroll.ShowDialog(FindForm()) == DialogResult.OK)
        {
            Toast("Face ID is on. You can use it next time you sign in.");
        }

        UpdateFaceCard();
    }

    private void RemoveFaceId()
    {
        if (!Dialogs.Confirm(FindForm(), "Turn off Face ID?", "Your face template will be deleted from this computer.", "Turn off"))
        {
            return;
        }

        Services.Faces.Remove();
        Toast("Face ID is off and your face template was deleted.");
        UpdateFaceCard();
    }

    private void ChangeTheme()
    {
        if (_loading)
        {
            return;
        }

        var mode = (ThemeMode)segTheme.SelectedIndex;
        if (mode == AppHost.Settings.Theme)
        {
            return;
        }

        AppHost.Settings.Theme = mode;
        AppHost.SaveSettings();
        Shell?.RequestThemeChange();
    }
}
