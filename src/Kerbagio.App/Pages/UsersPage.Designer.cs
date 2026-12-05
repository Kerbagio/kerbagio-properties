#nullable disable

namespace Kerbagio.App.Pages;

partial class UsersPage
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
        gridCard = new Kerbagio.App.Controls.KCard();
        grid = new DataGridView();
        actions = new FlowLayoutPanel();
        btnRole = new Kerbagio.App.Controls.KButton();
        btnDelete = new Kerbagio.App.Controls.KButton();
        header.SuspendLayout();
        gridCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        actions.SuspendLayout();
        SuspendLayout();
        //
        // header
        //
        header.Controls.Add(lblSubtitle);
        header.Controls.Add(lblTitle);
        header.Dock = DockStyle.Top;
        header.Location = new Point(32, 28);
        header.Name = "header";
        header.Size = new Size(968, 92);
        header.TabIndex = 0;
        //
        // lblSubtitle
        //
        lblSubtitle.Location = new Point(0, 44);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Accounts on this computer.";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // lblTitle
        //
        lblTitle.Location = new Point(0, 4);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Users";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // gridCard
        //
        gridCard.Controls.Add(grid);
        gridCard.Controls.Add(actions);
        gridCard.Dock = DockStyle.Fill;
        gridCard.Location = new Point(32, 120);
        gridCard.Name = "gridCard";
        gridCard.Padding = new Padding(12);
        gridCard.Size = new Size(968, 652);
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
        actions.Controls.Add(btnRole);
        actions.Controls.Add(btnDelete);
        actions.Dock = DockStyle.Bottom;
        actions.Name = "actions";
        actions.Padding = new Padding(4, 12, 0, 0);
        actions.Size = new Size(944, 60);
        actions.TabIndex = 1;
        //
        // btnRole
        //
        btnRole.AutoSize = true;
        btnRole.Margin = new Padding(0, 0, 8, 0);
        btnRole.Name = "btnRole";
        btnRole.Size = new Size(150, 40);
        btnRole.TabIndex = 0;
        btnRole.Text = "Make administrator";
        btnRole.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // btnDelete
        //
        btnDelete.AutoSize = true;
        btnDelete.Glyph = "";
        btnDelete.Margin = new Padding(0);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(140, 40);
        btnDelete.TabIndex = 1;
        btnDelete.Text = "Delete account";
        btnDelete.Variant = Kerbagio.App.Controls.ButtonVariant.Ghost;
        //
        // UsersPage
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        Controls.Add(gridCard);
        Controls.Add(header);
        Name = "UsersPage";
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
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.KLabel lblTitle;
    private Kerbagio.App.Controls.KCard gridCard;
    private DataGridView grid;
    private FlowLayoutPanel actions;
    private Kerbagio.App.Controls.KButton btnRole;
    private Kerbagio.App.Controls.KButton btnDelete;
}
