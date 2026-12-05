using System.ComponentModel;
using Kerbagio.App.Theme;

namespace Kerbagio.App.Controls;

/// <summary>Listing photo gallery: one large photo, previous/next, a thumbnail strip and the position.</summary>
public class PhotoViewer : Control
{
    private int StripHeight => this.S(76);
    private IReadOnlyList<string> _paths = [];
    private int _index;
    private int _hover = -2; // -2 none, -1 prev, -3 next, >= 0 thumbnail

    public PhotoViewer()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        Size = this.S(new Size(560, 420));
        TabStop = true;
        AccessibleRole = AccessibleRole.Graphic;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<string> Paths
    {
        get => _paths;
        set
        {
            _paths = value ?? [];
            _index = 0;
            UpdateAccessibleName();
            Invalidate();
        }
    }

    private bool HasStrip => _paths.Count > 1;
    private Rectangle MainRect => new(0, 0, Width, Height - (HasStrip ? StripHeight + this.S(8) : 0));
    private Rectangle PrevRect => new(this.S(12), (MainRect.Height / 2) - this.S(20), this.S(40), this.S(40));
    private Rectangle NextRect => new(Width - this.S(52), (MainRect.Height / 2) - this.S(20), this.S(40), this.S(40));

    private Rectangle ThumbRect(int i)
    {
        var size = StripHeight;
        return new Rectangle(i * (size + this.S(8)), Height - size, size, size);
    }

    public void Show(int index)
    {
        if (_paths.Count == 0)
        {
            return;
        }

        _index = (index + _paths.Count) % _paths.Count;
        UpdateAccessibleName();
        Invalidate();
    }

    private void UpdateAccessibleName() =>
        AccessibleName = _paths.Count == 0 ? "No photos" : $"Photo {_index + 1} of {_paths.Count}. Use left and right arrows.";

    private int HitTest(Point pt)
    {
        if (_paths.Count > 1 && PrevRect.Contains(pt))
        {
            return -1;
        }

        if (_paths.Count > 1 && NextRect.Contains(pt))
        {
            return -3;
        }

        if (HasStrip)
        {
            for (var i = 0; i < _paths.Count; i++)
            {
                if (ThumbRect(i).Contains(pt))
                {
                    return i;
                }
            }
        }

        return -2;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        var h = HitTest(e.Location);
        if (h != _hover)
        {
            _hover = h;
            Cursor = h == -2 ? Cursors.Default : Cursors.Hand;
            Invalidate();
        }

        base.OnMouseMove(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = -2;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        Focus();
        switch (HitTest(e.Location))
        {
            case -1:
                Show(_index - 1);
                break;
            case -3:
                Show(_index + 1);
                break;
            case >= 0 and var i:
                Show(i);
                break;
        }

        base.OnMouseClick(e);
    }

    protected override bool IsInputKey(Keys keyData) => keyData is Keys.Left or Keys.Right || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        if (e.KeyCode == Keys.Left)
        {
            Show(_index - 1);
        }
        else if (e.KeyCode == Keys.Right)
        {
            Show(_index + 1);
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

        var main = MainRect;
        using var mainPath = AppTheme.RoundRect(main, this.Sf(12));
        var state = g.Save();
        g.SetClip(mainPath);
        if (_paths.Count == 0)
        {
            Images.DrawPlaceholder(g, main);
        }
        else
        {
            // Bars beside a photo that doesn't fill the frame: dark in the dark theme, soft gray in the light one.
            using (var bg = new SolidBrush(p.IsDark ? Tokens.Hex("#0B1220") : p.SurfaceAlt))
            {
                g.FillRectangle(bg, main);
            }

            var img = Images.Load(_paths[_index], 1600);
            if (img is not null)
            {
                Images.DrawContain(g, img, main);
            }
            else
            {
                Images.DrawPlaceholder(g, main, "This photo can't be opened");
            }
        }

        g.Restore(state);

        if (_paths.Count > 1)
        {
            DrawArrow(g, PrevRect, Glyphs.ChevronLeft, _hover == -1);
            DrawArrow(g, NextRect, Glyphs.ChevronRight, _hover == -3);
            var label = $"{_index + 1} / {_paths.Count}";
            var w = KText.Measure(label, Fonts.CaptionStrong).Width + this.S(20);
            var pill = new RectangleF(main.Width - w - this.Sf(12), main.Height - this.Sf(36), w, this.Sf(24));
            using var path = AppTheme.RoundRect(pill, this.Sf(12));
            using var b = new SolidBrush(Color.FromArgb(180, 10, 16, 32));
            g.FillPath(b, path);
            KText.Draw(g, label, Fonts.CaptionStrong, Rectangle.Round(pill), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            for (var i = 0; i < _paths.Count; i++)
            {
                var r = ThumbRect(i);
                if (r.Right > Width)
                {
                    break;
                }

                using var tp = AppTheme.RoundRect(r, this.Sf(8));
                var ts = g.Save();
                g.SetClip(tp);
                var thumb = Images.Load(_paths[i], 200);
                if (thumb is not null)
                {
                    Images.DrawCover(g, thumb, r);
                }
                else
                {
                    Images.DrawPlaceholder(g, r, "");
                }

                g.Restore(ts);
                if (i == _index || i == _hover)
                {
                    using var pen = new Pen(i == _index ? p.Focus : p.Border, this.Sf(i == _index ? 3f : 2f));
                    g.DrawPath(pen, tp);
                }
            }
        }

        if (Focused && ShowFocusCues)
        {
            using var pen = new Pen(p.Focus, 2f);
            g.DrawPath(pen, mainPath);
        }
    }

    private static void DrawArrow(Graphics g, Rectangle r, string glyph, bool hot)
    {
        using var b = new SolidBrush(Color.FromArgb(hot ? 235 : 190, 255, 255, 255));
        g.FillEllipse(b, r);
        using var icon = Fonts.Icon(11f);
        KText.Draw(g, glyph, icon, r, Tokens.Hex("#0F172A"),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}
