using System.Drawing.Drawing2D;
using Kerbagio.App.Theme;

namespace Kerbagio.App.Forms;

/// <summary>
/// Start screen: the night skyline (redrawn from the 2025 version's background) next to sign-in,
/// sign-up and the first-run administrator setup.
/// </summary>
public partial class StartForm : Form
{
    public StartForm()
    {
        InitializeComponent();
        Icon = Images.AppIcon;
        authPanel.BackColor = AppTheme.Current.Surface;
        BackColor = AppTheme.Current.Surface;

        signInView.SignedIn += (_, _) => Complete();
        signUpView.SignedIn += (_, _) => Complete();
        signInView.CreateAccountRequested += (_, _) => ShowSignUp(setup: false);
        signUpView.BackRequested += (_, _) => ShowSignIn();
        signInView.FaceIdRequested += (_, _) => SignInWithFace();
        authPanel.Resize += (_, _) => CenterViews();
    }

    /// <summary>Raised once someone is signed in.</summary>
    public event EventHandler? SignedIn;

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        AppTheme.ApplyTitleBar(this);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!AppHost.IsRunning)
        {
            return;
        }

        if (AppHost.Services.Auth.NeedsInitialAdmin)
        {
            ShowSignUp(setup: true);
        }
        else
        {
            ShowSignIn();
        }
    }

    private void CenterViews()
    {
        foreach (Control view in new Control[] { signInView, signUpView })
        {
            view.Location = new Point((authPanel.ClientSize.Width - view.Width) / 2,
                Math.Max(24, (authPanel.ClientSize.Height - view.Height) / 2));
        }
    }

    private void ShowSignIn()
    {
        signUpView.Visible = false;
        signInView.Visible = true;
        AcceptButton = signInView.AcceptButton;
        CenterViews();
        signInView.UpdateFaceId();
        BeginInvoke(signInView.FocusFirst);
    }

    private void ShowSignUp(bool setup)
    {
        signUpView.SetupMode = setup;
        signInView.Visible = false;
        signUpView.Visible = true;
        AcceptButton = signUpView.AcceptButton;
        CenterViews();
        BeginInvoke(signUpView.FocusFirst);
    }

    private void SignInWithFace()
    {
        using var face = new FaceSignInForm();
        if (face.ShowDialog(this) == DialogResult.OK && face.UserId is { } id)
        {
            AppHost.Services.Auth.SignInVerified(id);
            Complete();
        }
    }

    private void Complete() => SignedIn?.Invoke(this, EventArgs.Empty);
}

/// <summary>
/// The start-screen artwork: a night skyline over a row of houses, in the brand's navy and gold.
/// It reworks the generated background image of the 2025 version as drawing code, so it stays
/// sharp at any window size and display scale. The scene comes from a fixed seed, so it is the
/// same every time, and it is rendered once per size.
/// </summary>
public sealed class HeroPanel : Panel
{
    private static readonly Color SkyTop = Tokens.Hex("#050913");
    private static readonly Color SkyHorizon = Tokens.Hex("#1A2A4D");
    private static readonly Color FarCity = Tokens.Hex("#14203B");
    private static readonly Color NearCity = Tokens.Hex("#0B1428");
    private static readonly Color NearEdge = Tokens.Hex("#24365F");
    private static readonly Color Ground = Tokens.Hex("#060B16");
    private static readonly Color Gold = Tokens.Hex("#E0B341");
    private static readonly Color Lamp = Tokens.Hex("#F2C46B");
    private static readonly Color Moon = Tokens.Hex("#F3E7C6");
    private Bitmap? _scene;

    public HeroPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.UserPaint, true);
        BackColor = SkyTop;
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        Reset();
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        Reset();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _scene?.Dispose();
            _scene = null;
        }

        base.Dispose(disposing);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        if (Width <= 0 || Height <= 0)
        {
            return;
        }

        _scene ??= Render(ClientSize);
        e.Graphics.DrawImageUnscaled(_scene, 0, 0);
    }

    private void Reset()
    {
        _scene?.Dispose();
        _scene = null;
        Invalidate();
    }

    private Bitmap Render(Size size)
    {
        var bitmap = new Bitmap(size.Width, size.Height);
        using var g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var rnd = new Seeded(2025);
        var w = size.Width;
        var h = size.Height;
        var horizon = (int)(h * 0.64f);

        DrawSky(g, w, h, horizon, rnd);
        DrawCity(g, w, horizon, rnd, far: true);
        DrawCity(g, w, horizon, rnd, far: false);
        DrawHouses(g, w, h, horizon, rnd);

        // Darken the bottom so the wordmark stays readable.
        using var fade = new LinearGradientBrush(new Rectangle(0, 0, w, h + 1), Color.Transparent, Color.FromArgb(225, 5, 9, 19), 90f)
        {
            Blend = new Blend { Positions = [0f, 0.66f, 0.8f, 1f], Factors = [0f, 0f, 0.75f, 1f] },
        };
        g.FillRectangle(fade, 0, 0, w, h);
        return bitmap;
    }

    private void DrawSky(Graphics g, int w, int h, int horizon, Seeded rnd)
    {
        using (var sky = new LinearGradientBrush(new Rectangle(0, 0, w, horizon + 1), SkyTop, SkyHorizon, 90f))
        {
            g.FillRectangle(sky, 0, 0, w, horizon + 1);
        }

        // Warm city glow along the horizon.
        using (var path = new GraphicsPath())
        {
            path.AddEllipse(-w * 0.2f, horizon - (h * 0.22f), w * 1.4f, h * 0.44f);
            using var glow = new PathGradientBrush(path)
            {
                CenterColor = Color.FromArgb(46, Gold),
                SurroundColors = [Color.FromArgb(0, Gold)],
            };
            g.FillPath(glow, path);
        }

        using (var ground = new SolidBrush(Ground))
        {
            g.FillRectangle(ground, 0, horizon, w, h - horizon);
        }

        using (var star = new SolidBrush(Color.White))
        {
            var count = Math.Clamp(w * horizon / 9000, 40, 140);
            for (var i = 0; i < count; i++)
            {
                var x = rnd.Next() * w;
                var y = rnd.Next() * horizon * 0.72f;
                var d = this.Sf(rnd.Next() < 0.88f ? 1.4f : 2.2f);
                star.Color = Color.FromArgb(rnd.Range(40, 170), 232, 238, 249);
                g.FillEllipse(star, x, y, d, d);
            }
        }

        var moonX = w * 0.84f;
        var moonY = h * 0.11f;
        var radius = this.Sf(18);
        using (var haloPath = new GraphicsPath())
        {
            var r = radius * 6;
            haloPath.AddEllipse(moonX - r, moonY - r, r * 2, r * 2);
            using var halo = new PathGradientBrush(haloPath)
            {
                CenterColor = Color.FromArgb(48, Moon),
                SurroundColors = [Color.FromArgb(0, Moon)],
                FocusScales = new PointF(0.08f, 0.08f),
            };
            g.FillPath(halo, haloPath);
        }

        using var moon = new SolidBrush(Color.FromArgb(235, Moon));
        g.FillEllipse(moon, moonX - radius, moonY - radius, radius * 2, radius * 2);
    }

    private void DrawCity(Graphics g, int w, int horizon, Seeded rnd, bool far)
    {
        using var body = new SolidBrush(far ? FarCity : NearCity);
        using var edge = new Pen(NearEdge, this.Sf(1));
        using var window = new SolidBrush(Lamp);
        var maxHeight = (int)(horizon * 0.62f);
        var x = -this.S(far ? 8 : 24);
        while (x < w)
        {
            var bw = this.S(far ? rnd.Range(30, 64) : rnd.Range(48, 100));
            var bh = far ? this.S(rnd.Range(70, 190)) : this.S(rnd.Range(100, 290));
            var tower = !far && rnd.Next() < 0.16f && (x + bw < w * 0.7f || x > w * 0.98f);
            if (tower)
            {
                bh = this.S(rnd.Range(300, 400));
            }

            bh = Math.Min(bh, maxHeight);
            var top = horizon - bh;
            g.FillRectangle(body, x, top, bw, bh + 1);
            if (!far)
            {
                g.DrawLine(edge, x, top, x + bw - 1, top);
                if (tower)
                {
                    // Antenna with a warning light, like the tallest tower in the 2025 art.
                    var mid = x + (bw / 2f);
                    var tip = top - this.S(46);
                    g.DrawLine(edge, mid, top, mid, tip);
                    var d = this.Sf(4);
                    using var light = new SolidBrush(Color.FromArgb(220, Gold));
                    g.FillEllipse(light, mid - (d / 2), tip - (d / 2), d, d);
                }
            }

            DrawWindows(g, window, new Rectangle(x, top, bw, bh), rnd, far);
            x += bw + this.S(far ? rnd.Range(0, 8) : rnd.Range(8, 28));
        }
    }

    private void DrawWindows(Graphics g, SolidBrush brush, Rectangle building, Seeded rnd, bool far)
    {
        var size = new Size(this.S(2), this.S(far ? 2 : 3));
        var step = new Size(this.S(far ? 6 : 7), this.S(far ? 8 : 10));
        var pad = this.S(far ? 4 : 6);
        var lit = far ? 0.12f : 0.3f;
        for (var y = building.Top + pad; y < building.Bottom - pad; y += step.Height)
        {
            for (var x = building.Left + pad; x + size.Width < building.Right - pad + 1; x += step.Width)
            {
                if (rnd.Next() < lit)
                {
                    brush.Color = Color.FromArgb(far ? rnd.Range(30, 80) : rnd.Range(60, 200), Lamp);
                    g.FillRectangle(brush, x, y, size.Width, size.Height);
                }
            }
        }
    }

    private void DrawHouses(Graphics g, int w, int h, int horizon, Seeded rnd)
    {
        using var body = new SolidBrush(Ground);
        using var roofLine = new Pen(Color.FromArgb(90, Gold), this.Sf(1.5f)) { LineJoin = LineJoin.Round };
        using var frame = new Pen(Color.FromArgb(40, Gold), this.Sf(1));
        using var glass = new SolidBrush(Lamp);
        using var bar = new Pen(Ground, this.Sf(2));
        var x = -this.S(50);
        while (x < w)
        {
            var hw = this.S(rnd.Range(130, 190));
            var wallTop = horizon + this.S(rnd.Range(30, 70));
            var peak = wallTop - this.S(rnd.Range(55, 80));
            var eave = this.S(10);
            Point[] outline =
            [
                new(x, h + 2), new(x, wallTop), new(x - eave, wallTop), new(x + (hw / 2), peak),
                new(x + hw + eave, wallTop), new(x + hw, wallTop), new(x + hw, h + 2),
            ];
            g.FillPolygon(body, outline);
            g.DrawLines(roofLine, [outline[2], outline[3], outline[4]]);

            // Lit windows only on the right half; on the left the wordmark sits over the houses.
            var canLight = x + (hw / 2) > w * 0.55f;
            for (var floor = 0; floor < 2; floor++)
            {
                var wy = wallTop + this.S(22) + (floor * this.S(70));
                foreach (var cx in new[] { x + (hw * 0.28f), x + (hw * 0.72f) })
                {
                    DrawHouseWindow(g, new RectangleF(cx - this.S(13), wy, this.S(26), this.S(34)), rnd, canLight, glass, bar, frame);
                }
            }

            DrawHouseWindow(g, new RectangleF(x + (hw / 2f) - this.S(7), peak + this.S(26), this.S(14), this.S(18)), rnd, true, glass, bar, frame);
            x += hw + this.S(rnd.Range(-24, 16));
        }
    }

    private void DrawHouseWindow(Graphics g, RectangleF r, Seeded rnd, bool canLight, SolidBrush glass, Pen bar, Pen frame)
    {
        if (rnd.Next() < 0.45f && canLight)
        {
            glass.Color = Color.FromArgb(rnd.Range(140, 210), Lamp);
            g.FillRectangle(glass, r);
            g.DrawLine(bar, r.Left + (r.Width / 2), r.Top, r.Left + (r.Width / 2), r.Bottom);
            if (r.Height > this.S(24))
            {
                g.DrawLine(bar, r.Left, r.Top + (r.Height / 2), r.Right, r.Top + (r.Height / 2));
            }
        }
        else
        {
            g.DrawRectangle(frame, r.X, r.Y, r.Width, r.Height);
        }
    }

    /// <summary>A tiny fixed-seed generator, so the scene is identical on every launch.</summary>
    private sealed class Seeded(uint seed)
    {
        private uint _state = seed;

        public float Next()
        {
            _state = (_state * 1664525u) + 1013904223u;
            return (_state >> 8) / 16777216f;
        }

        public int Range(int min, int max) => min + (int)(Next() * (max - min));
    }
}
