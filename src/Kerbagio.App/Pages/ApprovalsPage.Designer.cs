#nullable disable

namespace Kerbagio.App.Pages;

partial class ApprovalsPage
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
        lblSubtitle = new Kerbagio.App.Controls.KLabel();
        lblTitle = new Kerbagio.App.Controls.KLabel();
        gridCard = new Kerbagio.App.Controls.KCard();
        grid = new DataGridView();
        actions = new FlowLayoutPanel();
        btnApprove = new Kerbagio.App.Controls.KButton();
        btnReject = new Kerbagio.App.Controls.KButton();
        btnOpen = new Kerbagio.App.Controls.KButton();
        emptyState = new Kerbagio.App.Controls.KEmptyState();
        header.SuspendLayout();
        gridCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        actions.SuspendLayout();
        SuspendLayout();
        //
        // header
        //
        header.Controls.Add(segFilter);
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
        segFilter.Size = new Size(480, 38);
        segFilter.TabIndex = 0;
        //
        // lblSubtitle
        //
        lblSubtitle.Location = new Point(0, 44);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.TabIndex = 2;
        lblSubtitle.Text = "Review new listings before they appear in Browse.";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // lblTitle
        //
        lblTitle.Location = new Point(0, 4);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Approvals";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // gridCard
        //
        gridCard.Controls.Add(grid);
        gridCard.Controls.Add(actions);
        gridCard.Dock = DockStyle.Fill;
        gridCard.Location = new Point(32, 164);
        gridCard.Name = "gridCard";
        gridCard.Padding = new Padding(12);
        gridCard.Size = new Size(968, 608);
        gridCard.TabIndex = 1;
        //
        // grid
        //
        grid.Dock = DockStyle.Fill;
        grid.Name = "grid";
        grid.TabIndex = 0;
        //
        // actions
        //
        actions.Controls.Add(btnApprove);
        actions.Controls.Add(btnReject);
        actions.Controls.Add(btnOpen);
        actions.Dock = DockStyle.Bottom;
        actions.Name = "actions";
        actions.Padding = new Padding(4, 12, 0, 0);
        actions.Size = new Size(944, 60);
        actions.TabIndex = 1;
        //
        // btnApprove
        //
        btnApprove.AutoSize = true;
        btnApprove.Glyph = "";
        btnApprove.Margin = new Padding(0, 0, 8, 0);
        btnApprove.Name = "btnApprove";
        btnApprove.Size = new Size(120, 40);
        btnApprove.TabIndex = 0;
        btnApprove.Text = "Publish";
        //
        // btnReject
        //
        btnReject.AutoSize = true;
        btnReject.Margin = new Padding(0, 0, 8, 0);
        btnReject.Name = "btnReject";
        btnReject.Size = new Size(160, 40);
        btnReject.TabIndex = 1;
        btnReject.Text = "Request changes";
        btnReject.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // btnOpen
        //
        btnOpen.AutoSize = true;
        btnOpen.Margin = new Padding(0);
        btnOpen.Name = "btnOpen";
        btnOpen.Size = new Size(110, 40);
        btnOpen.TabIndex = 2;
        btnOpen.Text = "Open listing";
        btnOpen.Variant = Kerbagio.App.Controls.ButtonVariant.Ghost;
        //
        // emptyState
        //
        emptyState.Detail = "New listings from members will appear here for review.";
        emptyState.Dock = DockStyle.Fill;
        emptyState.Glyph = "";
        emptyState.Name = "emptyState";
        emptyState.TabIndex = 2;
        emptyState.Text = "You're all caught up";
        emptyState.Visible = false;
        //
        // ApprovalsPage
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        Controls.Add(gridCard);
        Controls.Add(emptyState);
        Controls.Add(header);
        Name = "ApprovalsPage";
        Padding = new Padding(32, 28, 32, 28);
        Size = new Size(1032, 800);
        header.ResumeLayout(false);
        header.PerformLayout();
        gridCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        actions.ResumeLayout(false);
        actions.PerformLayout();
        ResumeLayout(false);
    }

    private Panel header;
    private Kerbagio.App.Controls.KSegmented segFilter;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.KLabel lblTitle;
    private Kerbagio.App.Controls.KCard gridCard;
    private DataGridView grid;
    private FlowLayoutPanel actions;
    private Kerbagio.App.Controls.KButton btnApprove;
    private Kerbagio.App.Controls.KButton btnReject;
    private Kerbagio.App.Controls.KButton btnOpen;
    private Kerbagio.App.Controls.KEmptyState emptyState;
}
