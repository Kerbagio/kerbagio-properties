#nullable disable

namespace Kerbagio.App.Pages;

partial class DashboardPage
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        layout = new TableLayoutPanel();
        header = new Panel();
        btnNewListing = new Kerbagio.App.Controls.KButton();
        lblSubtitle = new Kerbagio.App.Controls.KLabel();
        lblTitle = new Kerbagio.App.Controls.KLabel();
        tiles = new TableLayoutPanel();
        tile1 = new Kerbagio.App.Controls.KStatTile();
        tile2 = new Kerbagio.App.Controls.KStatTile();
        tile3 = new Kerbagio.App.Controls.KStatTile();
        tile4 = new Kerbagio.App.Controls.KStatTile();
        bottom = new TableLayoutPanel();
        chartCard = new Kerbagio.App.Controls.KCard();
        chart = new Kerbagio.App.Controls.KBarChart();
        lblChartCaption = new Kerbagio.App.Controls.KLabel();
        lblChartTitle = new Kerbagio.App.Controls.KLabel();
        recentCard = new Kerbagio.App.Controls.KCard();
        recentList = new FlowLayoutPanel();
        btnBrowseAll = new Kerbagio.App.Controls.KButton();
        lblRecentTitle = new Kerbagio.App.Controls.KLabel();
        layout.SuspendLayout();
        header.SuspendLayout();
        tiles.SuspendLayout();
        bottom.SuspendLayout();
        chartCard.SuspendLayout();
        recentCard.SuspendLayout();
        SuspendLayout();
        //
        // layout
        //
        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.Controls.Add(header, 0, 0);
        layout.Controls.Add(tiles, 0, 1);
        layout.Controls.Add(bottom, 0, 2);
        layout.Dock = DockStyle.Fill;
        layout.Location = new Point(32, 28);
        layout.Name = "layout";
        layout.RowCount = 3;
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 140F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.Size = new Size(968, 744);
        layout.TabIndex = 0;
        //
        // header
        //
        header.Controls.Add(btnNewListing);
        header.Controls.Add(lblSubtitle);
        header.Controls.Add(lblTitle);
        header.Dock = DockStyle.Fill;
        header.Margin = new Padding(0);
        header.Name = "header";
        header.Size = new Size(968, 84);
        header.TabIndex = 0;
        //
        // btnNewListing
        //
        btnNewListing.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnNewListing.Glyph = "";
        btnNewListing.Location = new Point(828, 8);
        btnNewListing.Name = "btnNewListing";
        btnNewListing.Size = new Size(140, 40);
        btnNewListing.TabIndex = 0;
        btnNewListing.Text = "New listing";
        //
        // lblSubtitle
        //
        lblSubtitle.Location = new Point(0, 44);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.TabIndex = 2;
        lblSubtitle.Text = "Here's what's happening on Kerbagio today.";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // lblTitle
        //
        lblTitle.Location = new Point(0, 4);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Good morning";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // tiles
        //
        tiles.ColumnCount = 4;
        tiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tiles.Controls.Add(tile1, 0, 0);
        tiles.Controls.Add(tile2, 1, 0);
        tiles.Controls.Add(tile3, 2, 0);
        tiles.Controls.Add(tile4, 3, 0);
        tiles.Dock = DockStyle.Fill;
        tiles.Margin = new Padding(0);
        tiles.Name = "tiles";
        tiles.Size = new Size(968, 140);
        tiles.RowCount = 1;
        tiles.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tiles.TabIndex = 1;
        //
        // tile1
        //
        tile1.Dock = DockStyle.Fill;
        tile1.Glyph = "";
        tile1.Label = "Active listings";
        tile1.Margin = new Padding(0, 0, 16, 20);
        tile1.Name = "tile1";
        tile1.TabIndex = 0;
        //
        // tile2
        //
        tile2.Dock = DockStyle.Fill;
        tile2.Glyph = "";
        tile2.Label = "Pending review";
        tile2.Margin = new Padding(0, 0, 16, 20);
        tile2.Name = "tile2";
        tile2.TabIndex = 1;
        //
        // tile3
        //
        tile3.Dock = DockStyle.Fill;
        tile3.Glyph = "";
        tile3.Label = "Sold";
        tile3.Margin = new Padding(0, 0, 16, 20);
        tile3.Name = "tile3";
        tile3.TabIndex = 2;
        //
        // tile4
        //
        tile4.Dock = DockStyle.Fill;
        tile4.Glyph = "";
        tile4.Label = "Average price per m²";
        tile4.Margin = new Padding(0, 0, 0, 20);
        tile4.Name = "tile4";
        tile4.TabIndex = 3;
        //
        // bottom
        //
        bottom.ColumnCount = 2;
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 400F));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        bottom.Controls.Add(chartCard, 0, 0);
        bottom.Controls.Add(recentCard, 1, 0);
        bottom.Dock = DockStyle.Fill;
        bottom.Margin = new Padding(0);
        bottom.Name = "bottom";
        bottom.Size = new Size(968, 520);
        bottom.RowCount = 1;
        bottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bottom.TabIndex = 2;
        //
        // chartCard
        //
        chartCard.Controls.Add(chart);
        chartCard.Controls.Add(lblChartCaption);
        chartCard.Controls.Add(lblChartTitle);
        chartCard.Dock = DockStyle.Fill;
        chartCard.Margin = new Padding(0, 0, 16, 0);
        chartCard.Name = "chartCard";
        chartCard.Size = new Size(384, 520);
        chartCard.Padding = new Padding(24, 20, 24, 20);
        chartCard.TabIndex = 0;
        //
        // chart
        //
        chart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        chart.Location = new Point(24, 84);
        chart.Name = "chart";
        chart.Size = new Size(336, 190);
        chart.TabIndex = 2;
        //
        // lblChartCaption
        //
        lblChartCaption.Location = new Point(24, 48);
        lblChartCaption.Name = "lblChartCaption";
        lblChartCaption.TabIndex = 1;
        lblChartCaption.Text = "Published listings";
        lblChartCaption.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // lblChartTitle
        //
        lblChartTitle.Location = new Point(24, 20);
        lblChartTitle.Name = "lblChartTitle";
        lblChartTitle.TabIndex = 0;
        lblChartTitle.Text = "Listings by status";
        lblChartTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        //
        // recentCard
        //
        recentCard.Controls.Add(recentList);
        recentCard.Controls.Add(btnBrowseAll);
        recentCard.Controls.Add(lblRecentTitle);
        recentCard.Dock = DockStyle.Fill;
        recentCard.Margin = new Padding(0);
        recentCard.Name = "recentCard";
        recentCard.Size = new Size(568, 520);
        recentCard.Padding = new Padding(24, 20, 24, 20);
        recentCard.TabIndex = 1;
        //
        // recentList
        //
        recentList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        recentList.Location = new Point(24, 64);
        recentList.Name = "recentList";
        recentList.Size = new Size(520, 436);
        recentList.TabIndex = 2;
        //
        // btnBrowseAll
        //
        btnBrowseAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBrowseAll.Location = new Point(440, 14);
        btnBrowseAll.Name = "btnBrowseAll";
        btnBrowseAll.Size = new Size(104, 40);
        btnBrowseAll.TabIndex = 1;
        btnBrowseAll.Text = "Browse all";
        btnBrowseAll.Variant = Kerbagio.App.Controls.ButtonVariant.Ghost;
        //
        // lblRecentTitle
        //
        lblRecentTitle.Location = new Point(24, 20);
        lblRecentTitle.Name = "lblRecentTitle";
        lblRecentTitle.TabIndex = 0;
        lblRecentTitle.Text = "Newest listings";
        lblRecentTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        //
        // DashboardPage
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        Controls.Add(layout);
        Name = "DashboardPage";
        Padding = new Padding(32, 28, 32, 28);
        Size = new Size(1032, 800);
        layout.ResumeLayout(false);
        header.ResumeLayout(false);
        header.PerformLayout();
        tiles.ResumeLayout(false);
        bottom.ResumeLayout(false);
        chartCard.ResumeLayout(false);
        chartCard.PerformLayout();
        recentCard.ResumeLayout(false);
        recentCard.PerformLayout();
        ResumeLayout(false);
    }

    private TableLayoutPanel layout;
    private Panel header;
    private Kerbagio.App.Controls.KButton btnNewListing;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.KLabel lblTitle;
    private TableLayoutPanel tiles;
    private Kerbagio.App.Controls.KStatTile tile1;
    private Kerbagio.App.Controls.KStatTile tile2;
    private Kerbagio.App.Controls.KStatTile tile3;
    private Kerbagio.App.Controls.KStatTile tile4;
    private TableLayoutPanel bottom;
    private Kerbagio.App.Controls.KCard chartCard;
    private Kerbagio.App.Controls.KBarChart chart;
    private Kerbagio.App.Controls.KLabel lblChartCaption;
    private Kerbagio.App.Controls.KLabel lblChartTitle;
    private Kerbagio.App.Controls.KCard recentCard;
    private FlowLayoutPanel recentList;
    private Kerbagio.App.Controls.KButton btnBrowseAll;
    private Kerbagio.App.Controls.KLabel lblRecentTitle;
}
