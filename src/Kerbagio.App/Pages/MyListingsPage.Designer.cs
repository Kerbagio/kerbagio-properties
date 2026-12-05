#nullable disable

namespace Kerbagio.App.Pages;

partial class MyListingsPage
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
        segFilter = new Kerbagio.App.Controls.KSegmented();
        btnNewListing = new Kerbagio.App.Controls.KButton();
        lblSubtitle = new Kerbagio.App.Controls.KLabel();
        lblTitle = new Kerbagio.App.Controls.KLabel();
        results = new FlowLayoutPanel();
        header.SuspendLayout();
        SuspendLayout();
        //
        // header
        //
        header.Controls.Add(segFilter);
        header.Controls.Add(btnNewListing);
        header.Controls.Add(lblSubtitle);
        header.Controls.Add(lblTitle);
        header.Dock = DockStyle.Top;
        header.Location = new Point(32, 28);
        header.Name = "header";
        header.Size = new Size(968, 136);
        header.TabIndex = 0;
        //
        // segFilter
        //
        segFilter.Location = new Point(0, 88);
        segFilter.Name = "segFilter";
        segFilter.Size = new Size(560, 38);
        segFilter.TabIndex = 1;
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
        lblSubtitle.TabIndex = 3;
        lblSubtitle.Text = "Properties you've listed, including ones still in review.";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // lblTitle
        //
        lblTitle.Location = new Point(0, 4);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 2;
        lblTitle.Text = "My listings";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // results
        //
        results.AutoScroll = true;
        results.Dock = DockStyle.Fill;
        results.Location = new Point(32, 164);
        results.Name = "results";
        results.Padding = new Padding(0, 16, 0, 0);
        results.Size = new Size(968, 608);
        results.TabIndex = 1;
        //
        // MyListingsPage
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        Controls.Add(results);
        Controls.Add(header);
        Name = "MyListingsPage";
        Padding = new Padding(32, 28, 32, 28);
        Size = new Size(1032, 800);
        header.ResumeLayout(false);
        header.PerformLayout();
        ResumeLayout(false);
    }

    private Panel header;
    private Kerbagio.App.Controls.KSegmented segFilter;
    private Kerbagio.App.Controls.KButton btnNewListing;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.KLabel lblTitle;
    private FlowLayoutPanel results;
}
