using System.ComponentModel;
using Kerbagio.App.Theme;
using Kerbagio.Core.Models;

namespace Kerbagio.App.Controls;

/// <summary>A listing in the browse grid: cover photo, status, price, title, location and facts.</summary>
public class PropertyCard : Control
{
    public const int CardWidth = 292;
    public const int CardHeight = 336;
    private const int ImageHeight = 176;

    private Property? _property;
    private bool _hover;
    private bool _favorite;
    private bool _compared;
    private bool _showApproval;
    private HotSpot _hot = HotSpot.None;

    private enum HotSpot
    {
        None,
        Card,
        Favorite,
        Compare,
    }

    public PropertyCard()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
        Size = this.S(new Size(CardWidth, CardHeight));
        Margin = this.S(new Padding(0, 0, 20, 20));
        TabStop = true;
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.Link;
    }

    public event EventHandler? OpenRequested;
    public event EventHandler? FavoriteToggled;
    public event EventHandler? CompareToggled;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Property? Property
    {
        get => _property;
        set
        {
            _property = value;
            AccessibleName = value is null ? null
                : $"{value.Title}, {value.Location}, {Fmt.Money(value.Price)}, {Fmt.Status(value.Status)}";
            Text = AccessibleName; // the window text is what UI Automation reads for a custom-drawn control
            Invalidate();
        }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsFavorite
    {
        get => _favorite;
        set
        {
            _favorite = value;
            Invalidate();
        }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsCompared
    {
        get => _compared;
        set
        {
            _compared = value;
            Invalidate();
        }
    }

    /// <summary>Show the review state (My listings) instead of the favorite/compare buttons.</summary>
    [DefaultValue(false)]
    public bool ShowApproval
    {
        get => _showApproval;
        set
        {
            _showApproval = value;
            Invalidate();
        }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<string, string>? ResolveImage { get; set; }

    private RectangleF FavoriteRect => new(Width - this.Sf(50), this.Sf(12), this.Sf(38), this.Sf(38));
    private RectangleF CompareRect => new(Width - this.Sf(94), this.Sf(12), this.Sf(38), this.Sf(38));

    private HotSpot HitTest(Point pt)
    {
        if (!_showApproval && FavoriteRect.Contains(pt))
        {
            return HotSpot.Favorite;
        }

        if (!_showApproval && CompareRect.Contains(pt))
        {
            return HotSpot.Compare;
        }

        return ClientRectangle.Contains(pt) ? HotSpot.Card : HotSpot.None;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        var hot = HitTest(e.Location);
        if (hot != _hot)
        {
            _hot = hot;
            Invalidate();
        }

        base.OnMouseMove(e);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        _hot = HotSpot.None;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        switch (HitTest(e.Location))
        {
            case HotSpot.Favorite:
                FavoriteToggled?.Invoke(this, EventArgs.Empty);
                break;
            case HotSpot.Compare:
                CompareToggled?.Invoke(this, EventArgs.Empty);
                break;
            case HotSpot.Card:
                OpenRequested?.Invoke(this, EventArgs.Empty);
                break;
        }

        base.OnMouseClick(e);
    }

    protected override bool IsInputKey(Keys keyData) => keyData == Keys.Enter || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        if (e.KeyCode == Keys.Enter)
        {
            OpenRequested?.Invoke(this, EventArgs.Empty);
        }
        else if (e.KeyCode == Keys.F && !_showApproval)
        {
            FavoriteToggled?.Invoke(this, EventArgs.Empty);
        }

        base.OnKeyDown(e);
    }

    protected override void OnGotFocus(EventArgs e)
    {
        Invalidate();
        base.OnGotFocus(e);
    }

    protected override void OnLostFocus(EventArgs e)
    {
        Invalidate();
        base.OnLostFocus(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        var g = e.Graphics;
        var p = AppTheme.Current;
        g.Clear(Parent?.BackColor ?? p.Background);
        AppTheme.HighQuality(g);
        int S(int v) => this.S(v);
        float F(float v) => this.Sf(v);

        var card = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using var cardPath = AppTheme.RoundRect(card, F(12));
        using (var fill = new SolidBrush(p.Surface))
        {
            g.FillPath(fill, cardPath);
        }

        if (_property is null)
        {
            return;
        }

        // Photo, clipped to the card's rounded top.
        var imageHeight = S(ImageHeight);
        var imageRect = new RectangleF(1, 1, Width - 3, imageHeight);
        var state = g.Save();
        g.SetClip(cardPath);
        g.SetClip(imageRect, System.Drawing.Drawing2D.CombineMode.Intersect);
        var cover = _property.CoverImage is { } name && ResolveImage is not null ? Images.Load(ResolveImage(name), 640) : null;
        if (cover is not null)
        {
            Images.DrawCover(g, cover, imageRect);
        }
        else
        {
            Images.DrawPlaceholder(g, imageRect);
        }

        g.Restore(state);

        // Status badge on the photo.
        var status = Fmt.Status(_property.Status);
        var statusKind = _property.Status switch
        {
            ListingStatus.Sold => BadgeKind.Danger,
            ListingStatus.PriceReduced => BadgeKind.Warning,
            ListingStatus.New => BadgeKind.Accent,
            ListingStatus.ComingSoon => BadgeKind.Info,
            _ => BadgeKind.Success,
        };
        var bw = KBadge.Measure(this, status, Fonts.CaptionStrong);
        using (var shadow = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
        {
            using var sp = AppTheme.RoundRect(new RectangleF(F(12), F(14), bw, F(24)), F(12));
            g.FillPath(shadow, sp);
        }

        DrawSolidBadge(g, new RectangleF(F(12), F(12), bw, F(24)), status, statusKind);

        if (!_showApproval)
        {
            DrawRoundIcon(g, FavoriteRect, _favorite ? Glyphs.HeartFill : Glyphs.Heart,
                _favorite ? p.Danger : p.Text, _hot == HotSpot.Favorite);
            DrawRoundIcon(g, CompareRect, _compared ? Glyphs.Check : Glyphs.Compare,
                _compared ? p.Accent : p.Text, _hot == HotSpot.Compare);
        }

        if (_property.ImageCount > 1)
        {
            var count = $"{Glyphs.Photo}";
            var label = _property.ImageCount.ToString(Fmt.Us);
            var pill = new RectangleF(Width - F(62), imageHeight - F(34), F(50), F(24));
            using var path = AppTheme.RoundRect(pill, F(12));
            using var b = new SolidBrush(Color.FromArgb(170, 10, 16, 32));
            g.FillPath(b, path);
            using var icon = Fonts.Icon(9f);
            KText.Draw(g, count, icon, new Rectangle((int)pill.X + S(8), (int)pill.Y, S(16), S(24)), Color.White,
                TextFormatFlags.VerticalCenter);
            KText.Draw(g, label, Fonts.CaptionStrong, new Rectangle((int)pill.X + S(26), (int)pill.Y, S(22), S(24)),
                Color.White, TextFormatFlags.VerticalCenter);
        }

        // Text block.
        var x = S(16);
        var y = imageHeight + S(12);
        var w = Width - S(32);
        KText.Draw(g, Fmt.Money(_property.Price), Fonts.Price, new Rectangle(x - S(3), y, w, S(28)), p.Text,
            TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        if (_property.SizeM2 > 0)
        {
            var ppm = Fmt.Money(_property.PricePerM2) + "/m²";
            KText.Draw(g, ppm, Fonts.Caption, new Rectangle(x, y + S(6), w, S(20)), p.TextMuted,
                TextFormatFlags.Right);
        }

        KText.Draw(g, _property.Title, Fonts.BodyStrong, new Rectangle(x - S(2), y + S(34), w, S(22)), p.Text,
            TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
        using (var pin = Fonts.Icon(9f))
        {
            KText.Draw(g, Glyphs.Pin, pin, new Rectangle(x - S(2), y + S(58), S(16), S(20)), p.Accent, TextFormatFlags.VerticalCenter);
        }

        KText.Draw(g, _property.Location, Fonts.Body, new Rectangle(x + S(16), y + S(58), w - S(16), S(20)), p.TextMuted,
            TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter);

        using (var divider = new Pen(p.Border))
        {
            g.DrawLine(divider, x, y + S(90), x + w, y + S(90));
        }

        KText.Draw(g, Fmt.Meta(_property.Bedrooms, _property.Bathrooms, _property.SizeM2), Fonts.Body,
            new Rectangle(x - S(2), y + S(98), w, S(26)), p.Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

        if (_showApproval && _property.Approval != ApprovalState.Approved)
        {
            var text = Fmt.Approval(_property.Approval);
            var kind = _property.Approval == ApprovalState.Rejected ? BadgeKind.Danger : BadgeKind.Warning;
            var aw = KBadge.Measure(this, text, Fonts.CaptionStrong);
            KBadge.Draw(g, new RectangleF(Width - F(16) - aw, y + F(99), aw, F(24)), text, kind, Fonts.CaptionStrong);
        }

        // Border: gold on hover or keyboard focus.
        var borderColor = Focused || _hover ? p.Focus : p.Border;
        using var pen = new Pen(borderColor, Focused ? F(2f) : 1f);
        g.DrawPath(pen, cardPath);
    }

    private static void DrawSolidBadge(Graphics g, RectangleF r, string text, BadgeKind kind)
    {
        var p = AppTheme.Current;
        var (fill, color) = kind switch
        {
            BadgeKind.Danger => (Tokens.Hex("#B91C1C"), Color.White),
            BadgeKind.Warning => (Tokens.Hex("#B45309"), Color.White),
            BadgeKind.Accent => (Tokens.Hex("#E0B341"), Tokens.Hex("#1A1405")),
            BadgeKind.Info => (Tokens.Hex("#1E3A8A"), Color.White),
            _ => (Tokens.Hex("#15803D"), Color.White),
        };
        _ = p;
        using var path = AppTheme.RoundRect(r, r.Height / 2);
        using var b = new SolidBrush(fill);
        g.FillPath(b, path);
        KText.Draw(g, text, Fonts.CaptionStrong, Rectangle.Round(r), color,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }

    private static void DrawRoundIcon(Graphics g, RectangleF r, string glyph, Color color, bool hot)
    {
        var p = AppTheme.Current;
        using (var b = new SolidBrush(hot ? p.Hover : p.Surface))
        {
            g.FillEllipse(b, r);
        }

        using var icon = Fonts.Icon(11f);
        KText.Draw(g, glyph, icon, Rectangle.Round(r), color,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}
