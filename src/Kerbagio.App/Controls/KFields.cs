using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Kerbagio.App.Theme;

namespace Kerbagio.App.Controls;

/// <summary>
/// A form field: visible label above, the input in a rounded box, and an error message
/// right under the field (not in a popup, and never only at the top of the form).
/// </summary>
public abstract class KField : UserControl
{
    private readonly Label _label = new() { AutoSize = false, Dock = DockStyle.Top, UseMnemonic = false };
    // AutoEllipsis: a message too long for the field ends in "…" (full text on hover) instead of being cut off.
    private readonly Label _error = new() { AutoSize = false, AutoEllipsis = true, Dock = DockStyle.Bottom, UseMnemonic = false };
    private readonly Box _box;
    private int _boxHeight = 40;
    private bool _focused;

    protected KField(Control input)
    {
        ArgumentNullException.ThrowIfNull(input);
        Input = input;
        _box = new Box(this) { Dock = DockStyle.Fill };
        _box.Controls.Add(input);
        Controls.Add(_box);
        Controls.Add(_label);
        Controls.Add(_error);

        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        input.GotFocus += (_, _) => SetFocused(true);
        input.LostFocus += (_, _) => SetFocused(false);
        _box.Click += (_, _) => input.Focus();
        _label.Click += (_, _) => input.Focus();
        Restyle();
        UpdateHeight();
    }

    protected Control Input { get; }

    [DefaultValue("")]
    [Category("Appearance")]
    public string LabelText
    {
        get => _label.Text;
        set
        {
            _label.Text = value;
            Input.AccessibleName = value;
        }
    }

    /// <summary>Error shown under the field. Null or empty hides it.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? Error
    {
        get => _error.Text.Length == 0 ? null : _error.Text;
        set
        {
            _error.Text = value ?? "";
            Input.AccessibleDescription = value;
            _box.Invalidate();
        }
    }

    [DefaultValue(40)]
    public int BoxHeight
    {
        get => _boxHeight;
        set
        {
            _boxHeight = value;
            UpdateHeight();
        }
    }

    public new void Focus() => Input.Focus();

    public void Restyle()
    {
        var p = AppTheme.Current;
        _label.Font = Fonts.BodyStrong;
        _label.ForeColor = p.Text;
        _label.BackColor = Color.Transparent;
        _error.Font = Fonts.Caption;
        _error.ForeColor = p.Danger;
        _error.BackColor = Color.Transparent;
        _box.BackColor = Color.Transparent;
        Input.BackColor = p.Surface;
        Input.ForeColor = p.Text;
        Input.Font = Fonts.Body;
        _box.Invalidate();
    }

    // Heights come from the fonts and the monitor's DPI, so the label never overlaps the box at 150%.
    private int LabelHeight => Fonts.BodyStrong.Height + this.S(6);

    private int ErrorHeight => Fonts.Caption.Height + this.S(4);

    private int FieldHeight => LabelHeight + this.S(_boxHeight) + ErrorHeight;

    protected void UpdateHeight()
    {
        _label.Height = LabelHeight;
        _error.Height = ErrorHeight;
        Height = FieldHeight;
        PositionInput();
    }

    /// <summary>The height is always computed; designer sizes and auto-scaling only set the width.</summary>
    protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified) =>
        base.SetBoundsCore(x, y, width, FieldHeight, specified);

    protected override void OnLayout(LayoutEventArgs e)
    {
        // Auto-scaling resizes the docked label and error rows; put them back before docking.
        if (_label.Height != LabelHeight)
        {
            _label.Height = LabelHeight;
        }

        if (_error.Height != ErrorHeight)
        {
            _error.Height = ErrorHeight;
        }

        base.OnLayout(e);
        PositionInput();
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        UpdateHeight();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        PositionInput();
    }

    protected virtual void PositionInput()
    {
        var inner = _box.ClientSize;
        var h = Input.Height;
        var pad = this.S(12);
        Input.SetBounds(pad, Math.Max(0, (inner.Height - h) / 2), Math.Max(10, inner.Width - (2 * pad)), h);
    }

    protected void LayoutFill()
    {
        var inner = _box.ClientSize;
        var (padX, padY) = (this.S(12), this.S(8));
        Input.SetBounds(padX, padY, Math.Max(10, inner.Width - (2 * padX)), Math.Max(10, inner.Height - (2 * padY)));
    }

    private void SetFocused(bool focused)
    {
        _focused = focused;
        _box.Invalidate();
    }

    private sealed class Box : Panel
    {
        private readonly KField _owner;

        public Box(KField owner)
        {
            _owner = owner;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            _owner.PositionInput();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var p = AppTheme.Current;
            var parent = FindSurface(_owner.Parent);
            e.Graphics.Clear(parent);
            AppTheme.HighQuality(e.Graphics);
            var r = new RectangleF(1f, 1f, Width - 2.5f, Height - 2.5f);
            using var path = AppTheme.RoundRect(r, this.Sf(8));
            using var fill = new SolidBrush(_owner.Enabled ? p.Surface : p.SurfaceAlt);
            e.Graphics.FillPath(fill, path);
            var color = _owner.Error is not null ? p.Danger : _owner._focused ? p.Focus : p.Border;
            using var pen = new Pen(color, _owner._focused || _owner.Error is not null ? this.Sf(2f) : 1f);
            e.Graphics.DrawPath(pen, path);
        }

        private static Color FindSurface(Control? c)
        {
            while (c is not null)
            {
                if (c is KCard card)
                {
                    return card.Fill;
                }

                if (c.BackColor != Color.Transparent)
                {
                    return c.BackColor;
                }

                c = c.Parent;
            }

            return AppTheme.Current.Background;
        }
    }
}

public class KTextField : KField
{
    public KTextField()
        : base(new TextBox { BorderStyle = BorderStyle.None })
    {
        TextBox.TextChanged += (_, _) =>
        {
            Error = null;
            OnTextChanged(EventArgs.Empty);
            UpdateScrollBar();
        };
        TextBox.SizeChanged += (_, _) => UpdateScrollBar();
        TextBox.FontChanged += (_, _) => UpdateScrollBar();
        // Text set before the box is on screen (an existing description) is checked once it is.
        TextBox.HandleCreated += (_, _) => TextBox.BeginInvoke(UpdateScrollBar);
    }

    /// <summary>
    /// A multiline box shows its scrollbar only once the text is taller than the box,
    /// instead of an empty bar all the time.
    /// </summary>
    private void UpdateScrollBar()
    {
        if (!TextBox.Multiline || !TextBox.IsHandleCreated)
        {
            return;
        }

        var lines = TextBox.GetLineFromCharIndex(TextBox.TextLength) + 1;
        var visible = Math.Max(1, TextBox.ClientSize.Height / TextBox.Font.Height);
        // Stable either way: lines that fit beside the bar also fit without it.
        var want = lines > visible ? ScrollBars.Vertical : ScrollBars.None;
        if (TextBox.ScrollBars == want)
        {
            return;
        }

        // Changing ScrollBars rebuilds the box; keep the caret where the user is typing.
        var (start, length) = (TextBox.SelectionStart, TextBox.SelectionLength);
        TextBox.ScrollBars = want;
        TextBox.Select(start, length);
        TextBox.ScrollToCaret();
    }

    [Browsable(false)]
    public TextBox TextBox => (TextBox)Input;

    [Browsable(true)]
    [EditorBrowsable(EditorBrowsableState.Always)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [AllowNull]
    public override string Text
    {
        get => TextBox.Text;
        set => TextBox.Text = value;
    }

    [DefaultValue("")]
    public string Placeholder
    {
        get => TextBox.PlaceholderText;
        set => TextBox.PlaceholderText = value;
    }

    [DefaultValue(false)]
    public bool Password
    {
        get => TextBox.UseSystemPasswordChar;
        set => TextBox.UseSystemPasswordChar = value;
    }

    [DefaultValue(false)]
    public bool Multiline
    {
        get => TextBox.Multiline;
        set
        {
            TextBox.Multiline = value;
            TextBox.ScrollBars = ScrollBars.None;
            PositionInput();
            UpdateScrollBar();
        }
    }

    [DefaultValue(32767)]
    public int MaxLength
    {
        get => TextBox.MaxLength;
        set => TextBox.MaxLength = value;
    }

    protected override void PositionInput()
    {
        if (TextBox.Multiline)
        {
            LayoutFill();
        }
        else
        {
            base.PositionInput();
        }
    }
}

public class KSelect : KField
{
    public KSelect()
        : base(new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat })
    {
        ComboBox.SelectedIndexChanged += (_, _) =>
        {
            Error = null;
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        };
    }

    public event EventHandler? SelectedIndexChanged;

    [Browsable(false)]
    public ComboBox ComboBox => (ComboBox)Input;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int SelectedIndex
    {
        get => ComboBox.SelectedIndex;
        set => ComboBox.SelectedIndex = value;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public object? SelectedItem => ComboBox.SelectedItem;

    public void SetItems(IEnumerable<object> items, int selected = 0)
    {
        ArgumentNullException.ThrowIfNull(items);
        ComboBox.BeginUpdate();
        ComboBox.Items.Clear();
        ComboBox.Items.AddRange([.. items]);
        ComboBox.EndUpdate();
        if (ComboBox.Items.Count > 0)
        {
            ComboBox.SelectedIndex = Math.Clamp(selected, 0, ComboBox.Items.Count - 1);
        }
    }
}

/// <summary>
/// A date typed as text ("Dec 5, 2026", "12/5/2026" or "2026-12-05"). The native DateTimePicker
/// ignores the dark theme and shows a white box, so the app uses a themed text field instead.
/// </summary>
public class KDateField : KTextField
{
    private const string DisplayFormat = "MMM d, yyyy";

    public KDateField()
    {
        Placeholder = "e.g. " + DateTime.Today.ToString(DisplayFormat, Fmt.Us);
        TextBox.Leave += (_, _) =>
        {
            if (Value is { } date)
            {
                Text = date.ToString(DisplayFormat, Fmt.Us); // show what was understood
            }
        };
    }

    /// <summary>The typed date, or null when the text isn't a date.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DateTime? Value
    {
        get => DateTime.TryParse(Text.Trim(), Fmt.Us, System.Globalization.DateTimeStyles.AllowWhiteSpaces, out var date)
            ? date.Date
            : null;
        set => Text = value?.ToString(DisplayFormat, Fmt.Us) ?? "";
    }
}

/// <summary>A choice shown with its display text (for combo boxes).</summary>
public sealed record Choice<T>(string Text, T Value)
{
    public override string ToString() => Text;
}
