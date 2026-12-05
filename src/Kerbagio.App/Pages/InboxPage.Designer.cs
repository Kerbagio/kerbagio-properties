#nullable disable

namespace Kerbagio.App.Pages;

partial class InboxPage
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
        split = new TableLayoutPanel();
        listCard = new Kerbagio.App.Controls.KCard();
        list = new ListBox();
        detailCard = new Kerbagio.App.Controls.KCard();
        txtMessage = new TextBox();
        actions = new FlowLayoutPanel();
        btnReply = new Kerbagio.App.Controls.KButton();
        btnOpenListing = new Kerbagio.App.Controls.KButton();
        btnUnread = new Kerbagio.App.Controls.KButton();
        btnDelete = new Kerbagio.App.Controls.KButton();
        lblAbout = new Kerbagio.App.Controls.KLabel();
        lblFrom = new Kerbagio.App.Controls.KLabel();
        lblDate = new Kerbagio.App.Controls.KLabel();
        emptyState = new Kerbagio.App.Controls.KEmptyState();
        header.SuspendLayout();
        split.SuspendLayout();
        listCard.SuspendLayout();
        detailCard.SuspendLayout();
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
        header.Size = new Size(968, 84);
        header.TabIndex = 0;
        //
        // lblSubtitle
        //
        lblSubtitle.Location = new Point(0, 44);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Messages from people interested in your listings.";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // lblTitle
        //
        lblTitle.Location = new Point(0, 4);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Inbox";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // split
        //
        split.ColumnCount = 2;
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380F));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        split.Controls.Add(listCard, 0, 0);
        split.Controls.Add(detailCard, 1, 0);
        split.Dock = DockStyle.Fill;
        split.Location = new Point(32, 112);
        split.Name = "split";
        split.RowCount = 1;
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        split.Size = new Size(968, 660);
        split.TabIndex = 1;
        //
        // listCard
        //
        listCard.Controls.Add(list);
        listCard.Dock = DockStyle.Fill;
        listCard.Margin = new Padding(0, 0, 16, 0);
        listCard.Name = "listCard";
        listCard.Padding = new Padding(8);
        listCard.TabIndex = 0;
        //
        // list
        //
        list.BorderStyle = BorderStyle.None;
        list.Dock = DockStyle.Fill;
        list.DrawMode = DrawMode.OwnerDrawFixed;
        list.IntegralHeight = false;
        list.ItemHeight = 84;
        list.Name = "list";
        list.TabIndex = 0;
        //
        // detailCard
        //
        detailCard.Controls.Add(txtMessage);
        detailCard.Controls.Add(actions);
        detailCard.Controls.Add(lblAbout);
        detailCard.Controls.Add(lblFrom);
        detailCard.Controls.Add(lblDate);
        detailCard.Dock = DockStyle.Fill;
        detailCard.Margin = new Padding(0);
        detailCard.Name = "detailCard";
        detailCard.Size = new Size(588, 660);
        detailCard.Padding = new Padding(28, 24, 28, 24);
        detailCard.TabIndex = 1;
        //
        // txtMessage
        //
        txtMessage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtMessage.BorderStyle = BorderStyle.None;
        txtMessage.Location = new Point(28, 100);
        txtMessage.Multiline = true;
        txtMessage.Name = "txtMessage";
        txtMessage.ReadOnly = true;
        txtMessage.ScrollBars = ScrollBars.Vertical;
        txtMessage.Size = new Size(532, 460);
        txtMessage.TabIndex = 3;
        //
        // actions
        //
        actions.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        actions.Controls.Add(btnReply);
        actions.Controls.Add(btnOpenListing);
        actions.Controls.Add(btnUnread);
        actions.Controls.Add(btnDelete);
        actions.Location = new Point(28, 584);
        actions.Name = "actions";
        actions.Size = new Size(532, 48);
        actions.TabIndex = 4;
        //
        // btnReply
        //
        btnReply.AutoSize = true;
        btnReply.Glyph = "";
        btnReply.Margin = new Padding(0, 0, 8, 0);
        btnReply.Name = "btnReply";
        btnReply.Size = new Size(156, 40);
        btnReply.TabIndex = 0;
        btnReply.Text = "Reply by email";
        //
        // btnOpenListing
        //
        btnOpenListing.AutoSize = true;
        btnOpenListing.Margin = new Padding(0, 0, 8, 0);
        btnOpenListing.Name = "btnOpenListing";
        btnOpenListing.Size = new Size(120, 40);
        btnOpenListing.TabIndex = 1;
        btnOpenListing.Text = "View listing";
        btnOpenListing.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // btnUnread
        //
        btnUnread.AutoSize = true;
        btnUnread.Margin = new Padding(0, 0, 8, 0);
        btnUnread.Name = "btnUnread";
        btnUnread.Size = new Size(140, 40);
        btnUnread.TabIndex = 2;
        btnUnread.Text = "Mark as unread";
        btnUnread.Variant = Kerbagio.App.Controls.ButtonVariant.Ghost;
        //
        // btnDelete
        //
        btnDelete.AutoSize = true;
        btnDelete.Glyph = "";
        btnDelete.Margin = new Padding(0);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(100, 40);
        btnDelete.TabIndex = 3;
        btnDelete.Text = "Delete";
        btnDelete.Variant = Kerbagio.App.Controls.ButtonVariant.Ghost;
        //
        // lblAbout
        //
        lblAbout.Location = new Point(28, 58);
        lblAbout.Name = "lblAbout";
        lblAbout.TabIndex = 2;
        lblAbout.Text = "About: listing";
        lblAbout.TextStyle = Kerbagio.App.Controls.TextStyle.Accent;
        //
        // lblFrom
        //
        lblFrom.Location = new Point(28, 24);
        lblFrom.Name = "lblFrom";
        lblFrom.TabIndex = 0;
        lblFrom.Text = "Sender";
        lblFrom.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        //
        // lblDate
        //
        lblDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblDate.Location = new Point(440, 28);
        lblDate.Name = "lblDate";
        lblDate.TabIndex = 1;
        lblDate.Text = "Date";
        lblDate.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // emptyState
        //
        emptyState.Detail = "When someone contacts you about one of your listings, the message shows up here.";
        emptyState.Dock = DockStyle.Fill;
        emptyState.Glyph = "";
        emptyState.Name = "emptyState";
        emptyState.TabIndex = 2;
        emptyState.Text = "No messages yet";
        emptyState.Visible = false;
        //
        // InboxPage
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        Controls.Add(split);
        Controls.Add(emptyState);
        Controls.Add(header);
        Name = "InboxPage";
        Padding = new Padding(32, 28, 32, 28);
        Size = new Size(1032, 800);
        header.ResumeLayout(false);
        header.PerformLayout();
        split.ResumeLayout(false);
        listCard.ResumeLayout(false);
        detailCard.ResumeLayout(false);
        detailCard.PerformLayout();
        actions.ResumeLayout(false);
        actions.PerformLayout();
        ResumeLayout(false);
    }

    private Panel header;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.KLabel lblTitle;
    private TableLayoutPanel split;
    private Kerbagio.App.Controls.KCard listCard;
    private ListBox list;
    private Kerbagio.App.Controls.KCard detailCard;
    private TextBox txtMessage;
    private FlowLayoutPanel actions;
    private Kerbagio.App.Controls.KButton btnReply;
    private Kerbagio.App.Controls.KButton btnOpenListing;
    private Kerbagio.App.Controls.KButton btnUnread;
    private Kerbagio.App.Controls.KButton btnDelete;
    private Kerbagio.App.Controls.KLabel lblAbout;
    private Kerbagio.App.Controls.KLabel lblFrom;
    private Kerbagio.App.Controls.KLabel lblDate;
    private Kerbagio.App.Controls.KEmptyState emptyState;
}
