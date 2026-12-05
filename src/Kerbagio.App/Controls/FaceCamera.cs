using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using Kerbagio.App.Theme;
using Kerbagio.FaceId;
using OpenCvSharp;

namespace Kerbagio.App.Controls;

/// <summary>
/// Runs the webcam and the face models on a background thread and hands each analyzed
/// frame to the UI thread. Frames that arrive while the UI is still busy are skipped.
/// </summary>
public sealed class FaceSession : IDisposable
{
    private readonly CameraSource _camera;
    private readonly SynchronizationContext _ui;
    private FaceEngine? _engine;
    private int _uiBusy;
    private bool _disposed;

    public FaceSession(int cameraIndex)
    {
        _ui = SynchronizationContext.Current ?? throw new InvalidOperationException("Create the session on the UI thread.");
        _camera = new CameraSource(cameraIndex);
        _camera.FrameArrived += OnFrame;
        _camera.Failed += message => Post(() => Failed?.Invoke(message));
    }

    /// <summary>Raised on the UI thread. The handler owns the bitmap and must dispose it.</summary>
    public event Action<Bitmap, FaceAnalysis>? FrameReady;

    public event Action<string>? Failed;

    public void Start() => _camera.Start();

    private void OnFrame(Mat frame)
    {
        if (_disposed || Interlocked.CompareExchange(ref _uiBusy, 1, 0) != 0)
        {
            return;
        }

        try
        {
            // Load the models on this thread the first time (about half a second).
            _engine ??= new FaceEngine(FaceEngine.DefaultModelDirectory);
            var analysis = _engine.Analyze(frame);
            var bitmap = ToBitmap(frame);
            _ui.Post(_ =>
            {
                try
                {
                    if (_disposed)
                    {
                        bitmap.Dispose();
                    }
                    else
                    {
                        FrameReady?.Invoke(bitmap, analysis);
                    }
                }
                finally
                {
                    Volatile.Write(ref _uiBusy, 0);
                }
            }, null);
        }
        catch (Exception ex) when (ex is OpenCVException or FileNotFoundException or InvalidOperationException)
        {
            Volatile.Write(ref _uiBusy, 0);
            Post(() => Failed?.Invoke("Face ID couldn't start: " + ex.Message));
            _camera.Stop();
        }
    }

    private void Post(Action action) => _ui.Post(_ =>
    {
        if (!_disposed)
        {
            action();
        }
    }, null);

    /// <summary>Copies an 8-bit BGR Mat into a 24-bit bitmap (same byte order).</summary>
    private static Bitmap ToBitmap(Mat bgr)
    {
        var width = bgr.Width;
        var height = bgr.Height;
        var source = bgr.Data;
        var bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
        var data = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
        try
        {
            var rowBytes = width * 3;
            var row = new byte[rowBytes];
            var step = (long)bgr.Step();
            for (var y = 0; y < height; y++)
            {
                Marshal.Copy(source + (nint)(y * step), row, 0, rowBytes);
                Marshal.Copy(row, 0, data.Scan0 + (y * data.Stride), rowBytes);
            }
        }
        finally
        {
            bitmap.UnlockBits(data);
        }

        return bitmap;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _camera.Dispose(); // waits for the camera thread, so the engine is no longer in use
        _engine?.Dispose();
    }
}

/// <summary>Live camera preview with a face outline: gold when the face is good, white otherwise.</summary>
public class CameraView : Control
{
    private Bitmap? _frame;
    private FaceAnalysis? _analysis;
    private string _status = "Starting camera…";

    public CameraView()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw, true);
        Size = this.S(new System.Drawing.Size(560, 420));
        AccessibleRole = AccessibleRole.Animation;
        AccessibleName = "Camera preview";
    }

    /// <summary>Message shown instead of the picture (setting it clears the last frame).</summary>
    [System.ComponentModel.DefaultValue("Starting camera…")]
    public string Status
    {
        get => _status;
        set
        {
            _status = value;
            _frame?.Dispose();
            _frame = null;
            _analysis = null;
            Invalidate();
        }
    }

    public void ShowFrame(Bitmap frame, FaceAnalysis analysis)
    {
        var old = _frame;
        _frame = frame;
        _analysis = analysis;
        old?.Dispose();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        var g = e.Graphics;
        var p = AppTheme.Current;
        g.Clear(Parent?.BackColor ?? p.Surface);
        AppTheme.HighQuality(g);
        var rect = new RectangleF(0, 0, Width - 1, Height - 1);
        using var clip = AppTheme.RoundRect(rect, this.Sf(16));
        var state = g.Save();
        g.SetClip(clip);
        using (var bg = new SolidBrush(Tokens.Hex("#0B1220")))
        {
            g.FillRectangle(bg, rect);
        }

        if (_frame is null)
        {
            KText.Draw(g, _status, Fonts.BodyStrong, Rectangle.Round(rect), Tokens.Hex("#C9D3E6"),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            g.Restore(state);
            return;
        }

        // Cover-fit the frame and remember the mapping for the overlay.
        var scale = Math.Max(rect.Width / _frame.Width, rect.Height / _frame.Height);
        var w = _frame.Width * scale;
        var h = _frame.Height * scale;
        var ox = (rect.Width - w) / 2;
        var oy = (rect.Height - h) / 2;
        g.DrawImage(_frame, ox, oy, w, h);

        // Guide oval in the middle.
        var guide = new RectangleF((Width / 2f) - (Height * 0.26f), Height * 0.14f, Height * 0.52f, Height * 0.68f);
        using (var dim = new System.Drawing.Drawing2D.GraphicsPath())
        {
            dim.AddRectangle(rect);
            dim.AddEllipse(guide);
            using var shade = new SolidBrush(Color.FromArgb(90, 8, 14, 28));
            g.FillPath(shade, dim);
        }

        var good = _analysis?.Quality == FaceQuality.Good;
        using (var pen = new Pen(good ? p.SidebarAccent : Color.FromArgb(200, 255, 255, 255), good ? 3f : 2f))
        {
            pen.DashStyle = good ? System.Drawing.Drawing2D.DashStyle.Solid : System.Drawing.Drawing2D.DashStyle.Dash;
            g.DrawEllipse(pen, guide);
        }

        if (_analysis?.Face is { } face)
        {
            var box = face.Box;
            var r = new RectangleF(ox + (box.X * scale), oy + (box.Y * scale), box.Width * scale, box.Height * scale);
            using var path = AppTheme.RoundRect(r, this.Sf(14));
            using var pen = new Pen(good ? p.SidebarAccent : Color.FromArgb(160, 255, 255, 255), 2f);
            g.DrawPath(pen, path);
        }

        g.Restore(state);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _frame?.Dispose();
            _frame = null;
        }

        base.Dispose(disposing);
    }
}
