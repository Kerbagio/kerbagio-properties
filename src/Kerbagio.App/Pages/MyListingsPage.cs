using Kerbagio.App.Controls;
using Kerbagio.App.Theme;
using Kerbagio.Core.Models;

namespace Kerbagio.App.Pages;

/// <summary>The signed-in user's own listings. In v1 every user could edit and delete every listing.</summary>
public partial class MyListingsPage : PageBase
{
    private static readonly string[] Filters = ["All", "Published", "In review", "Changes requested", "Sold"];

    public MyListingsPage()
    {
        InitializeComponent();
        header.BackColor = AppTheme.Current.Background;
        segFilter.Items = Filters;
        segFilter.SelectedIndexChanged += (_, _) => RefreshData();
        btnNewListing.Click += (_, _) => Shell?.EditProperty(null);
    }

    public override void RefreshData()
    {
        var all = Services.Listings.MyListings();
        var shown = segFilter.SelectedIndex switch
        {
            1 => all.Where(p => p.Approval == ApprovalState.Approved && !p.IsSold),
            2 => all.Where(p => p.Approval == ApprovalState.Pending),
            3 => all.Where(p => p.Approval == ApprovalState.Rejected),
            4 => all.Where(p => p.IsSold),
            _ => all,
        };
        var list = shown.ToList();
        var pending = all.Count(p => p.Approval == ApprovalState.Pending);
        lblSubtitle.Text = all.Count == 0
            ? "Properties you list appear here, including ones still in review."
            : $"{all.Count} listing{(all.Count == 1 ? "" : "s")}" + (pending > 0 ? $"  ·  {pending} in review" : "");

        results.SuspendLayout();
        var old = results.Controls.Cast<Control>().ToList();
        results.Controls.Clear();
        old.ForEach(c => c.Dispose());

        foreach (var p in list)
        {
            var card = new PropertyCard { Property = p, ShowApproval = true, ResolveImage = Services.Listings.MediaPath };
            card.OpenRequested += (_, _) => Shell?.OpenProperty(p.Id);
            results.Controls.Add(card);
        }

        if (list.Count == 0)
        {
            var none = all.Count == 0;
            var empty = new KEmptyState
            {
                Text = none ? "You haven't listed anything yet" : "Nothing here",
                Detail = none
                    ? "Add your first property. An administrator reviews new listings before they're published."
                    : "No listings match this filter.",
                Glyph = Glyphs.Listings,
                Size = new Size(Math.Max(this.S(320), results.ClientSize.Width - this.S(8)), this.S(320)),
            };
            if (none)
            {
                empty.Action.Text = "New listing";
                empty.Action.Visible = true;
                empty.Action.Click += (_, _) => Shell?.EditProperty(null);
            }

            results.Controls.Add(empty);
        }

        results.ResumeLayout();
    }
}
