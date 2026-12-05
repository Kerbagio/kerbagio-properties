#nullable disable

namespace Kerbagio.App.Pages;

partial class ComparePage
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
        lblSubtitle = new Kerbagio.App.Controls.KLabel();
        lblTitle = new Kerbagio.App.Controls.KLabel();
        body = new Panel();
        emptyState = new Kerbagio.App.Controls.KEmptyState();
        header.SuspendLayout();
        body.SuspendLayout();
        SuspendLayout();
        //
        // header
        //
        header.Controls.Add(lblSubtitle);
        header.Controls.Add(lblTitle);
        header.Dock = DockStyle.Top;
        header.Location = new Point(32, 28);
        header.Name = "header";
        header.Size = new Size(968, 84);
        header.TabIndex = 0;
        //
        // lblSubtitle
        //
        lblSubtitle.Location = new Point(0, 44);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Side by side, with the best value in each row marked.";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // lblTitle
        //
        lblTitle.Location = new Point(0, 4);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Compare properties";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // body
        //
        body.AutoScroll = true;
        body.Controls.Add(emptyState);
        body.Dock = DockStyle.Fill;
        body.Location = new Point(32, 112);
        body.Name = "body";
        body.Size = new Size(968, 660);
        body.TabIndex = 1;
        //
        // emptyState
        //
        emptyState.Detail = "Use the compare button on up to 3 listings in Browse to see them side by side.";
        emptyState.Dock = DockStyle.Fill;
        emptyState.Glyph = "";
        emptyState.Name = "emptyState";
        emptyState.TabIndex = 0;
        emptyState.Text = "Pick properties to compare";
        //
        // ComparePage
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        Controls.Add(body);
        Controls.Add(header);
        Name = "ComparePage";
        Padding = new Padding(32, 28, 32, 28);
        Size = new Size(1032, 800);
        header.ResumeLayout(false);
        header.PerformLayout();
        body.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel header;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.KLabel lblTitle;
    private Panel body;
    private Kerbagio.App.Controls.KEmptyState emptyState;
}
