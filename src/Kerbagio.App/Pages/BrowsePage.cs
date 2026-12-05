using Kerbagio.App.Controls;
using Kerbagio.App.Forms;
using Kerbagio.App.Theme;
using Kerbagio.Core.Models;
using PropertySort = Kerbagio.Core.Models.PropertySort;

namespace Kerbagio.App.Pages;

public partial class BrowsePage : PageBase
{
    private bool _loading;

    public BrowsePage()
    {
        InitializeComponent();
        var p = AppTheme.Current;
        header.BackColor = p.Background;
        foreach (var chk in new[] { chkHideSold, chkFavorites })
        {
            chk.ForeColor = p.Text;
            chk.Font = Fonts.Body;
            chk.CheckedChanged += (_, _) => Reload();
        }

        selBedrooms.SetItems(
        [
            new Choice<int?>("Any", null),
            new Choice<int?>("1+", 1),
            new Choice<int?>("2+", 2),
            new Choice<int?>("3+", 3),
            new Choice<int?>("4+", 4),
            new Choice<int?>("5+", 5),
        ]);
        selSort.SetItems(
        [
            new Choice<PropertySort>("Newest first", PropertySort.Newest),
            new Choice<PropertySort>("Price: low to high", PropertySort.PriceLowToHigh),
            new Choice<PropertySort>("Price: high to low", PropertySort.PriceHighToLow),
            new Choice<PropertySort>("Largest first", PropertySort.SizeLargest),
            new Choice<PropertySort>("Best price per m²", PropertySort.PricePerM2Lowest),
        ]);

        selBedrooms.SelectedIndexChanged += (_, _) => Reload();
        selSort.SelectedIndexChanged += (_, _) => Reload();
        foreach (var f in new[] { fldSearch, fldMinPrice, fldMaxPrice })
        {
            f.TextChanged += (_, _) =>
            {
                searchTimer.Stop();
                searchTimer.Start(); // debounce typing
            };
        }

        searchTimer.Tick += (_, _) =>
        {
            searchTimer.Stop();
            Reload();
        };
        btnClear.Click += (_, _) => ClearFilters();
        btnNewListing.Click += (_, _) => Shell?.EditProperty(null);
        btnCompare.Click += (_, _) => Shell?.Navigate(PageKey.Compare);
        btnClearCompare.Click += (_, _) => Shell?.Compare.Clear();
        results.Resize += (_, _) => CenterEmptyState();
    }

    public void FocusSearch() => fldSearch.Focus();

    public void ShowFavorites()
    {
        chkFavorites.Checked = true;
    }

    public override void RefreshData()
    {
        if (Shell is { } shell)
        {
            shell.Compare.Changed -= OnCompareChanged;
            shell.Compare.Changed += OnCompareChanged;
        }

        Reload();
        UpdateCompareTray();
    }

    private void OnCompareChanged(object? sender, EventArgs e)
    {
        UpdateCompareTray();
        foreach (var card in results.Controls.OfType<PropertyCard>())
        {
            card.IsCompared = Shell?.Compare.Contains(card.Property!.Id) == true;
        }
    }

    private void UpdateCompareTray()
    {
        var count = Shell?.Compare.Count ?? 0;
        compareTray.Visible = count > 0;
        lblCompare.Text = $"{count} of 3 selected to compare";
        btnCompare.Enabled = count >= 2;
    }

    private PropertyQuery BuildQuery()
    {
        var q = new PropertyQuery
        {
            Text = fldSearch.Text.Trim().Length > 0 ? fldSearch.Text.Trim() : null,
            MinBedrooms = (selBedrooms.SelectedItem as Choice<int?>)?.Value,
            Sort = (selSort.SelectedItem as Choice<PropertySort>)?.Value ?? PropertySort.Newest,
            IncludeSold = !chkHideSold.Checked,
            FavoritesOnly = chkFavorites.Checked,
        };

        fldMinPrice.Error = null;
        fldMaxPrice.Error = null;
        if (fldMinPrice.Text.Trim().Length > 0)
        {
            if (Fmt.TryMoney(fldMinPrice.Text, out var min) && min >= 0)
            {
                q.MinPrice = min;
            }
            else
            {
                fldMinPrice.Error = "Enter a number";
            }
        }

        if (fldMaxPrice.Text.Trim().Length > 0)
        {
            if (Fmt.TryMoney(fldMaxPrice.Text, out var max) && max >= 0)
            {
                q.MaxPrice = max;
            }
            else
            {
                fldMaxPrice.Error = "Enter a number";
            }
        }

        return q;
    }

    private void Reload()
    {
        if (_loading || !AppHost.IsRunning)
        {
            return;
        }

        _loading = true;
        try
        {
            var query = BuildQuery();
            var list = Services.Listings.Browse(query);
            var favorites = Services.Listings.FavoriteIds();
            lblSubtitle.Text = list.Count == 1 ? "1 property" : $"{list.Count:#,0} properties";

            results.SuspendLayout();
            var old = results.Controls.Cast<Control>().ToList();
            results.Controls.Clear();
            foreach (var c in old)
            {
                c.Dispose();
            }

            foreach (var p in list)
            {
                results.Controls.Add(CreateCard(p, favorites.Contains(p.Id)));
            }

            if (list.Count == 0)
            {
                var filtered = query.Text is not null || query.MinPrice is not null || query.MaxPrice is not null ||
                               query.MinBedrooms is not null || query.FavoritesOnly || !query.IncludeSold;
                var empty = new KEmptyState
                {
                    Text = filtered ? "No properties match these filters" : "No properties yet",
                    Detail = filtered
                        ? query.FavoritesOnly ? "Tap the heart on a listing to save it here." : "Try a wider price range or fewer filters."
                        : "Listings appear here once they're published.",
                    Glyph = filtered ? Glyphs.Search : Glyphs.Home,
                    Size = new Size(Math.Max(this.S(320), results.ClientSize.Width - this.S(8)), this.S(320)),
                };
                empty.Action.Text = filtered ? "Clear filters" : "New listing";
                empty.Action.Visible = true;
                empty.Action.Click += (_, _) =>
                {
                    if (filtered)
                    {
                        ClearFilters();
                    }
                    else
                    {
                        Shell?.EditProperty(null);
                    }
                };
                results.Controls.Add(empty);
            }

            results.ResumeLayout();
        }
        finally
        {
            _loading = false;
        }
    }

    private void CenterEmptyState()
    {
        foreach (var e in results.Controls.OfType<KEmptyState>())
        {
            e.Width = Math.Max(this.S(320), results.ClientSize.Width - this.S(8));
        }
    }

    private PropertyCard CreateCard(Property p, bool favorite)
    {
        var card = new PropertyCard
        {
            Property = p,
            IsFavorite = favorite,
            IsCompared = Shell?.Compare.Contains(p.Id) == true,
            ResolveImage = Services.Listings.MediaPath,
        };
        card.OpenRequested += (_, _) => Shell?.OpenProperty(p.Id);
        card.FavoriteToggled += (_, _) =>
        {
            card.IsFavorite = !card.IsFavorite;
            Services.Listings.SetFavorite(p.Id, card.IsFavorite);
            Toast(card.IsFavorite ? "Saved to your list." : "Removed from saved.", ToastKind.Info);
            if (chkFavorites.Checked && !card.IsFavorite)
            {
                BeginInvoke(Reload);
            }
        };
        card.CompareToggled += (_, _) =>
        {
            if (Shell?.Compare.Toggle(p.Id) == false)
            {
                Toast("You can compare up to 3 properties. Remove one first.", ToastKind.Info);
            }
        };
        return card;
    }

    private void ClearFilters()
    {
        _loading = true;
        fldSearch.Text = "";
        fldMinPrice.Text = "";
        fldMaxPrice.Text = "";
        selBedrooms.SelectedIndex = 0;
        selSort.SelectedIndex = 0;
        chkHideSold.Checked = false;
        chkFavorites.Checked = false;
        _loading = false;
        searchTimer.Stop();
        Reload();
    }
}
