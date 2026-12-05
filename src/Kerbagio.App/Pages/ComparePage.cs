using Kerbagio.App.Controls;
using Kerbagio.App.Forms;
using Kerbagio.App.Theme;
using Kerbagio.Core.Models;

namespace Kerbagio.App.Pages;

/// <summary>
/// Side-by-side comparison. v1 compared exactly two properties picked from combo boxes;
/// this compares up to three, and marks the best value in each row with a "Best" label.
/// </summary>
public partial class ComparePage : PageBase
{
    private TableLayoutPanel? _table;

    public ComparePage()
    {
        InitializeComponent();
        header.BackColor = AppTheme.Current.Background;
        emptyState.Action.Text = "Go to Browse";
        emptyState.Action.Visible = true;
        emptyState.Action.Click += (_, _) => Shell?.Navigate(PageKey.Browse);
    }

    public override void RefreshData()
    {
        _table?.Dispose();
        _table = null;
        var ids = Shell?.Compare.Ids ?? [];
        var props = ids.Select(Services.Listings.Get).OfType<Property>().ToList();

        // Drop listings that were deleted or unpublished since they were picked.
        foreach (var gone in ids.Except(props.Select(p => p.Id)).ToList())
        {
            Shell?.Compare.Remove(gone);
        }

        emptyState.Visible = props.Count < 2;
        if (props.Count == 1)
        {
            emptyState.Text = "Pick one more property";
            emptyState.Detail = $"\"{props[0].Title}\" is selected. Choose at least one more in Browse.";
        }
        else
        {
            emptyState.Text = "Pick properties to compare";
            emptyState.Detail = "Use the compare button on up to 3 listings in Browse to see them side by side.";
        }

        if (props.Count < 2)
        {
            return;
        }

        _table = BuildTable(props);
        body.Controls.Add(_table);
    }

    private TableLayoutPanel BuildTable(List<Property> props)
    {
        var p = AppTheme.Current;
        var table = new TableLayoutPanel
        {
            ColumnCount = props.Count + 1,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top,
            BackColor = p.Surface,
            Padding = new Padding(0),
            CellBorderStyle = TableLayoutPanelCellBorderStyle.None,
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, this.S(170)));
        for (var i = 0; i < props.Count; i++)
        {
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / props.Count));
        }

        // Header row: photo, title, actions.
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, this.S(268)));
        table.Controls.Add(new Panel { BackColor = p.Surface, Dock = DockStyle.Fill }, 0, 0);
        for (var i = 0; i < props.Count; i++)
        {
            table.Controls.Add(HeaderCell(props[i]), i + 1, 0);
        }

        AddRow(table, "Price", props, x => Fmt.Money(x.Price), x => (double)x.Price, lowerIsBetter: true);
        AddRow(table, "Price per m²", props, x => Fmt.Money(x.PricePerM2), x => (double)x.PricePerM2, lowerIsBetter: true);
        AddRow(table, "Size", props, x => Fmt.Area(x.SizeM2), x => x.SizeM2, lowerIsBetter: false);
        AddRow(table, "Bedrooms", props, x => x.Bedrooms.ToString(Fmt.Us), x => x.Bedrooms, lowerIsBetter: false);
        AddRow(table, "Bathrooms", props, x => x.Bathrooms.ToString(Fmt.Us), x => x.Bathrooms, lowerIsBetter: false);
        AddRow(table, "Year built", props, x => x.YearBuilt.ToString(Fmt.Us), x => x.YearBuilt, lowerIsBetter: false);
        AddRow(table, "Location", props, x => x.Location, null, false);
        AddRow(table, "Status", props, x => Fmt.Status(x.Status), null, false);
        AddRow(table, "Listed by", props, x => x.OwnerName, null, false);
        table.RowCount = table.RowStyles.Count;
        return table;
    }

    private Panel HeaderCell(Property prop)
    {
        var p = AppTheme.Current;
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = p.Surface, Margin = this.S(new Padding(8, 0, 8, 0)) };
        var photo = new PhotoThumb(prop, Services.Listings.MediaPath) { Location = new Point(0, 0), Size = this.S(new Size(240, 140)) };
        var title = new KLabel
        {
            TextStyle = TextStyle.Subtitle,
            Text = prop.Title,
            AutoSize = false,
            Location = new Point(0, this.S(150)),
            Size = new Size(this.S(240), Fonts.Subtitle.Height + this.S(6)),
            AutoEllipsis = true,
        };
        var open = new KButton { Text = "View", Variant = ButtonVariant.Secondary, AutoSize = true, Location = new Point(0, this.S(196)) };
        var remove = new KButton { Text = "Remove", Variant = ButtonVariant.Ghost, Glyph = Glyphs.Close, AutoSize = true };
        remove.Location = new Point(open.Right + this.S(8), open.Top);
        open.Click += (_, _) => Shell?.OpenProperty(prop.Id);
        remove.Click += (_, _) =>
        {
            Shell?.Compare.Remove(prop.Id);
            RefreshData();
        };
        panel.Resize += (_, _) =>
        {
            photo.Width = Math.Max(this.S(120), panel.Width);
            title.Width = photo.Width;
        };
        panel.Controls.AddRange([photo, title, open, remove]);
        return panel;
    }

    private void AddRow(TableLayoutPanel table, string label, List<Property> props, Func<Property, string> text,
        Func<Property, double>? value, bool lowerIsBetter)
    {
        var p = AppTheme.Current;
        var row = table.RowStyles.Count;
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, this.S(52)));
        var shade = row % 2 == 1 ? p.SurfaceAlt : p.Surface;

        table.Controls.Add(Cell(label, Fonts.BodyStrong, p.TextMuted, shade), 0, row);

        double? best = null;
        if (value is not null)
        {
            var values = props.Select(value).ToList();
            var candidate = lowerIsBetter ? values.Where(v => v > 0).DefaultIfEmpty(0).Min() : values.Max();
            // Only mark a winner when the values differ.
            if (values.Distinct().Count() > 1)
            {
                best = candidate;
            }
        }

        for (var i = 0; i < props.Count; i++)
        {
            var isBest = best is { } b && value is not null && Math.Abs(value(props[i]) - b) < 0.0001;
            var cell = Cell(text(props[i]), isBest ? Fonts.BodyStrong : Fonts.Body, p.Text, shade);
            if (isBest)
            {
                var badge = new KBadge { Text = "Best", Kind = BadgeKind.Accent, Anchor = AnchorStyles.Right };
                cell.Controls.Add(badge);
                cell.Resize += (_, _) => badge.Location = new Point(cell.Width - badge.Width - this.S(12), (cell.Height - badge.Height) / 2);
            }

            table.Controls.Add(cell, i + 1, row);
        }
    }

    private Panel Cell(string text, Font font, Color color, Color back)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = back, Margin = new Padding(0) };
        panel.Controls.Add(new Label
        {
            Text = text,
            Font = font,
            ForeColor = color,
            BackColor = back,
            Dock = DockStyle.Fill,
            AutoEllipsis = true,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = this.S(new Padding(16, 0, 70, 0)),
        });
        return panel;
    }

    /// <summary>Cover photo with rounded corners.</summary>
    private sealed class PhotoThumb : Control
    {
        private readonly Property _property;
        private readonly Func<string, string> _resolve;

        public PhotoThumb(Property property, Func<string, string> resolve)
        {
            _property = property;
            _resolve = resolve;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(AppTheme.Current.Surface);
            AppTheme.HighQuality(g);
            using var path = AppTheme.RoundRect(new RectangleF(0, 0, Width - 1, Height - 1), this.Sf(10));
            g.SetClip(path);
            var img = _property.CoverImage is { } name ? Images.Load(_resolve(name), 640) : null;
            if (img is not null)
            {
                Images.DrawCover(g, img, ClientRectangle);
            }
            else
            {
                Images.DrawPlaceholder(g, ClientRectangle);
            }
        }
    }
}
