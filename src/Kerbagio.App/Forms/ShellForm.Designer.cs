#nullable disable

namespace Kerbagio.App.Forms;

partial class ShellForm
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
        sidebar = new Panel();
        nav = new FlowLayoutPanel();
        navDashboard = new Kerbagio.App.Controls.KNavButton();
        navBrowse = new Kerbagio.App.Controls.KNavButton();
        navCompare = new Kerbagio.App.Controls.KNavButton();
        navListings = new Kerbagio.App.Controls.KNavButton();
        navInbox = new Kerbagio.App.Controls.KNavButton();
        navMortgage = new Kerbagio.App.Controls.KNavButton();
        adminHeader = new Label();
        navApprovals = new Kerbagio.App.Controls.KNavButton();
        navUsers = new Kerbagio.App.Controls.KNavButton();
        navReports = new Kerbagio.App.Controls.KNavButton();
        footer = new Panel();
        navSignOut = new Kerbagio.App.Controls.KNavButton();
        userChip = new Kerbagio.App.Controls.UserChip();
        navSettings = new Kerbagio.App.Controls.KNavButton();
        brandPanel = new Panel();
        brand = new Kerbagio.App.Controls.BrandMark();
        content = new Panel();
        toast = new Kerbagio.App.Controls.KToast();
        sidebar.SuspendLayout();
        nav.SuspendLayout();
        footer.SuspendLayout();
        brandPanel.SuspendLayout();
        content.SuspendLayout();
        SuspendLayout();
        //
        // sidebar
        //
        sidebar.Controls.Add(nav);
        sidebar.Controls.Add(footer);
        sidebar.Controls.Add(brandPanel);
        sidebar.Dock = DockStyle.Left;
        sidebar.Location = new Point(0, 0);
        sidebar.Name = "sidebar";
        sidebar.Size = new Size(248, 800);
        sidebar.TabIndex = 0;
        //
        // nav
        //
        nav.AutoScroll = true;
        nav.Controls.Add(navDashboard);
        nav.Controls.Add(navBrowse);
        nav.Controls.Add(navCompare);
        nav.Controls.Add(navListings);
        nav.Controls.Add(navInbox);
        nav.Controls.Add(navMortgage);
        nav.Controls.Add(adminHeader);
        nav.Controls.Add(navApprovals);
        nav.Controls.Add(navUsers);
        nav.Controls.Add(navReports);
        nav.Dock = DockStyle.Fill;
        nav.FlowDirection = FlowDirection.TopDown;
        nav.Location = new Point(0, 96);
        nav.Name = "nav";
        nav.Padding = new Padding(0, 4, 0, 0);
        nav.Size = new Size(248, 552);
        nav.TabIndex = 1;
        nav.WrapContents = false;
        //
        // navDashboard
        //
        navDashboard.Glyph = "";
        navDashboard.Margin = new Padding(0, 0, 0, 2);
        navDashboard.Name = "navDashboard";
        navDashboard.Size = new Size(248, 44);
        navDashboard.TabIndex = 0;
        navDashboard.Text = "Dashboard";
        //
        // navBrowse
        //
        navBrowse.Glyph = "";
        navBrowse.Margin = new Padding(0, 0, 0, 2);
        navBrowse.Name = "navBrowse";
        navBrowse.Size = new Size(248, 44);
        navBrowse.TabIndex = 1;
        navBrowse.Text = "Browse properties";
        //
        // navCompare
        //
        navCompare.Glyph = "";
        navCompare.Margin = new Padding(0, 0, 0, 2);
        navCompare.Name = "navCompare";
        navCompare.Size = new Size(248, 44);
        navCompare.TabIndex = 2;
        navCompare.Text = "Compare";
        //
        // navListings
        //
        navListings.Glyph = "";
        navListings.Margin = new Padding(0, 0, 0, 2);
        navListings.Name = "navListings";
        navListings.Size = new Size(248, 44);
        navListings.TabIndex = 3;
        navListings.Text = "My listings";
        //
        // navInbox
        //
        navInbox.Glyph = "";
        navInbox.Margin = new Padding(0, 0, 0, 2);
        navInbox.Name = "navInbox";
        navInbox.Size = new Size(248, 44);
        navInbox.TabIndex = 4;
        navInbox.Text = "Inbox";
        //
        // navMortgage
        //
        navMortgage.Glyph = "";
        navMortgage.Margin = new Padding(0, 0, 0, 2);
        navMortgage.Name = "navMortgage";
        navMortgage.Size = new Size(248, 44);
        navMortgage.TabIndex = 5;
        navMortgage.Text = "Mortgage calculator";
        //
        // adminHeader
        //
        adminHeader.Font = new Font("Segoe UI Semibold", 8F);
        adminHeader.Margin = new Padding(0, 16, 0, 4);
        adminHeader.Name = "adminHeader";
        adminHeader.Padding = new Padding(24, 0, 0, 0);
        adminHeader.Size = new Size(248, 22);
        adminHeader.TabIndex = 6;
        adminHeader.Text = "ADMINISTRATION";
        adminHeader.TextAlign = ContentAlignment.MiddleLeft;
        //
        // navApprovals
        //
        navApprovals.Glyph = "";
        navApprovals.Margin = new Padding(0, 0, 0, 2);
        navApprovals.Name = "navApprovals";
        navApprovals.Size = new Size(248, 44);
        navApprovals.TabIndex = 7;
        navApprovals.Text = "Approvals";
        //
        // navUsers
        //
        navUsers.Glyph = "";
        navUsers.Margin = new Padding(0, 0, 0, 2);
        navUsers.Name = "navUsers";
        navUsers.Size = new Size(248, 44);
        navUsers.TabIndex = 8;
        navUsers.Text = "Users";
        //
        // navReports
        //
        navReports.Glyph = "";
        navReports.Margin = new Padding(0, 0, 0, 2);
        navReports.Name = "navReports";
        navReports.Size = new Size(248, 44);
        navReports.TabIndex = 9;
        navReports.Text = "Reports & sales";
        //
        // footer
        //
        footer.Controls.Add(navSignOut);
        footer.Controls.Add(userChip);
        footer.Controls.Add(navSettings);
        footer.Dock = DockStyle.Bottom;
        footer.Location = new Point(0, 648);
        footer.Name = "footer";
        footer.Padding = new Padding(0, 8, 0, 12);
        footer.Size = new Size(248, 172);
        footer.TabIndex = 2;
        //
        // navSignOut
        //
        navSignOut.Dock = DockStyle.Top;
        navSignOut.Glyph = "";
        navSignOut.Name = "navSignOut";
        navSignOut.Size = new Size(248, 44);
        navSignOut.TabIndex = 2;
        navSignOut.Text = "Sign out";
        //
        // userChip
        //
        userChip.Dock = DockStyle.Top;
        userChip.Name = "userChip";
        userChip.Size = new Size(248, 60);
        userChip.TabIndex = 1;
        //
        // navSettings
        //
        navSettings.Dock = DockStyle.Top;
        navSettings.Glyph = "";
        navSettings.Name = "navSettings";
        navSettings.Size = new Size(248, 44);
        navSettings.TabIndex = 0;
        navSettings.Text = "Settings";
        //
        // brandPanel
        //
        brandPanel.Controls.Add(brand);
        brandPanel.Dock = DockStyle.Top;
        brandPanel.Location = new Point(0, 0);
        brandPanel.Name = "brandPanel";
        brandPanel.Size = new Size(248, 96);
        brandPanel.TabIndex = 0;
        //
        // brand
        //
        brand.Location = new Point(24, 26);
        brand.Name = "brand";
        brand.Size = new Size(200, 52);
        brand.TabIndex = 0;
        //
        // content
        //
        content.Controls.Add(toast);
        content.Dock = DockStyle.Fill;
        content.Location = new Point(248, 0);
        content.Name = "content";
        content.Size = new Size(1032, 800);
        content.TabIndex = 1;
        //
        // toast
        //
        toast.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        toast.Location = new Point(680, 724);
        toast.Name = "toast";
        toast.Size = new Size(320, 52);
        toast.TabIndex = 0;
        toast.Visible = false;
        //
        // ShellForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1280, 800);
        Controls.Add(content);
        Controls.Add(sidebar);
        MinimumSize = new Size(1100, 720);
        Name = "ShellForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kerbagio Properties";
        sidebar.ResumeLayout(false);
        nav.ResumeLayout(false);
        footer.ResumeLayout(false);
        brandPanel.ResumeLayout(false);
        content.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel sidebar;
    private FlowLayoutPanel nav;
    private Kerbagio.App.Controls.KNavButton navDashboard;
    private Kerbagio.App.Controls.KNavButton navBrowse;
    private Kerbagio.App.Controls.KNavButton navCompare;
    private Kerbagio.App.Controls.KNavButton navListings;
    private Kerbagio.App.Controls.KNavButton navInbox;
    private Kerbagio.App.Controls.KNavButton navMortgage;
    private Label adminHeader;
    private Kerbagio.App.Controls.KNavButton navApprovals;
    private Kerbagio.App.Controls.KNavButton navUsers;
    private Kerbagio.App.Controls.KNavButton navReports;
    private Panel footer;
    private Kerbagio.App.Controls.KNavButton navSignOut;
    private Kerbagio.App.Controls.UserChip userChip;
    private Kerbagio.App.Controls.KNavButton navSettings;
    private Panel brandPanel;
    private Kerbagio.App.Controls.BrandMark brand;
    private Panel content;
    private Kerbagio.App.Controls.KToast toast;
}
