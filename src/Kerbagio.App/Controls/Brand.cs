using System.ComponentModel;
using Kerbagio.App.Theme;

namespace Kerbagio.App.Controls;

/// <summary>The Kerbagio wordmark in Cinzel, as on the 2025 start screen.</summary>
public class BrandMark : Control
{
    private bool _large;

    public BrandMark()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = new Size(220, 64);
        AccessibleName = "Kerbagio Properties";
        AccessibleRole = AccessibleRole.StaticText;
    }

    /// <summary>Large version with the tagline (start screen).</summary>
    [DefaultValue(false)]
    public bool Large
    {
        get => _large;
        set
        {
            _large = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        var g = e.Graphics;
        AppTheme.HighQuality(g);
        var gold = AppTheme.Current.SidebarAccent;
        using var brand = Fonts.Brand(_large ? 40f : 19f);
        using var goldBrush = new SolidBrush(gold);
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.DrawString("KERBAGIO", brand, goldBrush, 0, 0);
        var h = g.MeasureString("KERBAGIO", brand).Height;

        using var small = new Font("Segoe UI Semibold", _large ? 12f : 8f);
        using var light = new SolidBrush(Color.FromArgb(220, 230, 236, 245));
        DrawSpaced(g, "PROPERTIES", small, light, this.Sf(_large ? 6 : 3), h - this.Sf(_large ? 10 : 6), this.Sf(_large ? 5f : 3.2f));

        if (_large)
        {
            using var tag = new Font("Segoe UI", 13f);
            using var muted = new SolidBrush(Color.FromArgb(200, 214, 222, 235));
            g.DrawString("Real Estate You Can Trust", tag, muted, this.Sf(4), h + this.Sf(26));
        }
    }

    private static void DrawSpaced(Graphics g, string text, Font font, Brush brush, float x, float y, float spacing)
    {
        foreach (var ch in text)
        {
            var s = ch.ToString();
            g.DrawString(s, font, brush, x, y);
            x += g.MeasureString(s, font, PointF.Empty, StringFormat.GenericTypographic).Width + spacing;
        }
    }
}

/// <summary>Initials avatar with the signed-in user's name and role.</summary>
public class UserChip : Control
{
    private string _name = "User";
    private string _role = "Member";

    public UserChip()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw, true);
        Height = 60;
    }

    public void SetUser(string name, string role)
    {
        _name = name;
        _role = role;
        AccessibleName = $"Signed in as {name}, {role}";
        Invalidate();
    }

    public static string Initials(string name)
    {
        var parts = (name ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length switch
        {
            0 => "?",
            1 => parts[0][..Math.Min(2, parts[0].Length)].ToUpperInvariant(),
            _ => string.Concat(parts[0][0], parts[^1][0]).ToUpperInvariant(),
        };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        var g = e.Graphics;
        var p = AppTheme.Current;
        g.Clear(p.Sidebar);
        AppTheme.HighQuality(g);
        var d = this.S(36);
        var circle = new Rectangle(this.S(20), (Height - d) / 2, d, d);
        using (var b = new SolidBrush(p.SidebarAccent))
        {
            g.FillEllipse(b, circle);
        }

        KText.Draw(g, Initials(_name), Fonts.CaptionStrong, circle, Tokens.Hex("#1A1405"),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        // Name and role stacked, centered on the avatar, sized from the fonts so they never overlap.
        var x = circle.Right + this.S(10);
        var nameHeight = Fonts.BodyStrong.Height;
        var roleHeight = Fonts.Caption.Height;
        var top = circle.Y + ((d - nameHeight - roleHeight) / 2);
        KText.Draw(g, _name, Fonts.BodyStrong, new Rectangle(x, top, Width - x - this.S(12), nameHeight), Color.White,
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        KText.Draw(g, _role, Fonts.Caption, new Rectangle(x, top + nameHeight, Width - x - this.S(12), roleHeight), p.SidebarText,
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
    }
}

public enum ToastKind
{
    Success,
    Info,
    Error,
}

/// <summary>Short confirmation that appears bottom-right and fades after a few seconds.</summary>
public class KToast : Control
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 4500 };
    private ToastKind _kind;

    public KToast()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw, true);
        Visible = false;
        Height = this.S(52);
        AccessibleRole = AccessibleRole.Alert;
        Action = new KButton { Variant = ButtonVariant.Ghost, AutoSize = true, Visible = false };
        Action.Height = Action.S(36);
        Action.Click += (_, _) => Hide();
        Controls.Add(Action);
        _timer.Tick += (_, _) => Hide();
    }

    [Browsable(false)]
    public KButton Action { get; }

    public void Show(string message, ToastKind kind, string? actionText = null, Action? action = null)
    {
        _kind = kind;
        Text = message;
        AccessibleName = message;
        Action.Visible = actionText is not null;
        if (actionText is not null)
        {
            Action.Text = actionText;
            Action.Tag = action;
        }

        var width = KText.Measure(message, Fonts.BodyStrong).Width + this.S(72) + (Action.Visible ? Action.Width + this.S(12) : 0);
        Width = Math.Min(Math.Max(width, this.S(280)), this.S(640));
        Action.Location = new Point(Width - Action.Width - this.S(10), (Height - Action.Height) / 2);
        if (Parent is { } parent)
        {
            Location = new Point(parent.ClientSize.Width - Width - this.S(28), parent.ClientSize.Height - Height - this.S(24));
        }

        Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        Visible = true;
        BringToFront();
        Invalidate();
        _timer.Stop();
        _timer.Interval = kind == ToastKind.Error || action is not null ? 8000 : 4500;
        _timer.Start();
        AccessibilityNotifyClients(AccessibleEvents.NameChange, -1);
    }

    public new void Hide()
    {
        _timer.Stop();
        Visible = false;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        var g = e.Graphics;
        var p = AppTheme.Current;
        g.Clear(Parent?.BackColor ?? p.Background);
        AppTheme.HighQuality(g);
        var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using var path = AppTheme.RoundRect(r, this.Sf(10));
        using (var b = new SolidBrush(p.IsDark ? p.SurfaceAlt : Tokens.Hex("#0F172A")))
        {
            g.FillPath(b, path);
        }

        var (glyph, color) = _kind switch
        {
            ToastKind.Error => (Glyphs.Error, Tokens.Hex("#F87171")),
            ToastKind.Info => (Glyphs.Info, Tokens.Hex("#93AAF7")),
            _ => (Glyphs.Success, Tokens.Hex("#4ADE80")),
        };
        using (var icon = Fonts.Icon(13f))
        {
            KText.Draw(g, glyph, icon, new Rectangle(this.S(16), 0, this.S(24), Height), color, TextFormatFlags.VerticalCenter);
        }

        var textWidth = Width - this.S(56) - (Action.Visible ? Action.Width + this.S(12) : 0);
        KText.Draw(g, Text, Fonts.BodyStrong, new Rectangle(this.S(48), 0, textWidth, Height), Color.White,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Dispose();
        }

        base.Dispose(disposing);
    }
}
