#nullable disable

namespace Kerbagio.App.Pages;

partial class ReportsPage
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
        header = new Panel();
        btnExport = new Kerbagio.App.Controls.KButton();
        btnFolder = new Kerbagio.App.Controls.KButton();
        lblSubtitle = new Kerbagio.App.Controls.KLabel();
        lblTitle = new Kerbagio.App.Controls.KLabel();
        tiles = new TableLayoutPanel();
        tileSales = new Kerbagio.App.Controls.KStatTile();
        tileVolume = new Kerbagio.App.Controls.KStatTile();
        tileRatio = new Kerbagio.App.Controls.KStatTile();
        gridCard = new Kerbagio.App.Controls.KCard();
        grid = new DataGridView();
        lblSales = new Kerbagio.App.Controls.KLabel();
        header.SuspendLayout();
        tiles.SuspendLayout();
        gridCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        //
        // header
        //
        header.Controls.Add(btnExport);
        header.Controls.Add(btnFolder);
        header.Controls.Add(lblSubtitle);
        header.Controls.Add(lblTitle);
        header.Dock = DockStyle.Top;
        header.Location = new Point(32, 28);
        header.Name = "header";
        header.Size = new Size(968, 84);
        header.TabIndex = 0;
        //
        // btnExport
        //
        btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExport.Glyph = "";
        btnExport.Location = new Point(796, 8);
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(172, 40);
        btnExport.TabIndex = 1;
        btnExport.Text = "Export CSV report";
        //
        // btnFolder
        //
        btnFolder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnFolder.Glyph = "";
        btnFolder.Location = new Point(620, 8);
        btnFolder.Name = "btnFolder";
        btnFolder.Size = new Size(168, 40);
        btnFolder.TabIndex = 0;
        btnFolder.Text = "Open reports folder";
        btnFolder.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // lblSubtitle
        //
        lblSubtitle.Location = new Point(0, 44);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.TabIndex = 3;
        lblSubtitle.Text = "Recorded sales and a full CSV export of every listing.";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // lblTitle
        //
        lblTitle.Location = new Point(0, 4);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 2;
        lblTitle.Text = "Reports & sales";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // tiles
        //
        tiles.ColumnCount = 3;
        tiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
        tiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
        tiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.4F));
        tiles.Controls.Add(tileSales, 0, 0);
        tiles.Controls.Add(tileVolume, 1, 0);
        tiles.Controls.Add(tileRatio, 2, 0);
        tiles.Dock = DockStyle.Top;
        tiles.Location = new Point(32, 112);
        tiles.Name = "tiles";
        tiles.RowCount = 1;
        tiles.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tiles.Size = new Size(968, 132);
        tiles.TabIndex = 1;
        //
        // tileSales
        //
        tileSales.Dock = DockStyle.Fill;
        tileSales.Glyph = "";
        tileSales.Label = "Sales recorded";
        tileSales.Margin = new Padding(0, 0, 16, 20);
        tileSales.Name = "tileSales";
        tileSales.TabIndex = 0;
        //
        // tileVolume
        //
        tileVolume.Dock = DockStyle.Fill;
        tileVolume.Glyph = "";
        tileVolume.Label = "Sales volume";
        tileVolume.Margin = new Padding(0, 0, 16, 20);
        tileVolume.Name = "tileVolume";
        tileVolume.TabIndex = 1;
        //
        // tileRatio
        //
        tileRatio.Dock = DockStyle.Fill;
        tileRatio.Glyph = "";
        tileRatio.Label = "Sold vs asking price";
        tileRatio.Margin = new Padding(0, 0, 0, 20);
        tileRatio.Name = "tileRatio";
        tileRatio.TabIndex = 2;
        //
        // gridCard
        //
        gridCard.Controls.Add(grid);
        gridCard.Controls.Add(lblSales);
        gridCard.Dock = DockStyle.Fill;
        gridCard.Location = new Point(32, 244);
        gridCard.Name = "gridCard";
        gridCard.Padding = new Padding(12, 56, 12, 12);
        gridCard.Size = new Size(968, 528);
        gridCard.TabIndex = 2;
        //
        // grid
        //
        grid.Dock = DockStyle.Fill;
        grid.Name = "grid";
        grid.TabIndex = 1;
        //
        // lblSales
        //
        lblSales.Location = new Point(20, 18);
        lblSales.Name = "lblSales";
        lblSales.TabIndex = 0;
        lblSales.Text = "Sales";
        lblSales.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        //
        // ReportsPage
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        Controls.Add(gridCard);
        Controls.Add(tiles);
        Controls.Add(header);
        Name = "ReportsPage";
        Padding = new Padding(32, 28, 32, 28);
        Size = new Size(1032, 800);
        header.ResumeLayout(false);
        header.PerformLayout();
        tiles.ResumeLayout(false);
        gridCard.ResumeLayout(false);
        gridCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }

    private Panel header;
    private Kerbagio.App.Controls.KButton btnExport;
    private Kerbagio.App.Controls.KButton btnFolder;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.KLabel lblTitle;
    private TableLayoutPanel tiles;
    private Kerbagio.App.Controls.KStatTile tileSales;
    private Kerbagio.App.Controls.KStatTile tileVolume;
    private Kerbagio.App.Controls.KStatTile tileRatio;
    private Kerbagio.App.Controls.KCard gridCard;
    private DataGridView grid;
    private Kerbagio.App.Controls.KLabel lblSales;
}
