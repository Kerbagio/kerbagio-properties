using Kerbagio.App.Theme;
using Kerbagio.Core.Models;

namespace Kerbagio.App.Pages;

/// <summary>Moderation queue. v1 had no review step: anything typed into the form went straight to the list.</summary>
public partial class ApprovalsPage : PageBase
{
    private static readonly string[] Filters = ["Pending", "Changes requested", "Published", "All"];
    private IReadOnlyList<Property> _rows = [];

    public ApprovalsPage()
    {
        InitializeComponent();
        header.BackColor = AppTheme.Current.Background;
        AppTheme.StyleGrid(grid);
        grid.Columns.Add("Title", "Title");
        grid.Columns.Add("Location", "Location");
        grid.Columns.Add("Owner", "Listed by");
        grid.Columns.Add("Price", "Price");
        grid.Columns.Add("Submitted", "Submitted");
        grid.Columns.Add("State", "Review state");
        grid.Columns["Title"]!.FillWeight = 180;
        grid.Columns["Price"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        segFilter.Items = Filters;
        segFilter.SelectedIndexChanged += (_, _) => RefreshData();
        grid.CellDoubleClick += (_, e) => OpenSelected();
        grid.SelectionChanged += (_, _) => UpdateButtons();
        btnOpen.Click += (_, _) => OpenSelected();
        btnApprove.Click += (_, _) => SetApproval(ApprovalState.Approved);
        btnReject.Click += (_, _) => SetApproval(ApprovalState.Rejected);
        grid.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                OpenSelected();
                e.Handled = true;
            }
        };
    }

    private Property? Selected => grid.CurrentRow is { Index: >= 0 } r && r.Index < _rows.Count ? _rows[r.Index] : null;

    public override void RefreshData()
    {
        var approval = segFilter.SelectedIndex switch
        {
            0 => ApprovalState.Pending,
            1 => ApprovalState.Rejected,
            2 => ApprovalState.Approved,
            _ => (ApprovalState?)null,
        };
        _rows = Services.Listings.AllListings(new PropertyQuery { Approval = approval });
        var pending = segFilter.SelectedIndex == 0 ? _rows.Count
            : Services.Listings.AllListings(new PropertyQuery { Approval = ApprovalState.Pending }).Count;
        lblSubtitle.Text = pending == 0
            ? "Nothing is waiting for review."
            : $"{pending} listing{(pending == 1 ? " is" : "s are")} waiting for review. They're hidden from Browse until published.";

        grid.Rows.Clear();
        foreach (var p in _rows)
        {
            grid.Rows.Add(p.Title, p.Location, p.OwnerName, Fmt.Money(p.Price), Fmt.Date(p.CreatedAt.ToLocalTime()),
                Fmt.Approval(p.Approval));
        }

        emptyState.Visible = _rows.Count == 0;
        gridCard.Visible = _rows.Count > 0;
        emptyState.Text = segFilter.SelectedIndex == 0 ? "You're all caught up" : "Nothing here";
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        var p = Selected;
        btnApprove.Enabled = p is not null && p.Approval != ApprovalState.Approved;
        btnReject.Enabled = p is not null && p.Approval != ApprovalState.Rejected;
        btnOpen.Enabled = p is not null;
    }

    private void OpenSelected()
    {
        if (Selected is { } p)
        {
            Shell?.OpenProperty(p.Id);
        }
    }

    private void SetApproval(ApprovalState state)
    {
        if (Selected is not { } p)
        {
            return;
        }

        if (state == ApprovalState.Rejected)
        {
            using var form = new Forms.RequestChangesForm(p);
            if (form.ShowDialog(FindForm()) != DialogResult.OK)
            {
                return;
            }
        }
        else
        {
            Services.Listings.SetApproval(p.Id, state);
        }

        Toast(state == ApprovalState.Approved
            ? $"\"{p.Title}\" is now published."
            : $"Changes requested for \"{p.Title}\". The owner can edit and resubmit it.");
        RefreshData();
        Shell?.RefreshBadges();
    }
}
