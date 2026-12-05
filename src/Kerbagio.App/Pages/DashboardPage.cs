using Kerbagio.App.Controls;
using Kerbagio.App.Forms;
using Kerbagio.App.Theme;
using Kerbagio.Core.Models;

namespace Kerbagio.App.Pages;

public partial class DashboardPage : PageBase
{
    public DashboardPage()
    {
        InitializeComponent();
        recentList.Resize += (_, _) => FitRecent();
        header.BackColor = AppTheme.Current.Background;
        btnNewListing.Click += (_, _) => Shell?.EditProperty(null);
        btnBrowseAll.Click += (_, _) => Shell?.Navigate(PageKey.Browse);
    }

    public override void RefreshData()
    {
        var user = Services.Session.RequireUser();
        var hour = DateTime.Now.Hour;
        var greeting = hour < 12 ? "Good morning" : hour < 18 ? "Good afternoon" : "Good evening";
        lblTitle.Text = $"{greeting}, {FirstName(user.DisplayName)}";
        lblSubtitle.Text = DateTime.Now.ToString("dddd, MMMM d", Fmt.Us) +
            (user.IsAdmin ? "  ·  Platform overview" : "  ·  The market at a glance");

        var stats = Services.Reports.Dashboard();
        tile1.Value = stats.ActiveListings.ToString("#,0", Fmt.Us);
        tile1.Caption = "Published and available";
        tile2.Value = stats.PendingApproval.ToString("#,0", Fmt.Us);
        tile2.Caption = user.IsAdmin ? "Waiting for your review" : "Your listings in review";
        tile3.Value = stats.SoldListings.ToString("#,0", Fmt.Us);
        tile3.Caption = "Marked as sold";
        if (user.IsAdmin)
        {
            tile4.Label = "Sales volume";
            tile4.Value = CompactMoney(stats.SalesVolume);
            tile4.Caption = "All recorded sales";
        }
        else
        {
            tile4.Label = "Average price per m²";
            tile4.Value = stats.AveragePricePerM2 > 0 ? Fmt.Money(stats.AveragePricePerM2) : "—";
            tile4.Caption = "Across available listings";
        }

        chart.Items = stats.ByStatus
            .Select(s => new BarItem(Fmt.Status(s.Status), s.Count, s.Count.ToString(Fmt.Us)))
            .ToList();

        recentList.SuspendLayout();
        foreach (Control c in recentList.Controls)
        {
            c.Dispose();
        }

        recentList.Controls.Clear();
        var favorites = Services.Listings.FavoriteIds();
        foreach (var p in stats.Recent)
        {
            var card = new PropertyCard
            {
                Property = p,
                ResolveImage = Services.Listings.MediaPath,
                IsFavorite = favorites.Contains(p.Id),
                IsCompared = Shell?.Compare.Contains(p.Id) == true,
                Size = this.S(new Size(PropertyCard.CardWidth - 30, PropertyCard.CardHeight)),
            };
            card.OpenRequested += (_, _) => Shell?.OpenProperty(p.Id);
            card.FavoriteToggled += (_, _) =>
            {
                card.IsFavorite = !card.IsFavorite;
                Services.Listings.SetFavorite(p.Id, card.IsFavorite);
            };
            card.CompareToggled += (_, _) =>
            {
                if (Shell?.Compare.Toggle(p.Id) == false)
                {
                    Toast("You can compare up to 3 properties.", ToastKind.Info);
                }

                card.IsCompared = Shell?.Compare.Contains(p.Id) == true;
            };
            recentList.Controls.Add(card);
        }

        if (stats.Recent.Count == 0)
        {
            var empty = new KEmptyState
            {
                Text = "No listings yet",
                Detail = "Be the first: add a property and it will show up here.",
                Glyph = Glyphs.Home,
                Size = new Size(Math.Max(this.S(300), recentList.Width - this.S(24)), this.S(300)),
            };
            empty.Action.Text = "New listing";
            empty.Action.Visible = true;
            empty.Action.Click += (_, _) => Shell?.EditProperty(null);
            recentList.Controls.Add(empty);
        }

        recentList.ResumeLayout();
        FitRecent();
    }

    /// <summary>Show only the newest cards that fit completely; no scrollbar, no half-cut card.</summary>
    private void FitRecent()
    {
        var cards = recentList.Controls.OfType<PropertyCard>().ToList();
        if (cards.Count == 0)
        {
            return;
        }

        // As many columns as fit at a minimum card width, then stretch the cards to fill the row.
        var gap = cards[0].Margin.Right;
        var width = recentList.ClientSize.Width;
        var columns = Math.Max(1, width / (this.S(240) + gap));
        var cardWidth = (width / columns) - gap - 1; // FlowLayout counts every card's right margin
        var cellHeight = cards[0].Height + cards[0].Margin.Vertical;
        var rows = Math.Max(1, (recentList.ClientSize.Height + cards[0].Margin.Bottom) / cellHeight);
        recentList.SuspendLayout();
        for (var i = 0; i < cards.Count; i++)
        {
            cards[i].Width = cardWidth;
            cards[i].Visible = i < columns * rows;
        }

        recentList.ResumeLayout();
    }

    private static string FirstName(string name) => name.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? name;

    private static string CompactMoney(decimal v) => v switch
    {
        >= 1_000_000m => "$" + (v / 1_000_000m).ToString("0.##", Fmt.Us) + "M",
        >= 10_000m => "$" + (v / 1_000m).ToString("0.#", Fmt.Us) + "K",
        _ => Fmt.Money(v),
    };
}
