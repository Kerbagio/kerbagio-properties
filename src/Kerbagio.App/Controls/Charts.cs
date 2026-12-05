using System.ComponentModel;
using Kerbagio.App.Theme;

namespace Kerbagio.App.Controls;

public sealed record BarItem(string Label, double Value, string ValueText);

/// <summary>
/// Horizontal bars, one series: a single color, the value printed at the end of each bar,
/// no legend (the card title names the series) and a tooltip on hover.
/// </summary>
public class KBarChart : Control
{
    private IReadOnlyList<BarItem> _items = [];
    private readonly ToolTip _tip = new();
    private int _hover = -1;

    public KBarChart()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = this.S(new Size(360, 220));
        AccessibleRole = AccessibleRole.Chart;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<BarItem> Items
    {
        get => _items;
        set
        {
            _items = value ?? [];
            AccessibleDescription = string.Join(", ", _items.Select(i => $"{i.Label}: {i.ValueText}"));
            Invalidate();
        }
    }

    private int RowHeight => this.S(36);

    private int LabelWidth => this.S(116);

    protected override void OnMouseMove(MouseEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        var row = e.Y / RowHeight;
        var hover = row >= 0 && row < _items.Count ? row : -1;
        if (hover != _hover)
        {
            _hover = hover;
            Invalidate();
            if (hover >= 0)
            {
                _tip.Show($"{_items[hover].Label}: {_items[hover].ValueText}", this, e.X + 12, e.Y + 12, 2500);
            }
            else
            {
                _tip.Hide(this);
            }
        }

        base.OnMouseMove(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = -1;
        _tip.Hide(this);
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        var g = e.Graphics;
        AppTheme.HighQuality(g);
        var p = AppTheme.Current;
        if (_items.Count == 0)
        {
            return;
        }

        var max = Math.Max(1, _items.Max(i => i.Value));
        var plotWidth = Width - LabelWidth - this.S(56);
        float F(float v) => this.Sf(v);
        using var bar = new SolidBrush(p.Chart1);
        using var hoverBar = new SolidBrush(AppTheme.Mix(p.Chart1, p.Text, 0.18));
        using var track = new SolidBrush(p.SurfaceAlt);
        for (var i = 0; i < _items.Count; i++)
        {
            var item = _items[i];
            var y = i * RowHeight;
            KText.Draw(g, item.Label, Fonts.Body, new Rectangle(0, y, LabelWidth - this.S(8), RowHeight), p.TextMuted,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

            var barRect = new RectangleF(LabelWidth, y + F(11), plotWidth, F(14));
            using (var trackPath = AppTheme.RoundRect(barRect, F(4)))
            {
                g.FillPath(track, trackPath);
            }

            var w = (float)(item.Value / max * plotWidth);
            if (w > 0)
            {
                using var path = AppTheme.RoundRect(new RectangleF(LabelWidth, y + F(11), Math.Max(w, F(4)), F(14)), F(4));
                g.FillPath(i == _hover ? hoverBar : bar, path);
            }

            KText.Draw(g, item.ValueText, Fonts.BodyStrong,
                new Rectangle(LabelWidth + plotWidth + this.S(8), y, this.S(48), RowHeight), p.Text,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
        }
    }
}

/// <summary>Part-to-whole bar (principal vs interest) with a legend that names both parts and their values.</summary>
public class KSplitBar : Control
{
    private (string Label, decimal Value)[] _parts = [];

    public KSplitBar()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = this.S(new Size(360, 72));
        AccessibleRole = AccessibleRole.Chart;
    }

    public void SetParts(string firstLabel, decimal first, string secondLabel, decimal second)
    {
        _parts = [(firstLabel, first), (secondLabel, second)];
        AccessibleDescription = $"{firstLabel} {Fmt.Money(first)}, {secondLabel} {Fmt.Money(second)}";
        Invalidate();
    }

    public void Clear()
    {
        _parts = [];
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        var g = e.Graphics;
        AppTheme.HighQuality(g);
        var p = AppTheme.Current;
        if (_parts.Length != 2)
        {
            return;
        }

        var total = _parts[0].Value + _parts[1].Value;
        if (total <= 0)
        {
            return;
        }

        var colors = new[] { p.Chart1, p.Chart2 };
        var barHeight = this.Sf(18);
        var gap = this.Sf(2); // surface gap between the two fills
        var firstWidth = (float)(_parts[0].Value / total) * (Width - gap);
        var rects = new[]
        {
            new RectangleF(0, 0, firstWidth, barHeight),
            new RectangleF(firstWidth + gap, 0, Width - firstWidth - gap, barHeight),
        };

        for (var i = 0; i < 2; i++)
        {
            if (rects[i].Width < 1)
            {
                continue;
            }

            using var path = AppTheme.RoundRect(rects[i], this.Sf(4));
            using var b = new SolidBrush(colors[i]);
            g.FillPath(b, path);
        }

        // Legend: swatch + name + value + share. Text uses text colors, not the series color.
        var x = 0;
        for (var i = 0; i < 2; i++)
        {
            var share = (double)(_parts[i].Value / total);
            using (var b = new SolidBrush(colors[i]))
            using (var sw = AppTheme.RoundRect(new RectangleF(x, this.Sf(36), this.Sf(12), this.Sf(12)), this.Sf(3)))
            {
                g.FillPath(b, sw);
            }

            var name = _parts[i].Label;
            var legendY = this.S(32);
            var swatchGap = this.S(18);
            KText.Draw(g, name, Fonts.Body, new Point(x + swatchGap, legendY), p.TextMuted);
            var nameWidth = KText.Measure(name, Fonts.Body).Width;
            var value = $"{Fmt.Money(_parts[i].Value)} ({share:P0})";
            KText.Draw(g, value, Fonts.BodyStrong, new Point(x + swatchGap + nameWidth, legendY), p.Text);
            x += swatchGap + nameWidth + KText.Measure(value, Fonts.BodyStrong).Width + this.S(28);
        }
    }
}
