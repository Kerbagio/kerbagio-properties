using Kerbagio.App.Controls;
using Kerbagio.Core.Models;
using Kerbagio.Core.Services;
using Kerbagio.FaceId;

namespace Kerbagio.App.Forms;

/// <summary>
/// Face ID sign-in. v1 grabbed one webcam frame and compared raw pixels, so it failed
/// with any change in lighting. Now the same person must be recognized in 3 frames in a row.
/// </summary>
public partial class FaceSignInForm : DialogBase
{
    private readonly FaceLoginTracker _tracker = new();
    private IReadOnlyList<FaceTemplate> _templates = [];
    private FaceSession? _session;
    private bool _done;

    public FaceSignInForm()
    {
        InitializeComponent();
        btnRetry.Click += (_, _) => StartCamera();
        timeout.Tick += (_, _) => TimedOut();
    }

    /// <summary>The recognized account, when DialogResult is OK.</summary>
    public long? UserId { get; private set; }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (AppHost.IsRunning)
        {
            _templates = AppHost.Services.Faces.AllTemplates();
            StartCamera();
        }
    }

    private void StartCamera()
    {
        StopCamera();
        _done = false;
        _tracker.Reset();
        btnRetry.Visible = false;
        lblHint.Text = "Starting camera…";
        camera.Status = "Starting camera…";
        _session = new FaceSession(AppHost.Settings.CameraIndex);
        _session.FrameReady += OnFrame;
        _session.Failed += message =>
        {
            camera.Status = message;
            lblHint.Text = "Face ID isn't available right now";
            btnRetry.Visible = true;
            timeout.Stop();
        };
        _session.Start();
        timeout.Start();
    }

    private void OnFrame(Bitmap frame, FaceAnalysis analysis)
    {
        camera.ShowFrame(frame, analysis);
        if (_done)
        {
            return;
        }

        if (analysis.Quality != FaceQuality.Good || analysis.Embedding is null)
        {
            _tracker.Observe(null);
            lblHint.Text = analysis.Hint;
            return;
        }

        var match = FaceMatcher.Identify(analysis.Embedding, _templates);
        var id = _tracker.Observe(match);
        lblHint.Text = match is null ? "Not recognized yet. Hold still…" : $"Checking… {_tracker.Streak} of {_tracker.RequiredFrames}";
        if (id is { } userId)
        {
            _done = true;
            UserId = userId;
            lblHint.Text = "Recognized";
            DialogResult = DialogResult.OK;
        }
    }

    private void TimedOut()
    {
        timeout.Stop();
        if (_done)
        {
            return;
        }

        StopCamera();
        camera.Status = "We couldn't recognize you.\nTry better lighting, or sign in with your password.";
        lblHint.Text = "Not recognized";
        btnRetry.Visible = true;
    }

    private void StopCamera()
    {
        timeout.Stop();
        _session?.Dispose();
        _session = null;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        StopCamera();
        base.OnFormClosing(e);
    }
}
