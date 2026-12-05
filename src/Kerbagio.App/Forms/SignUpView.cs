using Kerbagio.App.Controls;
using Kerbagio.App.Theme;

namespace Kerbagio.App.Forms;

public partial class SignUpView : UserControl
{
    private bool _setupMode;

    public SignUpView()
    {
        InitializeComponent();
        BackColor = AppTheme.Current.Surface;
        chkSampleData.ForeColor = AppTheme.Current.Text;
        chkSampleData.BackColor = AppTheme.Current.Surface;
        btnCreate.Click += async (_, _) => await CreateAsync();
        btnBack.Click += (_, _) => BackRequested?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? SignedIn;
    public event EventHandler? BackRequested;

    public KButton AcceptButton => btnCreate;

    /// <summary>First launch: the account created here is the administrator.</summary>
    [System.ComponentModel.DefaultValue(false)]
    public bool SetupMode
    {
        get => _setupMode;
        set
        {
            _setupMode = value;
            lblTitle.Text = value ? "Set up Kerbagio" : "Create your account";
            lblSubtitle.Text = value
                ? "Create the administrator account. It approves listings and manages users."
                : "List your properties and contact owners.";
            btnCreate.Text = value ? "Create administrator" : "Create account";
            chkSampleData.Visible = value;
            btnBack.Visible = !value;
        }
    }

    public void FocusFirst() => fldFullName.Focus();

    private async Task CreateAsync()
    {
        if (fldPassword.Text != fldConfirm.Text)
        {
            fldConfirm.Error = "The passwords don't match.";
            fldConfirm.Focus();
            return;
        }

        var (fullName, username, email, password) = (fldFullName.Text, fldUsername.Text, fldEmail.Text, fldPassword.Text);
        var admin = _setupMode;
        var sample = _setupMode && chkSampleData.Checked;
        btnCreate.IsBusy = true;
        var auth = AppHost.Services.Auth;
        var result = await Task.Run(() =>
        {
            var r = auth.Register(username, email, password, fullName, asAdmin: admin);
            if (r.Ok)
            {
                auth.SignIn(username, password);
                if (sample)
                {
                    SampleData.Seed(AppHost.Services);
                }
            }

            return r;
        });
        btnCreate.IsBusy = false;

        if (!result.Ok)
        {
            var field = result.Field switch
            {
                "username" => fldUsername,
                "email" => fldEmail,
                "password" => fldPassword,
                "fullName" => fldFullName,
                _ => fldUsername,
            };
            field.Error = result.Error;
            field.Focus();
            return;
        }

        AppHost.Settings.LastUsername = result.Value!.Username;
        AppHost.SaveSettings();
        SignedIn?.Invoke(this, EventArgs.Empty);
    }
}
