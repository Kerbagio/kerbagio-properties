using Kerbagio.App.Theme;
using Kerbagio.Core.Models;

namespace Kerbagio.App.Pages;

/// <summary>
/// Inquiries about the user's listings. In v1 the "Contact owner" form appended to
/// inquiries.csv and nobody ever saw the messages.
/// </summary>
public partial class InboxPage : PageBase
{
    private IReadOnlyList<Inquiry> _items = [];

    public InboxPage()
    {
        InitializeComponent();
        var p = AppTheme.Current;
        header.BackColor = p.Background;
        list.BackColor = p.Surface;
        list.ForeColor = p.Text;
        txtMessage.BackColor = p.Surface;
        txtMessage.ForeColor = p.Text;
        txtMessage.Font = new Font("Segoe UI", 11f);
        txtMessage.ScrollBars = ScrollBars.None;
        txtMessage.Resize += (_, _) => FitMessageScroll();
        list.ItemHeight = RowHeight;
        list.DrawItem += DrawItem;
        list.SelectedIndexChanged += (_, _) => ShowSelected(markRead: true);
        btnReply.Click += (_, _) => Reply();
        btnOpenListing.Click += (_, _) =>
        {
            if (Selected is { } q)
            {
                Shell?.OpenProperty(q.PropertyId);
            }
        };
        btnUnread.Click += (_, _) => ToggleRead();
        btnDelete.Click += (_, _) => Delete();
    }

    private Inquiry? Selected => list.SelectedIndex >= 0 && list.SelectedIndex < _items.Count ? _items[list.SelectedIndex] : null;

    public override void RefreshData()
    {
        var selectedId = Selected?.Id;
        _items = Services.Inquiries.Inbox();
        UpdateSubtitle();

        emptyState.Visible = _items.Count == 0;
        split.Visible = _items.Count > 0;
        list.BeginUpdate();
        list.Items.Clear();
        foreach (var i in _items)
        {
            list.Items.Add(i.Id);
        }

        list.EndUpdate();
        if (_items.Count > 0)
        {
            var index = selectedId is { } id ? _items.ToList().FindIndex(i => i.Id == id) : -1;
            list.SelectedIndex = index >= 0 ? index : 0;
        }
    }

    // Called again whenever a message changes between read and unread, so the count matches the sidebar badge.
    private void UpdateSubtitle()
    {
        var unread = _items.Count(i => !i.IsRead);
        lblSubtitle.Text = _items.Count == 0
            ? "Messages from people interested in your listings."
            : $"{_items.Count} message{(_items.Count == 1 ? "" : "s")}" + (unread > 0 ? $"  ·  {unread} unread" : "") +
              (Services.Session.IsAdmin ? "  ·  As an administrator you see messages for every listing." : "");
    }

    private void ShowSelected(bool markRead)
    {
        var q = Selected;
        if (q is null)
        {
            return;
        }

        lblFrom.Text = $"{q.Name}  <{q.Email}>";
        lblAbout.Text = "About: " + q.PropertyTitle;
        lblDate.Text = q.CreatedAt.ToLocalTime().ToString("MMM d, yyyy  h:mm tt", Fmt.Us);
        lblDate.Left = detailCard.Width - detailCard.Padding.Right - lblDate.Width;
        txtMessage.Text = q.Message.ReplaceLineEndings(Environment.NewLine);
        FitMessageScroll();

        if (markRead && !q.IsRead)
        {
            Services.Inquiries.MarkRead(q.Id);
            q.IsRead = true;
            list.Invalidate();
            UpdateSubtitle();
            Shell?.RefreshBadges();
        }

        btnUnread.Text = q.IsRead ? "Mark as unread" : "Mark as read";
    }

    private void ToggleRead()
    {
        if (Selected is not { } q)
        {
            return;
        }

        q.IsRead = !q.IsRead;
        Services.Inquiries.MarkRead(q.Id, q.IsRead);
        btnUnread.Text = q.IsRead ? "Mark as unread" : "Mark as read";
        list.Invalidate();
        UpdateSubtitle();
        Shell?.RefreshBadges();
    }

    private void Reply()
    {
        if (Selected is not { } q)
        {
            return;
        }

        var subject = Uri.EscapeDataString("Re: " + q.PropertyTitle);
        AppHost.OpenExternal($"mailto:{q.Email}?subject={subject}");
    }

    private void Delete()
    {
        if (Selected is not { } q)
        {
            return;
        }

        if (!Dialogs.Confirm(FindForm(), "Delete this message?", $"The message from {q.Name} will be removed. This can't be undone.", "Delete"))
        {
            return;
        }

        Services.Inquiries.Delete(q.Id);
        Toast("Message deleted.");
        RefreshData();
        Shell?.RefreshBadges();
    }

    /// <summary>Name, listing and preview lines, sized from the fonts so rows fit at any display scale.</summary>
    private int RowHeight =>
        this.S(24) + Fonts.BodyStrong.Height + Fonts.CaptionStrong.Height + Fonts.Caption.Height;

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        list.ItemHeight = RowHeight;
    }

    /// <summary>A scrollbar only when the message is longer than the box.</summary>
    private void FitMessageScroll()
    {
        var needed = KText.Measure(txtMessage.Text, txtMessage.Font, new Size(txtMessage.ClientSize.Width - this.S(4), 0),
            TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height;
        var bars = needed > txtMessage.ClientSize.Height ? ScrollBars.Vertical : ScrollBars.None;
        if (txtMessage.ScrollBars != bars)
        {
            txtMessage.ScrollBars = bars;
        }
    }

    private void DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= _items.Count)
        {
            return;
        }

        var q = _items[e.Index];
        var p = AppTheme.Current;
        var g = e.Graphics;
        var selected = (e.State & DrawItemState.Selected) != 0;
        var r = e.Bounds;
        using (var bg = new SolidBrush(p.Surface))
        {
            g.FillRectangle(bg, r);
        }

        AppTheme.HighQuality(g);
        var inner = new RectangleF(r.X + this.S(4), r.Y + this.S(3), r.Width - this.S(8), r.Height - this.S(6));
        if (selected)
        {
            using var path = AppTheme.RoundRect(inner, this.Sf(8));
            using var b = new SolidBrush(p.InfoSoft);
            g.FillPath(b, path);
        }

        var x = r.X + this.S(28);
        var y = r.Y + this.S(10);
        var nameFont = q.IsRead ? Fonts.Body : Fonts.BodyStrong;
        if (!q.IsRead)
        {
            using var dot = new SolidBrush(p.Accent);
            var d = this.S(8);
            g.FillEllipse(dot, r.X + this.S(12), y + ((nameFont.Height - d) / 2), d, d);
        }

        var agoWidth = this.S(96);
        KText.Draw(g, q.Name, nameFont, new Rectangle(x, y, r.Right - x - agoWidth - this.S(16), nameFont.Height), p.Text,
            TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
        KText.Draw(g, Fmt.Ago(q.CreatedAt), Fonts.Caption, new Rectangle(r.Right - agoWidth - this.S(12), y, agoWidth, nameFont.Height),
            p.TextMuted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        y += nameFont.Height + this.S(2);
        KText.Draw(g, q.PropertyTitle, Fonts.CaptionStrong, new Rectangle(x, y, r.Right - x - this.S(16), Fonts.CaptionStrong.Height),
            p.Accent, TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
        y += Fonts.CaptionStrong.Height + this.S(2);
        var preview = q.Message.ReplaceLineEndings(" ");
        KText.Draw(g, preview, Fonts.Caption, new Rectangle(x, y, r.Right - x - this.S(16), Fonts.Caption.Height), p.TextMuted,
            TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
        if (e.State.HasFlag(DrawItemState.Focus) && list.Focused)
        {
            using var path = AppTheme.RoundRect(inner, this.Sf(8));
            using var pen = new Pen(p.Focus, this.Sf(2));
            g.DrawPath(pen, path);
        }
    }
}
