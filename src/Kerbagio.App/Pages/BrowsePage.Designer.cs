#nullable disable

namespace Kerbagio.App.Pages;

partial class BrowsePage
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
        components = new System.ComponentModel.Container();
        header = new Panel();
        btnNewListing = new Kerbagio.App.Controls.KButton();
        lblSubtitle = new Kerbagio.App.Controls.KLabel();
        lblTitle = new Kerbagio.App.Controls.KLabel();
        filters = new Kerbagio.App.Controls.KCard();
        filterGrid = new TableLayoutPanel();
        fldSearch = new Kerbagio.App.Controls.KTextField();
        fldMinPrice = new Kerbagio.App.Controls.KTextField();
        fldMaxPrice = new Kerbagio.App.Controls.KTextField();
        selBedrooms = new Kerbagio.App.Controls.KSelect();
        selSort = new Kerbagio.App.Controls.KSelect();
        filterOptions = new FlowLayoutPanel();
        chkHideSold = new CheckBox();
        chkFavorites = new CheckBox();
        btnClear = new Kerbagio.App.Controls.KButton();
        results = new FlowLayoutPanel();
        compareTray = new Kerbagio.App.Controls.KCard();
        btnCompare = new Kerbagio.App.Controls.KButton();
        btnClearCompare = new Kerbagio.App.Controls.KButton();
        lblCompare = new Kerbagio.App.Controls.KLabel();
        searchTimer = new System.Windows.Forms.Timer(components);
        header.SuspendLayout();
        filters.SuspendLayout();
        filterGrid.SuspendLayout();
        filterOptions.SuspendLayout();
        compareTray.SuspendLayout();
        SuspendLayout();
        //
        // header
        //
        header.Controls.Add(btnNewListing);
        header.Controls.Add(lblSubtitle);
        header.Controls.Add(lblTitle);
        header.Dock = DockStyle.Top;
        header.Location = new Point(32, 28);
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
        lblSubtitle.Text = "0 properties";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // lblTitle
        //
        lblTitle.Location = new Point(0, 4);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Browse properties";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // filters
        //
        filters.Controls.Add(filterGrid);
        filters.Dock = DockStyle.Top;
        filters.Location = new Point(32, 112);
        filters.Name = "filters";
        filters.Padding = new Padding(20, 14, 20, 8);
        filters.Size = new Size(968, 160);
        filters.TabIndex = 1;
        //
        // filterGrid
        //
        filterGrid.ColumnCount = 5;
        filterGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
        filterGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
        filterGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
        filterGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
        filterGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        filterGrid.Controls.Add(fldSearch, 0, 0);
        filterGrid.Controls.Add(fldMinPrice, 1, 0);
        filterGrid.Controls.Add(fldMaxPrice, 2, 0);
        filterGrid.Controls.Add(selBedrooms, 3, 0);
        filterGrid.Controls.Add(selSort, 4, 0);
        filterGrid.Controls.Add(filterOptions, 0, 1);
        filterGrid.SetColumnSpan(filterOptions, 5);
        filterGrid.Dock = DockStyle.Fill;
        filterGrid.Name = "filterGrid";
        filterGrid.RowCount = 2;
        filterGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
        filterGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filterGrid.TabIndex = 0;
        //
        // fldSearch
        //
        fldSearch.Dock = DockStyle.Fill;
        fldSearch.LabelText = "Search";
        fldSearch.Margin = new Padding(0, 0, 12, 0);
        fldSearch.Name = "fldSearch";
        fldSearch.Placeholder = "Title or location, e.g. Beirut";
        fldSearch.TabIndex = 0;
        //
        // fldMinPrice
        //
        fldMinPrice.Dock = DockStyle.Fill;
        fldMinPrice.LabelText = "Min price ($)";
        fldMinPrice.Margin = new Padding(0, 0, 12, 0);
        fldMinPrice.Name = "fldMinPrice";
        fldMinPrice.Placeholder = "No min";
        fldMinPrice.TabIndex = 1;
        //
        // fldMaxPrice
        //
        fldMaxPrice.Dock = DockStyle.Fill;
        fldMaxPrice.LabelText = "Max price ($)";
        fldMaxPrice.Margin = new Padding(0, 0, 12, 0);
        fldMaxPrice.Name = "fldMaxPrice";
        fldMaxPrice.Placeholder = "No max";
        fldMaxPrice.TabIndex = 2;
        //
        // selBedrooms
        //
        selBedrooms.Dock = DockStyle.Fill;
        selBedrooms.LabelText = "Bedrooms";
        selBedrooms.Margin = new Padding(0, 0, 12, 0);
        selBedrooms.Name = "selBedrooms";
        selBedrooms.TabIndex = 3;
        //
        // selSort
        //
        selSort.Dock = DockStyle.Fill;
        selSort.LabelText = "Sort by";
        selSort.Margin = new Padding(0);
        selSort.Name = "selSort";
        selSort.TabIndex = 4;
        //
        // filterOptions
        //
        filterOptions.Controls.Add(chkHideSold);
        filterOptions.Controls.Add(chkFavorites);
        filterOptions.Controls.Add(btnClear);
        filterOptions.Dock = DockStyle.Fill;
        filterOptions.Margin = new Padding(0);
        filterOptions.Name = "filterOptions";
        filterOptions.TabIndex = 5;
        //
        // chkHideSold
        //
        chkHideSold.AutoSize = true;
        chkHideSold.Margin = new Padding(0, 10, 24, 0);
        chkHideSold.Name = "chkHideSold";
        chkHideSold.TabIndex = 0;
        chkHideSold.Text = "Hide sold";
        //
        // chkFavorites
        //
        chkFavorites.AutoSize = true;
        chkFavorites.Margin = new Padding(0, 10, 24, 0);
        chkFavorites.Name = "chkFavorites";
        chkFavorites.TabIndex = 1;
        chkFavorites.Text = "Saved only";
        //
        // btnClear
        //
        btnClear.AutoSize = true;
        btnClear.Glyph = "";
        btnClear.Margin = new Padding(0, 2, 0, 0);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(136, 40);
        btnClear.TabIndex = 2;
        btnClear.Text = "Clear filters";
        btnClear.Variant = Kerbagio.App.Controls.ButtonVariant.Ghost;
        //
        // results
        //
        results.AutoScroll = true;
        results.Dock = DockStyle.Fill;
        results.Location = new Point(32, 272);
        results.Name = "results";
        results.Padding = new Padding(0, 20, 0, 0);
        results.Size = new Size(968, 436);
        results.TabIndex = 2;
        //
        // compareTray
        //
        compareTray.Controls.Add(btnCompare);
        compareTray.Controls.Add(btnClearCompare);
        compareTray.Controls.Add(lblCompare);
        compareTray.Dock = DockStyle.Bottom;
        compareTray.Location = new Point(32, 708);
        compareTray.Name = "compareTray";
        compareTray.Padding = new Padding(20, 10, 12, 10);
        compareTray.Size = new Size(968, 64);
        compareTray.TabIndex = 3;
        compareTray.Visible = false;
        //
        // btnCompare
        //
        btnCompare.Anchor = AnchorStyles.Right;
        btnCompare.Glyph = "";
        btnCompare.Location = new Point(816, 12);
        btnCompare.Name = "btnCompare";
        btnCompare.Size = new Size(140, 40);
        btnCompare.TabIndex = 1;
        btnCompare.Text = "Compare now";
        btnCompare.Variant = Kerbagio.App.Controls.ButtonVariant.Accent;
        //
        // btnClearCompare
        //
        btnClearCompare.Anchor = AnchorStyles.Right;
        btnClearCompare.Location = new Point(720, 12);
        btnClearCompare.Name = "btnClearCompare";
        btnClearCompare.Size = new Size(88, 40);
        btnClearCompare.TabIndex = 0;
        btnClearCompare.Text = "Clear";
        btnClearCompare.Variant = Kerbagio.App.Controls.ButtonVariant.Ghost;
        //
        // lblCompare
        //
        lblCompare.Anchor = AnchorStyles.Left;
        lblCompare.Location = new Point(20, 22);
        lblCompare.Name = "lblCompare";
        lblCompare.TabIndex = 2;
        lblCompare.Text = "0 of 3 selected to compare";
        lblCompare.TextStyle = Kerbagio.App.Controls.TextStyle.BodyStrong;
        //
        // searchTimer
        //
        searchTimer.Interval = 300;
        //
        // BrowsePage
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        Controls.Add(results);
        Controls.Add(compareTray);
        Controls.Add(filters);
        Controls.Add(header);
        Name = "BrowsePage";
        Padding = new Padding(32, 28, 32, 28);
        Size = new Size(1032, 800);
        header.ResumeLayout(false);
        header.PerformLayout();
        filters.ResumeLayout(false);
        filterGrid.ResumeLayout(false);
        filterOptions.ResumeLayout(false);
        filterOptions.PerformLayout();
        compareTray.ResumeLayout(false);
        compareTray.PerformLayout();
        ResumeLayout(false);
    }

    private Panel header;
    private Kerbagio.App.Controls.KButton btnNewListing;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.KLabel lblTitle;
    private Kerbagio.App.Controls.KCard filters;
    private TableLayoutPanel filterGrid;
    private Kerbagio.App.Controls.KTextField fldSearch;
    private Kerbagio.App.Controls.KTextField fldMinPrice;
    private Kerbagio.App.Controls.KTextField fldMaxPrice;
    private Kerbagio.App.Controls.KSelect selBedrooms;
    private Kerbagio.App.Controls.KSelect selSort;
    private FlowLayoutPanel filterOptions;
    private CheckBox chkHideSold;
    private CheckBox chkFavorites;
    private Kerbagio.App.Controls.KButton btnClear;
    private FlowLayoutPanel results;
    private Kerbagio.App.Controls.KCard compareTray;
    private Kerbagio.App.Controls.KButton btnCompare;
    private Kerbagio.App.Controls.KButton btnClearCompare;
    private Kerbagio.App.Controls.KLabel lblCompare;
    private System.Windows.Forms.Timer searchTimer;
}
