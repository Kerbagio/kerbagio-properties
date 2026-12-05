using System.ComponentModel;
using Kerbagio.App.Theme;

namespace Kerbagio.App.Controls;

public enum TextStyle
{
    Body,
    BodyStrong,
    Muted,
    Caption,
    Subtitle,
    Title,
    Display,
    Price,
    Accent,
    Error,
}

/// <summary>Label that takes its font and color from the theme.</summary>
public class KLabel : Label
{
    private TextStyle _style = TextStyle.Body;

    public KLabel()
    {
        AutoSize = true;
        UseMnemonic = false;
        BackColor = Color.Transparent;
        ApplyStyle();
    }

    [DefaultValue(TextStyle.Body)]
    public TextStyle TextStyle
    {
        get => _style;
        set
        {
            _style = value;
            ApplyStyle();
        }
    }

    public void ApplyStyle()
    {
        var p = AppTheme.Current;
        (Font, ForeColor) = _style switch
        {
            TextStyle.BodyStrong => (Fonts.BodyStrong, p.Text),
            TextStyle.Muted => (Fonts.Body, p.TextMuted),
            TextStyle.Caption => (Fonts.Caption, p.TextMuted),
            TextStyle.Subtitle => (Fonts.Subtitle, p.Text),
            TextStyle.Title => (Fonts.Title, p.Text),
            TextStyle.Display => (Fonts.Display, p.Text),
            TextStyle.Price => (Fonts.Price, p.Text),
            TextStyle.Accent => (Fonts.BodyStrong, p.Accent),
            TextStyle.Error => (Fonts.Caption, p.Danger),
            _ => (Fonts.Body, p.Text),
        };
    }
}

/// <summary>Rounded surface with a hairline border.</summary>
public class KCard : Panel
{
    private bool _alt;

    public KCard()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        Padding = new Padding(20);
        BackColor = Color.Transparent;
    }

    [DefaultValue(12)]
    public int CornerRadius { get; set; } = 12;

    /// <summary>Use the alternate surface color (for nested panels).</summary>
    [DefaultValue(false)]
    public bool Alternate
    {
        get => _alt;
        set
        {
            _alt = value;
            Invalidate();
        }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color? BorderOverride { get; set; }

    [Browsable(false)]
    public Color Fill => _alt ? AppTheme.Current.SurfaceAlt : AppTheme.Current.Surface;

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        // Paint the parent's background behind the rounded corners.
        var parentColor = Parent is KCard c ? c.Fill : Parent?.BackColor ?? AppTheme.Current.Background;
        if (parentColor == Color.Transparent)
        {
            parentColor = AppTheme.Current.Background;
        }

        e.Graphics.Clear(parentColor);
        AppTheme.HighQuality(e.Graphics);
        using var path = AppTheme.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), this.Sf(CornerRadius));
        using var fill = new SolidBrush(Fill);
        using var pen = new Pen(BorderOverride ?? AppTheme.Current.Border);
        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(pen, path);
    }

    protected override void OnControlAdded(ControlEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnControlAdded(e);
        Recolor(e.Control);
    }

    /// <summary>Standard child containers take the card color so the card looks solid.</summary>
    private void Recolor(Control? c)
    {
        if (c is TableLayoutPanel or FlowLayoutPanel || c?.GetType() == typeof(Panel))
        {
            c.BackColor = Fill;
            foreach (Control child in c.Controls)
            {
                Recolor(child);
            }
        }
    }
}

public enum BadgeKind
{
    Neutral,
    Info,
    Success,
    Warning,
    Danger,
    Accent,
}

/// <summary>Small pill with text, e.g. a listing's status. Always text, never color alone.</summary>
public class KBadge : Control
{
    private BadgeKind _kind;

    public KBadge()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent;
        Font = Fonts.CaptionStrong;
        Size = this.S(new Size(80, 24));
    }

    [DefaultValue(BadgeKind.Neutral)]
    public BadgeKind Kind
    {
        get => _kind;
        set
        {
            _kind = value;
            Invalidate();
        }
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        FitText();
        Invalidate();
    }

    /// <summary>DPI auto-scaling stretches the text-fitted width a second time; fit it again afterwards.</summary>
    protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
    {
        base.ScaleControl(factor, specified);
        FitText();
    }

    private void FitText()
    {
        if (string.IsNullOrEmpty(Text))
        {
            return;
        }

        var width = KText.Measure(Text, Font).Width + this.S(20);
        if (width != Width)
        {
            var pinRight = (Anchor & (AnchorStyles.Left | AnchorStyles.Right)) == AnchorStyles.Right;
            SetBounds(pinRight ? Right - width : Left, Top, width, Height);
        }
    }

    public static (Color Fill, Color Text) Colors(BadgeKind kind)
    {
        var p = AppTheme.Current;
        return kind switch
        {
            BadgeKind.Info => (p.InfoSoft, p.IsDark ? p.Primary : p.Primary),
            BadgeKind.Success => (p.SuccessSoft, p.Success),
            BadgeKind.Warning => (p.WarningSoft, p.Warning),
            BadgeKind.Danger => (p.DangerSoft, p.Danger),
            BadgeKind.Accent => (p.AccentSoft, p.Accent),
            _ => (p.SurfaceAlt, p.TextMuted),
        };
    }

    public static void Draw(Graphics g, RectangleF r, string text, BadgeKind kind, Font font)
    {
        ArgumentNullException.ThrowIfNull(g);
        var (fill, color) = Colors(kind);
        using var path = AppTheme.RoundRect(r, r.Height / 2);
        using var b = new SolidBrush(fill);
        g.FillPath(b, path);
        KText.Draw(g, text, font, Rectangle.Round(r), color,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }

    public static float Measure(Control owner, string text, Font font) => KText.Measure(text, font).Width + owner.Sf(20);

    protected override void OnPaint(PaintEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        AppTheme.HighQuality(e.Graphics);
        Draw(e.Graphics, new RectangleF(0, 0, Width - 1, Height - 1), Text, _kind, Font);
    }
}

/// <summary>Headline number with a label (dashboard).</summary>
public class KStatTile : KCard
{
    private string _label = "Label";
    private string _value = "0";
    private string _caption = "";
    private string _glyph = "";

    public KStatTile()
    {
        Size = new Size(220, 112);
        Padding = new Padding(18, 16, 18, 16);
    }

    [DefaultValue("Label")]
    public string Label
    {
        get => _label;
        set
        {
            _label = value;
            Invalidate();
        }
    }

    [DefaultValue("0")]
    public string Value
    {
        get => _value;
        set
        {
            _value = value;
            AccessibleName = $"{_label}: {value}";
            Invalidate();
        }
    }

    [DefaultValue("")]
    public string Caption
    {
        get => _caption;
        set
        {
            _caption = value;
            Invalidate();
        }
    }

    [DefaultValue("")]
    public string Glyph
    {
        get => _glyph;
        set
        {
            _glyph = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnPaint(e);
        var g = e.Graphics;
        var p = AppTheme.Current;
        var x = Padding.Left;
        var y = Padding.Top;
        if (_glyph.Length > 0)
        {
            var size = this.Sf(32);
            var chip = new RectangleF(Width - Padding.Right - size, y, size, size);
            using var path = AppTheme.RoundRect(chip, this.Sf(8));
            using var fill = new SolidBrush(p.AccentSoft);
            g.FillPath(fill, path);
            using var icon = Fonts.Icon(12f);
            KText.Draw(g, _glyph, icon, Rectangle.Round(chip), p.Accent,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // Stacked from the font heights: label, big number, caption pinned to the bottom.
        KText.Draw(g, _label, Fonts.BodyStrong, new Point(x, y), p.TextMuted, TextFormatFlags.NoPadding);
        var captionTop = Height - Padding.Bottom - Fonts.Caption.Height;
        var valueTop = y + Fonts.BodyStrong.Height + ((captionTop - y - Fonts.BodyStrong.Height - Fonts.Display.Height) / 2);
        KText.Draw(g, _value, Fonts.Display, new Point(x, valueTop), p.Text, TextFormatFlags.NoPadding);
        if (_caption.Length > 0)
        {
            KText.Draw(g, _caption, Fonts.Caption, new Point(x, captionTop), p.TextMuted, TextFormatFlags.NoPadding);
        }
    }
}

/// <summary>Sidebar navigation item with a gold indicator when selected.</summary>
public class KNavButton : Control
{
    private bool _selected;
    private bool _hover;
    private string _glyph = "";
    private int _count;

    public KNavButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.StandardClick, true);
        Height = 44;
        Font = Fonts.Body;
        Cursor = Cursors.Hand;
        TabStop = true;
        AccessibleRole = AccessibleRole.PageTab;
    }

    [DefaultValue("")]
    public string Glyph
    {
        get => _glyph;
        set
        {
            _glyph = value;
            Invalidate();
        }
    }

    [DefaultValue(false)]
    public bool Selected
    {
        get => _selected;
        set
        {
            _selected = value;
            Invalidate();
        }
    }

    /// <summary>Number shown on the right (unread messages, pending approvals). 0 hides it.</summary>
    [DefaultValue(0)]
    public int Count
    {
        get => _count;
        set
        {
            _count = value;
            AccessibleDescription = value > 0 ? value.ToString(Fmt.Us) : null;
            Invalidate();
        }
    }

    protected override void OnTextChanged(EventArgs e)
    {
        AccessibleName = Text;
        base.OnTextChanged(e);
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
        Invalidate();
        base.OnMouseLeave(e);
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

    protected override bool IsInputKey(Keys keyData) => keyData is Keys.Enter or Keys.Space || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        if (e.KeyCode is Keys.Enter or Keys.Space)
        {
            OnClick(EventArgs.Empty);
            e.Handled = true;
        }

        base.OnKeyDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        var g = e.Graphics;
        AppTheme.HighQuality(g);
        var p = AppTheme.Current;
        g.Clear(p.Sidebar);

        var r = new RectangleF(this.Sf(8), this.Sf(2), Width - this.Sf(16), Height - this.Sf(4));
        var radius = this.Sf(8);
        if (_selected || _hover)
        {
            using var path = AppTheme.RoundRect(r, radius);
            using var b = new SolidBrush(_selected ? p.SidebarActive : AppTheme.Mix(p.Sidebar, p.SidebarActive, 0.6));
            g.FillPath(b, path);
        }

        if (_selected)
        {
            using var bar = AppTheme.RoundRect(new RectangleF(this.Sf(8), this.Sf(12), this.Sf(3), Height - this.Sf(24)), this.Sf(1.5f));
            using var gold = new SolidBrush(p.SidebarAccent);
            g.FillPath(gold, bar);
        }

        if (Focused && ShowFocusCues)
        {
            using var ring = AppTheme.RoundRect(r, radius);
            using var pen = new Pen(p.SidebarAccent, this.Sf(2f));
            g.DrawPath(pen, ring);
        }

        var color = _selected ? Color.White : p.SidebarText;
        using (var icon = Fonts.Icon(12f))
        {
            KText.Draw(g, _glyph, icon, new Rectangle(this.S(22), 0, this.S(24), Height), _selected ? p.SidebarAccent : color,
                TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        }

        KText.Draw(g, Text, _selected ? Fonts.BodyStrong : Fonts.Body, new Rectangle(this.S(54), 0, Width - this.S(100), Height), color,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

        if (_count > 0)
        {
            var text = _count > 99 ? "99+" : _count.ToString(Fmt.Us);
            var w = Math.Max(this.S(22), KText.Measure(text, Fonts.CaptionStrong).Width + this.S(10));
            var ph = this.S(20);
            var pill = new RectangleF(Width - this.S(18) - w, (Height - ph) / 2f, w, ph);
            using var path = AppTheme.RoundRect(pill, ph / 2f);
            using var b = new SolidBrush(p.SidebarAccent);
            g.FillPath(b, path);
            KText.Draw(g, text, Fonts.CaptionStrong, Rectangle.Round(pill), Tokens.Hex("#1A1405"),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}

/// <summary>Row of mutually exclusive choices (e.g. Pending / Published / All).</summary>
public class KSegmented : Control
{
    private string[] _items = ["One", "Two"];
    private int _selected;
    private int _hover = -1;

    public KSegmented()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = this.S(new Size(320, 36));
        Font = Fonts.BodyStrong;
        TabStop = true;
        AccessibleRole = AccessibleRole.PageTabList;
    }

    public event EventHandler? SelectedIndexChanged;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<string> Items
    {
        get => _items;
        set
        {
            _items = [.. value];
            _selected = Math.Clamp(_selected, 0, Math.Max(0, _items.Length - 1));
            Invalidate();
        }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int SelectedIndex
    {
        get => _selected;
        set
        {
            if (value == _selected || value < 0 || value >= _items.Length)
            {
                return;
            }

            _selected = value;
            AccessibleName = _items[value];
            Invalidate();
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private float Inset => this.Sf(4);

    private float SegmentWidth => (Width - (2 * Inset)) / Math.Max(1, _items.Length);

    protected override void OnMouseMove(MouseEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        var h = (int)((e.X - Inset) / SegmentWidth);
        if (h != _hover)
        {
            _hover = h;
            Invalidate();
        }

        Cursor = Cursors.Hand;
        base.OnMouseMove(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = -1;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        Focus();
        SelectedIndex = Math.Clamp((int)((e.X - Inset) / SegmentWidth), 0, _items.Length - 1);
        base.OnMouseDown(e);
    }

    protected override bool IsInputKey(Keys keyData) => keyData is Keys.Left or Keys.Right || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        if (e.KeyCode == Keys.Left)
        {
            SelectedIndex = Math.Max(0, _selected - 1);
        }
        else if (e.KeyCode == Keys.Right)
        {
            SelectedIndex = Math.Min(_items.Length - 1, _selected + 1);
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
        AppTheme.HighQuality(g);
        var p = AppTheme.Current;
        using (var track = AppTheme.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), this.Sf(9)))
        using (var b = new SolidBrush(p.SurfaceAlt))
        {
            g.FillPath(b, track);
        }

        var w = SegmentWidth;
        for (var i = 0; i < _items.Length; i++)
        {
            var r = new RectangleF(Inset + (i * w), Inset, w, Height - (2 * Inset));
            if (i == _selected || i == _hover)
            {
                using var path = AppTheme.RoundRect(r, this.Sf(7));
                using var b = new SolidBrush(i == _selected ? p.Surface : p.Hover);
                g.FillPath(b, path);
                if (i == _selected)
                {
                    using var pen = new Pen(p.Border);
                    g.DrawPath(pen, path);
                }
            }

            if (i == _selected && Focused && ShowFocusCues)
            {
                using var ring = AppTheme.RoundRect(r, this.Sf(7));
                using var pen = new Pen(p.Focus, this.Sf(2f));
                g.DrawPath(pen, ring);
            }

            KText.Draw(g, _items[i], i == _selected ? Fonts.BodyStrong : Fonts.Body, Rectangle.Round(r),
                i == _selected ? p.Text : p.TextMuted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}

/// <summary>Message shown when a list has nothing in it, with an optional action.</summary>
public class KEmptyState : Control
{
    private string _glyph = Glyphs.Info;
    private string _detail = "";

    public KEmptyState()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        // Create the button first: setting Size below triggers a layout that positions it.
        Action = new KButton { Variant = ButtonVariant.Secondary, AutoSize = true, Visible = false };
        Controls.Add(Action);
        Size = this.S(new Size(400, 220));
    }

    [Browsable(false)]
    public KButton Action { get; }

    [DefaultValue("")]
    public string Glyph
    {
        get => _glyph;
        set
        {
            _glyph = value;
            Invalidate();
        }
    }

    [DefaultValue("")]
    public string Detail
    {
        get => _detail;
        set
        {
            _detail = value;
            Invalidate();
        }
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        Action.Location = new Point((Width - Action.Width) / 2, (Height / 2) + this.S(56));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        var g = e.Graphics;
        AppTheme.HighQuality(g);
        var p = AppTheme.Current;
        var cx = Width / 2f;
        var top = (int)((Height / 2f) - this.Sf(92));
        var d = this.S(56);
        using (var circle = new SolidBrush(p.AccentSoft))
        {
            g.FillEllipse(circle, cx - (d / 2f), top, d, d);
        }

        using (var icon = Fonts.Icon(18f))
        {
            KText.Draw(g, _glyph, icon, new Rectangle((int)cx - (d / 2), top, d, d), p.Accent,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        KText.Draw(g, Text, Fonts.Subtitle, new Rectangle(0, top + this.S(68), Width, this.S(28)), p.Text,
            TextFormatFlags.HorizontalCenter);
        KText.Draw(g, _detail, Fonts.Body, new Rectangle(this.S(24), top + this.S(98), Width - this.S(48), this.S(48)), p.TextMuted,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak);
    }
}
