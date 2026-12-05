using Kerbagio.App.Theme;
using Kerbagio.FaceId;

namespace Kerbagio.App.Forms;

public partial class SignInView : UserControl
{
    public SignInView()
    {
        InitializeComponent();
        BackColor = AppTheme.Current.Surface;
        btnSignIn.Click += async (_, _) => await SignInAsync();
        btnCreateAccount.Click += (_, _) => CreateAccountRequested?.Invoke(this, EventArgs.Empty);
        btnFaceId.Click += (_, _) => FaceIdRequested?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? SignedIn;
    public event EventHandler? CreateAccountRequested;
    public event EventHandler? FaceIdRequested;

    public Controls.KButton AcceptButton => btnSignIn;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!AppHost.IsRunning)
        {
            return;
        }

        fldUsername.Text = AppHost.Settings.LastUsername;
        UpdateFaceId();
    }

    public void FocusFirst()
    {
        if (fldUsername.Text.Length > 0)
        {
            fldPassword.Focus();
        }
        else
        {
            fldUsername.Focus();
        }
    }

    public void UpdateFaceId()
    {
        var modelsReady = FaceEngine.ModelsAvailable();
        var enrolled = modelsReady && AppHost.Services.Faces.AnyEnrolled();
        btnFaceId.Enabled = enrolled;
        lblFaceHint.Text = !modelsReady
            ? "Face ID models are missing. Build the app once with internet access to download them."
            : enrolled ? "Look at the camera to sign in. It only takes a second."
            : "Turn on Face ID in Settings after you sign in.";
    }

    private async Task SignInAsync()
    {
        var username = fldUsername.Text.Trim();
        var password = fldPassword.Text;
        if (username.Length == 0)
        {
            fldUsername.Error = "Enter your username.";
            fldUsername.Focus();
            return;
        }

        if (password.Length == 0)
        {
            fldPassword.Error = "Enter your password.";
            fldPassword.Focus();
            return;
        }

        btnSignIn.IsBusy = true;
        // Password hashing is deliberately slow; keep the window responsive.
        var result = await Task.Run(() => AppHost.Services.Auth.SignIn(username, password));
        btnSignIn.IsBusy = false;

        if (!result.Ok)
        {
            fldPassword.Error = result.Error;
            fldPassword.TextBox.SelectAll();
            fldPassword.Focus();
            return;
        }

        AppHost.Settings.LastUsername = result.Value!.Username;
        AppHost.SaveSettings();
        fldPassword.Text = "";
        SignedIn?.Invoke(this, EventArgs.Empty);
    }
}
