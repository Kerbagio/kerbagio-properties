using System.ComponentModel;
using Kerbagio.App.Theme;

namespace Kerbagio.App.Controls;

public enum ButtonVariant
{
    Primary,
    Secondary,
    Ghost,
    Danger,
    Accent,
}

/// <summary>Rounded button with hover, pressed, focus and busy states. Works as a form's AcceptButton.</summary>
[DefaultEvent(nameof(Click))]
public class KButton : Control, IButtonControl
{
    private ButtonVariant _variant = ButtonVariant.Primary;
    private string _glyph = "";
    private bool _hover;
    private bool _pressed;
    private bool _busy;
    private string _busyText = "Please wait…";
    private bool _isDefault;

    public KButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable |
                 ControlStyles.StandardClick, true);
        BackColor = Color.Transparent;
        Font = Fonts.BodyStrong;
        Size = this.S(new Size(120, 40));
        Cursor = Cursors.Hand;
        TabStop = true;
        AccessibleRole = AccessibleRole.PushButton;
    }

    [DefaultValue(ButtonVariant.Primary)]
    public ButtonVariant Variant
    {
        get => _variant;
        set
        {
            _variant = value;
            Invalidate();
        }
    }

    /// <summary>Optional Segoe Fluent Icons glyph shown before the text.</summary>
    [DefaultValue("")]
    public string Glyph
    {
        get => _glyph;
        set
        {
            _glyph = value ?? "";
            AdjustSize();
            Invalidate();
        }
    }

    [DefaultValue(8)]
    public int CornerRadius { get; set; } = 8;

    [DefaultValue("Please wait…")]
    public string BusyText
    {
        get => _busyText;
        set => _busyText = value ?? "";
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsBusy
    {
        get => _busy;
        set
        {
            _busy = value;
            Cursor = value ? Cursors.WaitCursor : Cursors.Hand;
            Invalidate();
        }
    }

    [DefaultValue(DialogResult.None)]
    public DialogResult DialogResult { get; set; }

    [Browsable(true)]
    [EditorBrowsable(EditorBrowsableState.Always)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public override bool AutoSize
    {
        get => base.AutoSize;
        set
        {
            base.AutoSize = value;
            AdjustSize();
        }
    }

    public void NotifyDefault(bool value)
    {
        _isDefault = value;
        Invalidate();
    }

    public void PerformClick()
    {
        if (CanSelect && !_busy)
        {
            OnClick(EventArgs.Empty);
        }
    }

    protected override void OnClick(EventArgs e)
    {
        if (_busy)
        {
            return;
        }

        if (DialogResult != DialogResult.None && FindForm() is { } form)
        {
            form.DialogResult = DialogResult;
        }

        base.OnClick(e);
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        var text = KText.Measure(Text, Font);
        var w = text.Width + this.S(32);
        if (_glyph.Length > 0)
        {
            w += this.S(24);
        }

        return new Size(Math.Max(w, this.S(40)), this.S(40));
    }

    /// <summary>
    /// An auto-sized button is always exactly its preferred size, so designer sizes and DPI
    /// auto-scaling can't stretch it a second time.
    /// </summary>
    protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
    {
        if (AutoSize)
        {
            var preferred = GetPreferredSize(Size.Empty);
            (width, height) = (preferred.Width, preferred.Height);
        }

        base.SetBoundsCore(x, y, width, height, specified);
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        AccessibleName = Text;
        AdjustSize();
        Invalidate();
    }

    private void AdjustSize()
    {
        if (AutoSize)
        {
            Size = GetPreferredSize(Size.Empty);
        }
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
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _pressed = true;
            Focus();
            Invalidate();
        }

        base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        _pressed = false;
        Invalidate();
        base.OnMouseUp(e);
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

    protected override void OnEnabledChanged(EventArgs e)
    {
        Invalidate();
        base.OnEnabledChanged(e);
    }

    protected override bool IsInputKey(Keys keyData) => keyData is Keys.Enter or Keys.Space || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        if (e.KeyCode is Keys.Enter or Keys.Space)
        {
            PerformClick();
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

        var (fill, text, border) = _variant switch
        {
            ButtonVariant.Primary => (_pressed ? p.PrimaryPressed : _hover ? p.PrimaryHover : p.Primary, p.OnPrimary, Color.Empty),
            ButtonVariant.Accent => (_pressed ? AppTheme.Mix(p.Accent, Color.Black, 0.15) : _hover ? AppTheme.Mix(p.Accent, Color.Black, 0.08) : p.Accent,
                p.IsDark ? p.Background : Color.White, Color.Empty),
            ButtonVariant.Danger => (_pressed ? AppTheme.Mix(p.Danger, Color.Black, 0.15) : _hover ? AppTheme.Mix(p.Danger, Color.Black, 0.08) : p.Danger,
                p.IsDark ? p.Background : Color.White, Color.Empty),
            ButtonVariant.Secondary => (_pressed ? AppTheme.Mix(p.Hover, p.Border, 0.5) : _hover ? p.Hover : p.Surface, p.Text, p.Border),
            _ => (_pressed ? AppTheme.Mix(p.Hover, p.Border, 0.5) : _hover ? p.Hover : Color.Transparent, p.Text, Color.Empty),
        };

        if (!Enabled || _busy)
        {
            fill = fill == Color.Transparent ? fill : AppTheme.Mix(fill, p.Background, 0.45);
            text = AppTheme.Mix(text, fill == Color.Transparent ? p.Background : fill, 0.35);
        }

        var rect = new RectangleF(1.5f, 1.5f, Width - 3f, Height - 3f);
        using (var path = AppTheme.RoundRect(rect, this.Sf(CornerRadius)))
        {
            if (fill != Color.Transparent)
            {
                using var b = new SolidBrush(fill);
                g.FillPath(b, path);
            }

            if (border != Color.Empty)
            {
                using var pen = new Pen(_hover ? AppTheme.Mix(border, p.Text, 0.25) : border);
                g.DrawPath(pen, path);
            }
        }

        // Visible keyboard focus ring (2px, gold), never removed.
        if (Focused && ShowFocusCues || _isDefault && Focused)
        {
            using var ring = AppTheme.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), this.Sf(CornerRadius + 1));
            using var pen = new Pen(p.Focus, this.Sf(2f));
            g.DrawPath(pen, ring);
        }

        var label = _busy ? _busyText : Text;
        var textSize = KText.Measure(g, label, Font, Size.Empty, TextFormatFlags.NoPadding);
        var glyphWidth = _glyph.Length > 0 && !_busy ? this.S(24) : 0;
        if (label.Length == 0)
        {
            glyphWidth = _glyph.Length > 0 ? this.S(16) : 0;
        }

        var total = textSize.Width + glyphWidth;
        var x = (Width - total) / 2;
        if (glyphWidth > 0)
        {
            using var icon = Fonts.Icon(11f);
            KText.Draw(g, _glyph, icon, new Rectangle(x, 0, this.S(16), Height), text,
                TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
        }

        KText.Draw(g, label, Font, new Rectangle(x + glyphWidth, 0, textSize.Width + 2, Height), text,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
    }
}
