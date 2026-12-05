using System.Diagnostics;
using Kerbagio.App.Controls;
using Kerbagio.App.Theme;
using Kerbagio.Core.Services;
using Kerbagio.FaceId;

namespace Kerbagio.App.Forms;

/// <summary>
/// Face ID setup: confirm the password, then capture 5 good frames a moment apart.
/// Only the embeddings are saved. v1 saved a photo of the user's face next to the .exe.
/// </summary>
public partial class FaceEnrollForm : DialogBase
{
    private static readonly TimeSpan Spacing = TimeSpan.FromMilliseconds(450);
    private readonly List<float[]> _samples = [];
    private readonly Stopwatch _sinceLast = new();
    private FaceSession? _session;
    private bool _finished;

    public FaceEnrollForm()
    {
        InitializeComponent();
        passwordPanel.BackColor = AppTheme.Current.Surface;
        btnContinue.Click += async (_, _) => await ConfirmAsync();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        fldPassword.Focus();
    }

    private async Task ConfirmAsync()
    {
        var password = fldPassword.Text;
        btnContinue.IsBusy = true;
        var ok = await Task.Run(() => AppHost.Services.Auth.ConfirmPassword(password));
        btnContinue.IsBusy = false;
        if (!ok)
        {
            fldPassword.Error = "That's not your current password.";
            fldPassword.Focus();
            return;
        }

        passwordPanel.Visible = false;
        AcceptButton = null;
        camera.Visible = lblHint.Visible = lblProgress.Visible = true;
        lblSubtitle.Text = "Look at the camera. Move your head slightly between captures.";
        StartCamera();
    }

    private void StartCamera()
    {
        _samples.Clear();
        UpdateProgress();
        lblHint.Text = "Starting camera…";
        _session = new FaceSession(AppHost.Settings.CameraIndex);
        _session.FrameReady += OnFrame;
        _session.Failed += message =>
        {
            camera.Status = message;
            lblHint.Text = "The camera isn't available";
        };
        _session.Start();
        _sinceLast.Restart();
    }

    private void OnFrame(Bitmap frame, FaceAnalysis analysis)
    {
        camera.ShowFrame(frame, analysis);
        if (_finished)
        {
            return;
        }

        if (analysis.Quality != FaceQuality.Good || analysis.Embedding is null)
        {
            lblHint.Text = analysis.Hint;
            return;
        }

        lblHint.Text = "Great, hold still…";
        if (_sinceLast.Elapsed < Spacing)
        {
            return;
        }

        _samples.Add(analysis.Embedding);
        _sinceLast.Restart();
        UpdateProgress();
        if (_samples.Count >= FaceService.EnrollmentSamples)
        {
            Finish();
        }
    }

    private void UpdateProgress()
    {
        var n = _samples.Count;
        var dots = new string('●', n) + new string('○', FaceService.EnrollmentSamples - n);
        lblProgress.Text = $"{dots}   {n} of {FaceService.EnrollmentSamples} captures";
    }

    private void Finish()
    {
        _finished = true;
        _session?.Dispose();
        _session = null;
        var result = AppHost.Services.Faces.Enroll(_samples);
        if (result.Ok)
        {
            DialogResult = DialogResult.OK;
            return;
        }

        camera.Status = result.Error!;
        lblHint.Text = "Let's try that again";
        _finished = false;
        BeginInvoke(async () =>
        {
            await Task.Delay(1500);
            if (!IsDisposed)
            {
                StartCamera();
            }
        });
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _session?.Dispose();
        _session = null;
        base.OnFormClosing(e);
    }
}
