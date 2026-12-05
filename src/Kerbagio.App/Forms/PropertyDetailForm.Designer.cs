#nullable disable

namespace Kerbagio.App.Forms;

partial class PropertyDetailForm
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
        left = new FlowLayoutPanel();
        viewer = new Kerbagio.App.Controls.PhotoViewer();
        lblAboutHeader = new Kerbagio.App.Controls.KLabel();
        lblDescription = new Kerbagio.App.Controls.KLabel();
        lblDocsHeader = new Kerbagio.App.Controls.KLabel();
        docs = new FlowLayoutPanel();
        card = new Kerbagio.App.Controls.KCard();
        stack = new FlowLayoutPanel();
        badges = new FlowLayoutPanel();
        badgeStatus = new Kerbagio.App.Controls.KBadge();
        badgeApproval = new Kerbagio.App.Controls.KBadge();
        lblTitle = new Kerbagio.App.Controls.KLabel();
        lblLocation = new Kerbagio.App.Controls.KLabel();
        lblPrice = new Kerbagio.App.Controls.KLabel();
        lblPricePerM2 = new Kerbagio.App.Controls.KLabel();
        facts = new TableLayoutPanel();
        lblBeds = new Kerbagio.App.Controls.KLabel();
        lblBaths = new Kerbagio.App.Controls.KLabel();
        lblSize = new Kerbagio.App.Controls.KLabel();
        lblYear = new Kerbagio.App.Controls.KLabel();
        lblOwner = new Kerbagio.App.Controls.KLabel();
        btnContact = new Kerbagio.App.Controls.KButton();
        quick = new FlowLayoutPanel();
        btnFavorite = new Kerbagio.App.Controls.KButton();
        btnCompare = new Kerbagio.App.Controls.KButton();
        btnMortgage = new Kerbagio.App.Controls.KButton();
        lblManage = new Kerbagio.App.Controls.KLabel();
        manage = new FlowLayoutPanel();
        btnEdit = new Kerbagio.App.Controls.KButton();
        btnSold = new Kerbagio.App.Controls.KButton();
        btnDelete = new Kerbagio.App.Controls.KButton();
        lblModerate = new Kerbagio.App.Controls.KLabel();
        moderate = new FlowLayoutPanel();
        btnApprove = new Kerbagio.App.Controls.KButton();
        btnReject = new Kerbagio.App.Controls.KButton();
        layout.SuspendLayout();
        left.SuspendLayout();
        card.SuspendLayout();
        stack.SuspendLayout();
        badges.SuspendLayout();
        facts.SuspendLayout();
        quick.SuspendLayout();
        manage.SuspendLayout();
        moderate.SuspendLayout();
        SuspendLayout();
        //
        // layout
        //
        layout.ColumnCount = 2;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420F));
        layout.Controls.Add(left, 0, 0);
        layout.Controls.Add(card, 1, 0);
        layout.Dock = DockStyle.Fill;
        layout.Location = new Point(24, 24);
        layout.Name = "layout";
        layout.RowCount = 1;
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.Size = new Size(1072, 712);
        layout.TabIndex = 0;
        //
        // left
        //
        left.AutoScroll = true;
        left.Controls.Add(viewer);
        left.Controls.Add(lblAboutHeader);
        left.Controls.Add(lblDescription);
        left.Controls.Add(lblDocsHeader);
        left.Controls.Add(docs);
        left.Dock = DockStyle.Fill;
        left.FlowDirection = FlowDirection.TopDown;
        left.Margin = new Padding(0, 0, 24, 0);
        left.Name = "left";
        left.TabIndex = 0;
        left.WrapContents = false;
        //
        // viewer
        //
        viewer.Margin = new Padding(0, 0, 0, 20);
        viewer.Name = "viewer";
        viewer.Size = new Size(620, 470);
        viewer.TabIndex = 0;
        //
        // lblAboutHeader
        //
        lblAboutHeader.Margin = new Padding(0, 0, 0, 8);
        lblAboutHeader.Name = "lblAboutHeader";
        lblAboutHeader.TabIndex = 1;
        lblAboutHeader.Text = "About this property";
        lblAboutHeader.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        //
        // lblDescription
        //
        lblDescription.Margin = new Padding(0, 0, 0, 20);
        lblDescription.MaximumSize = new Size(620, 0);
        lblDescription.Name = "lblDescription";
        lblDescription.TabIndex = 2;
        lblDescription.Text = "Description";
        //
        // lblDocsHeader
        //
        lblDocsHeader.Margin = new Padding(0, 0, 0, 8);
        lblDocsHeader.Name = "lblDocsHeader";
        lblDocsHeader.TabIndex = 3;
        lblDocsHeader.Text = "Documents";
        lblDocsHeader.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        //
        // docs
        //
        docs.AutoSize = true;
        docs.FlowDirection = FlowDirection.TopDown;
        docs.Margin = new Padding(0);
        docs.Name = "docs";
        docs.Size = new Size(0, 0);
        docs.TabIndex = 4;
        docs.WrapContents = false;
        //
        // card
        //
        card.Controls.Add(stack);
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(0);
        card.Name = "card";
        card.Padding = new Padding(24);
        card.TabIndex = 1;
        //
        // stack
        //
        stack.AutoScroll = true;
        stack.Controls.Add(badges);
        stack.Controls.Add(lblTitle);
        stack.Controls.Add(lblLocation);
        stack.Controls.Add(lblPrice);
        stack.Controls.Add(lblPricePerM2);
        stack.Controls.Add(facts);
        stack.Controls.Add(lblOwner);
        stack.Controls.Add(btnContact);
        stack.Controls.Add(quick);
        stack.Controls.Add(lblManage);
        stack.Controls.Add(manage);
        stack.Controls.Add(lblModerate);
        stack.Controls.Add(moderate);
        stack.Dock = DockStyle.Fill;
        stack.FlowDirection = FlowDirection.TopDown;
        stack.Name = "stack";
        stack.TabIndex = 0;
        stack.WrapContents = false;
        //
        // badges
        //
        badges.AutoSize = true;
        badges.Controls.Add(badgeStatus);
        badges.Controls.Add(badgeApproval);
        badges.Margin = new Padding(0, 0, 0, 12);
        badges.Name = "badges";
        badges.TabIndex = 0;
        //
        // badgeStatus
        //
        badgeStatus.Margin = new Padding(0, 0, 8, 0);
        badgeStatus.Name = "badgeStatus";
        badgeStatus.Size = new Size(80, 24);
        badgeStatus.TabIndex = 0;
        badgeStatus.Text = "Available";
        //
        // badgeApproval
        //
        badgeApproval.Margin = new Padding(0);
        badgeApproval.Name = "badgeApproval";
        badgeApproval.Size = new Size(110, 24);
        badgeApproval.TabIndex = 1;
        badgeApproval.Text = "Pending review";
        //
        // lblTitle
        //
        lblTitle.Margin = new Padding(0, 0, 0, 4);
        lblTitle.MaximumSize = new Size(360, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Title";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // lblLocation
        //
        lblLocation.Margin = new Padding(0, 0, 0, 16);
        lblLocation.MaximumSize = new Size(360, 0);
        lblLocation.Name = "lblLocation";
        lblLocation.TabIndex = 2;
        lblLocation.Text = "Location";
        lblLocation.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // lblPrice
        //
        lblPrice.Margin = new Padding(0);
        lblPrice.Name = "lblPrice";
        lblPrice.TabIndex = 3;
        lblPrice.Text = "$0";
        lblPrice.TextStyle = Kerbagio.App.Controls.TextStyle.Display;
        //
        // lblPricePerM2
        //
        lblPricePerM2.Margin = new Padding(0, 0, 0, 16);
        lblPricePerM2.Name = "lblPricePerM2";
        lblPricePerM2.TabIndex = 4;
        lblPricePerM2.Text = "$0 per m²";
        lblPricePerM2.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // facts
        //
        facts.ColumnCount = 2;
        facts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        facts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        facts.Controls.Add(lblBeds, 0, 0);
        facts.Controls.Add(lblBaths, 1, 0);
        facts.Controls.Add(lblSize, 0, 1);
        facts.Controls.Add(lblYear, 1, 1);
        facts.Margin = new Padding(0, 0, 0, 12);
        facts.Name = "facts";
        facts.RowCount = 2;
        facts.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        facts.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        facts.Size = new Size(360, 64);
        facts.TabIndex = 5;
        //
        // lblBeds
        //
        lblBeds.Name = "lblBeds";
        lblBeds.Text = "Bedrooms";
        lblBeds.TextStyle = Kerbagio.App.Controls.TextStyle.BodyStrong;
        //
        // lblBaths
        //
        lblBaths.Name = "lblBaths";
        lblBaths.Text = "Bathrooms";
        lblBaths.TextStyle = Kerbagio.App.Controls.TextStyle.BodyStrong;
        //
        // lblSize
        //
        lblSize.Name = "lblSize";
        lblSize.Text = "Size";
        lblSize.TextStyle = Kerbagio.App.Controls.TextStyle.BodyStrong;
        //
        // lblYear
        //
        lblYear.Name = "lblYear";
        lblYear.Text = "Year";
        lblYear.TextStyle = Kerbagio.App.Controls.TextStyle.BodyStrong;
        //
        // lblOwner
        //
        lblOwner.Margin = new Padding(0, 0, 0, 20);
        lblOwner.MaximumSize = new Size(360, 0);
        lblOwner.Name = "lblOwner";
        lblOwner.TabIndex = 6;
        lblOwner.Text = "Listed by";
        lblOwner.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // btnContact
        //
        btnContact.Glyph = "";
        btnContact.Margin = new Padding(0, 0, 0, 10);
        btnContact.Name = "btnContact";
        btnContact.Size = new Size(360, 44);
        btnContact.TabIndex = 7;
        btnContact.Text = "Contact the owner";
        //
        // quick
        //
        quick.AutoSize = true;
        quick.Controls.Add(btnFavorite);
        quick.Controls.Add(btnCompare);
        quick.Controls.Add(btnMortgage);
        quick.Margin = new Padding(0, 0, 0, 16);
        quick.Name = "quick";
        quick.TabIndex = 8;
        //
        // btnFavorite
        //
        btnFavorite.AutoSize = true;
        btnFavorite.Glyph = "";
        btnFavorite.Margin = new Padding(0, 0, 8, 0);
        btnFavorite.Name = "btnFavorite";
        btnFavorite.Size = new Size(90, 40);
        btnFavorite.TabIndex = 0;
        btnFavorite.Text = "Save";
        btnFavorite.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // btnCompare
        //
        btnCompare.AutoSize = true;
        btnCompare.Glyph = "";
        btnCompare.Margin = new Padding(0, 0, 8, 0);
        btnCompare.Name = "btnCompare";
        btnCompare.Size = new Size(110, 40);
        btnCompare.TabIndex = 1;
        btnCompare.Text = "Compare";
        btnCompare.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // btnMortgage
        //
        btnMortgage.AutoSize = true;
        btnMortgage.Glyph = "";
        btnMortgage.Margin = new Padding(0);
        btnMortgage.Name = "btnMortgage";
        btnMortgage.Size = new Size(110, 40);
        btnMortgage.TabIndex = 2;
        btnMortgage.Text = "Mortgage";
        btnMortgage.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // lblManage
        //
        lblManage.Margin = new Padding(0, 4, 0, 8);
        lblManage.Name = "lblManage";
        lblManage.TabIndex = 9;
        lblManage.Text = "MANAGE";
        lblManage.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // manage
        //
        manage.AutoSize = true;
        manage.Controls.Add(btnEdit);
        manage.Controls.Add(btnSold);
        manage.Controls.Add(btnDelete);
        manage.Margin = new Padding(0, 0, 0, 16);
        manage.Name = "manage";
        manage.TabIndex = 10;
        //
        // btnEdit
        //
        btnEdit.AutoSize = true;
        btnEdit.Glyph = "";
        btnEdit.Margin = new Padding(0, 0, 8, 0);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(80, 40);
        btnEdit.TabIndex = 0;
        btnEdit.Text = "Edit";
        btnEdit.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // btnSold
        //
        btnSold.AutoSize = true;
        btnSold.Glyph = "";
        btnSold.Margin = new Padding(0, 0, 8, 0);
        btnSold.Name = "btnSold";
        btnSold.Size = new Size(120, 40);
        btnSold.TabIndex = 1;
        btnSold.Text = "Mark as sold";
        btnSold.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // btnDelete
        //
        btnDelete.AutoSize = true;
        btnDelete.Glyph = "";
        btnDelete.Margin = new Padding(0);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(90, 40);
        btnDelete.TabIndex = 2;
        btnDelete.Text = "Delete";
        btnDelete.Variant = Kerbagio.App.Controls.ButtonVariant.Ghost;
        //
        // lblModerate
        //
        lblModerate.Margin = new Padding(0, 4, 0, 8);
        lblModerate.Name = "lblModerate";
        lblModerate.TabIndex = 11;
        lblModerate.Text = "REVIEW";
        lblModerate.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // moderate
        //
        moderate.AutoSize = true;
        moderate.Controls.Add(btnApprove);
        moderate.Controls.Add(btnReject);
        moderate.Margin = new Padding(0);
        moderate.Name = "moderate";
        moderate.TabIndex = 12;
        //
        // btnApprove
        //
        btnApprove.AutoSize = true;
        btnApprove.Glyph = "";
        btnApprove.Margin = new Padding(0, 0, 8, 0);
        btnApprove.Name = "btnApprove";
        btnApprove.Size = new Size(100, 40);
        btnApprove.TabIndex = 0;
        btnApprove.Text = "Publish";
        btnApprove.Variant = Kerbagio.App.Controls.ButtonVariant.Accent;
        //
        // btnReject
        //
        btnReject.AutoSize = true;
        btnReject.Margin = new Padding(0);
        btnReject.Name = "btnReject";
        btnReject.Size = new Size(150, 40);
        btnReject.TabIndex = 1;
        btnReject.Text = "Request changes";
        btnReject.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // PropertyDetailForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1120, 760);
        Controls.Add(layout);
        MinimizeBox = false;
        MinimumSize = new Size(960, 640);
        Name = "PropertyDetailForm";
        Padding = new Padding(24);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Listing";
        layout.ResumeLayout(false);
        left.ResumeLayout(false);
        left.PerformLayout();
        card.ResumeLayout(false);
        stack.ResumeLayout(false);
        stack.PerformLayout();
        badges.ResumeLayout(false);
        facts.ResumeLayout(false);
        facts.PerformLayout();
        quick.ResumeLayout(false);
        quick.PerformLayout();
        manage.ResumeLayout(false);
        manage.PerformLayout();
        moderate.ResumeLayout(false);
        moderate.PerformLayout();
        ResumeLayout(false);
    }

    private TableLayoutPanel layout;
    private FlowLayoutPanel left;
    private Kerbagio.App.Controls.PhotoViewer viewer;
    private Kerbagio.App.Controls.KLabel lblAboutHeader;
    private Kerbagio.App.Controls.KLabel lblDescription;
    private Kerbagio.App.Controls.KLabel lblDocsHeader;
    private FlowLayoutPanel docs;
    private Kerbagio.App.Controls.KCard card;
    private FlowLayoutPanel stack;
    private FlowLayoutPanel badges;
    private Kerbagio.App.Controls.KBadge badgeStatus;
    private Kerbagio.App.Controls.KBadge badgeApproval;
    private Kerbagio.App.Controls.KLabel lblTitle;
    private Kerbagio.App.Controls.KLabel lblLocation;
    private Kerbagio.App.Controls.KLabel lblPrice;
    private Kerbagio.App.Controls.KLabel lblPricePerM2;
    private TableLayoutPanel facts;
    private Kerbagio.App.Controls.KLabel lblBeds;
    private Kerbagio.App.Controls.KLabel lblBaths;
    private Kerbagio.App.Controls.KLabel lblSize;
    private Kerbagio.App.Controls.KLabel lblYear;
    private Kerbagio.App.Controls.KLabel lblOwner;
    private Kerbagio.App.Controls.KButton btnContact;
    private FlowLayoutPanel quick;
    private Kerbagio.App.Controls.KButton btnFavorite;
    private Kerbagio.App.Controls.KButton btnCompare;
    private Kerbagio.App.Controls.KButton btnMortgage;
    private Kerbagio.App.Controls.KLabel lblManage;
    private FlowLayoutPanel manage;
    private Kerbagio.App.Controls.KButton btnEdit;
    private Kerbagio.App.Controls.KButton btnSold;
    private Kerbagio.App.Controls.KButton btnDelete;
    private Kerbagio.App.Controls.KLabel lblModerate;
    private FlowLayoutPanel moderate;
    private Kerbagio.App.Controls.KButton btnApprove;
    private Kerbagio.App.Controls.KButton btnReject;
}
