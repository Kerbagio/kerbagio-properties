using Kerbagio.Core.Models;
using Kerbagio.Core.Services;

namespace Kerbagio.Core.Tests;

public class ListingServiceTests
{
    [Fact]
    public void User_listings_wait_for_approval_and_admin_listings_do_not()
    {
        using var h = new TestHost().WithAdmin();
        var seller = h.CreateUser("seller");

        var pending = h.List(seller);
        var published = h.List(h.Admin);

        h.SignIn(seller);
        var visible = h.App.Listings.Browse(new PropertyQuery()).Select(p => p.Id).ToList();
        Assert.Contains(published, visible);
        Assert.DoesNotContain(pending, visible);
        Assert.Contains(pending, h.App.Listings.MyListings().Select(p => p.Id)); // the owner still sees it

        h.SignIn(h.Admin);
        h.App.Listings.SetApproval(pending, ApprovalState.Approved);
        h.SignIn(seller);
        Assert.Contains(pending, h.App.Listings.Browse(new PropertyQuery()).Select(p => p.Id));
    }

    [Fact]
    public void Pending_listings_are_hidden_from_other_users()
    {
        using var h = new TestHost().WithAdmin();
        var seller = h.CreateUser("seller");
        var buyer = h.CreateUser("buyer");
        var id = h.List(seller);

        h.SignIn(buyer);
        Assert.Null(h.App.Listings.Get(id));
        h.SignIn(h.Admin);
        Assert.NotNull(h.App.Listings.Get(id));
    }

    [Fact]
    public void Only_the_owner_or_an_admin_can_edit()
    {
        using var h = new TestHost().WithAdmin();
        var seller = h.CreateUser("seller");
        var other = h.CreateUser("other");
        var id = h.List(seller);

        h.SignIn(other);
        Assert.Throws<PermissionDeniedException>(() => h.App.Listings.Update(id, TestHost.Draft(title: "Hijacked")));
        Assert.Throws<PermissionDeniedException>(() => h.App.Listings.Delete(id));

        h.SignIn(h.Admin);
        Assert.True(h.App.Listings.Update(id, TestHost.Draft(title: "Edited by admin")).Ok);
        Assert.Equal("Edited by admin", h.App.Listings.Get(id)!.Title);
    }

    [Fact]
    public void Editing_a_rejected_listing_resubmits_it()
    {
        using var h = new TestHost().WithAdmin();
        var seller = h.CreateUser("seller");
        var id = h.List(seller);
        h.SignIn(h.Admin);
        h.App.Listings.SetApproval(id, ApprovalState.Rejected);

        h.SignIn(seller);
        Assert.True(h.App.Listings.Update(id, TestHost.Draft(title: "Fixed photos")).Ok);
        Assert.Equal(ApprovalState.Pending, h.App.Listings.Get(id)!.Approval);
    }

    [Fact]
    public void Requesting_changes_tells_the_owner_what_to_fix()
    {
        using var h = new TestHost().WithAdmin();
        var seller = h.CreateUser("seller");
        var id = h.List(seller);
        h.SignIn(h.Admin);

        var tooShort = h.App.Listings.RequestChanges(id, "  no ");
        Assert.False(tooShort.Ok);
        Assert.Equal("note", tooShort.Field);
        Assert.False(h.App.Listings.RequestChanges(id, new string('x', ListingService.MaxReviewNote + 1)).Ok);
        Assert.Equal(ApprovalState.Pending, h.App.Listings.Get(id)!.Approval);

        Assert.True(h.App.Listings.RequestChanges(id, "  Please add photos of the kitchen.  ").Ok);

        h.SignIn(seller);
        var p = h.App.Listings.Get(id)!;
        Assert.Equal(ApprovalState.Rejected, p.Approval);
        Assert.Equal("Please add photos of the kitchen.", p.ReviewNote);

        // Resubmitting keeps the note so the admin can check it was done; publishing clears it.
        Assert.True(h.App.Listings.Update(id, TestHost.Draft(title: "Kitchen photos added")).Ok);
        Assert.Equal("Please add photos of the kitchen.", h.App.Listings.Get(id)!.ReviewNote);
        h.SignIn(h.Admin);
        h.App.Listings.SetApproval(id, ApprovalState.Approved);
        Assert.Equal("", h.App.Listings.Get(id)!.ReviewNote);
    }

    [Fact]
    public void Sale_validation_reports_every_problem_at_once()
    {
        using var h = new TestHost().WithAdmin();
        var errors = h.App.Listings.ValidateSale(" B ", 0m, TestHost.Start.Date.AddDays(1));
        Assert.Equal(["buyerName", "amount", "soldOn"], errors.Select(e => e.Field));

        // Values the form couldn't read are left for the form to report.
        Assert.Empty(h.App.Listings.ValidateSale("Buyer Person", null, null));
        Assert.Empty(h.App.Listings.ValidateSale("Buyer Person", 250_000m, TestHost.Start.Date));
    }

    [Fact]
    public void Only_admins_moderate()
    {
        using var h = new TestHost().WithAdmin();
        var seller = h.CreateUser("seller");
        var id = h.List(seller);
        Assert.Throws<PermissionDeniedException>(() => h.App.Listings.RequestChanges(id, "Please fix the title."));
        Assert.Throws<PermissionDeniedException>(() => h.App.Listings.SetApproval(id, ApprovalState.Approved));
        Assert.Throws<PermissionDeniedException>(() => h.App.Listings.AllListings());
    }

    [Fact]
    public void Price_and_size_keep_their_exact_values()
    {
        using var h = new TestHost().WithAdmin();
        var id = h.List(h.Admin, TestHost.Draft(price: 1_234_567.89m, size: 87.5));
        var p = h.App.Listings.Get(id)!;
        Assert.Equal(1_234_567.89m, p.Price);
        Assert.Equal(87.5, p.SizeM2);
        Assert.Equal(14_109.35m, p.PricePerM2);
    }

    [Theory]
    [InlineData("ab", "Beirut", 100, 50, 2000, "Title")]
    [InlineData("Nice flat", "B", 100, 50, 2000, "Location")]
    [InlineData("Nice flat", "Beirut", 0, 50, 2000, "Price")]
    [InlineData("Nice flat", "Beirut", -5, 50, 2000, "Price")]
    [InlineData("Nice flat", "Beirut", 100, 0, 2000, "SizeM2")]
    [InlineData("Nice flat", "Beirut", 100, 50, 1700, "YearBuilt")]
    [InlineData("Nice flat", "Beirut", 100, 50, 2040, "YearBuilt")]
    public void Validation_names_the_bad_field(string title, string location, int price, double size, int year, string field)
    {
        var r = ListingService.Validate(TestHost.Draft(title, location, price, size, year: year), 2026);
        Assert.False(r.Ok);
        Assert.Equal(field, r.Field);
    }

    [Fact]
    public void Coming_soon_projects_can_finish_in_the_future()
    {
        Assert.True(ListingService.Validate(TestHost.Draft(year: 2030, status: ListingStatus.ComingSoon), 2026).Ok);
    }

    [Fact]
    public void A_listing_cannot_be_created_or_edited_into_sold()
    {
        using var h = new TestHost().WithAdmin();
        h.SignIn(h.Admin);
        Assert.False(h.App.Listings.Create(TestHost.Draft(status: ListingStatus.Sold), [], []).Ok);

        var id = h.List(h.Admin);
        Assert.False(h.App.Listings.Update(id, TestHost.Draft(status: ListingStatus.Sold)).Ok);
    }

    [Fact]
    public void Mark_sold_records_the_sale_for_that_exact_listing()
    {
        // v1 matched the sale by location text, so two listings in Jounieh could sell the wrong one.
        using var h = new TestHost().WithAdmin();
        var first = h.List(h.Admin, TestHost.Draft(title: "Flat A", location: "Jounieh"));
        var second = h.List(h.Admin, TestHost.Draft(title: "Flat B", location: "Jounieh"));

        var sale = h.App.Listings.MarkSold(second, "Rami Haddad", 240_000m, new DateTime(2026, 5, 30));
        Assert.True(sale.Ok, sale.Error);

        Assert.True(h.App.Listings.Get(second)!.IsSold);
        Assert.False(h.App.Listings.Get(first)!.IsSold);
        var recorded = Assert.Single(h.App.Listings.Sales());
        Assert.Equal(second, recorded.PropertyId);
        Assert.Equal("Flat B", recorded.PropertyTitle);
        Assert.Equal(new DateTime(2026, 5, 30), recorded.SoldOn);
        Assert.Equal(240_000m, recorded.Amount);
    }

    [Fact]
    public void Mark_sold_validates_its_input()
    {
        using var h = new TestHost().WithAdmin();
        var id = h.List(h.Admin);
        Assert.Equal("buyerName", h.App.Listings.MarkSold(id, " ", 10m, TestHost.Start.Date).Field);
        Assert.Equal("amount", h.App.Listings.MarkSold(id, "Buyer", 0m, TestHost.Start.Date).Field);
        Assert.Equal("soldOn", h.App.Listings.MarkSold(id, "Buyer", 10m, TestHost.Start.Date.AddDays(1)).Field);

        Assert.True(h.App.Listings.MarkSold(id, "Buyer", 10m, TestHost.Start.Date).Ok);
        Assert.False(h.App.Listings.MarkSold(id, "Buyer", 10m, TestHost.Start.Date).Ok); // already sold
    }

    [Fact]
    public void Photos_are_copied_into_the_media_folder()
    {
        using var h = new TestHost().WithAdmin();
        var photo = h.TempFile("living-room.JPG");
        h.SignIn(h.Admin);
        var id = h.App.Listings.Create(TestHost.Draft(), [photo], []).Value;

        var image = Assert.Single(h.App.Listings.Images(id));
        var stored = h.App.Listings.MediaPath(image.FileName);
        Assert.True(File.Exists(stored));
        Assert.EndsWith(".jpg", stored, StringComparison.Ordinal);

        File.Delete(photo); // the listing keeps its own copy
        Assert.True(File.Exists(stored));
        Assert.Equal(image.FileName, h.App.Listings.Get(id)!.CoverImage);

        h.App.Listings.Delete(id);
        Assert.False(File.Exists(stored));
    }

    [Fact]
    public void Unsupported_files_are_reported_and_skipped()
    {
        using var h = new TestHost().WithAdmin();
        h.SignIn(h.Admin);
        var id = h.List(h.Admin);
        var r = h.App.Listings.AttachFiles(id, [h.TempFile("virus.exe")], [h.TempFile("deed.pdf")]);
        Assert.False(r.Ok);
        Assert.Contains("virus.exe", r.Error, StringComparison.Ordinal);
        Assert.Empty(h.App.Listings.Images(id));
        Assert.Equal("deed.pdf", Assert.Single(h.App.Listings.Documents(id)).OriginalName);
    }

    [Fact]
    public void Favorites_are_per_user()
    {
        using var h = new TestHost().WithAdmin();
        var a = h.CreateUser("alice");
        var b = h.CreateUser("bob");
        var id = h.List(h.Admin);

        h.SignIn(a);
        h.App.Listings.SetFavorite(id, true);
        h.App.Listings.SetFavorite(id, true); // twice is fine
        Assert.True(h.App.Listings.IsFavorite(id));
        Assert.Single(h.App.Listings.Browse(new PropertyQuery { FavoritesOnly = true }));

        h.SignIn(b);
        Assert.False(h.App.Listings.IsFavorite(id));
        Assert.Empty(h.App.Listings.Browse(new PropertyQuery { FavoritesOnly = true }));
    }
}

public class SearchTests : IDisposable
{
    private readonly TestHost _h = new TestHost().WithAdmin();

    public SearchTests()
    {
        _h.List(_h.Admin, TestHost.Draft("Beach house", "Batroun", 900_000m, 300, 5, 4, 2020));
        _h.List(_h.Admin, TestHost.Draft("Studio 50% off", "Hamra, Beirut", 90_000m, 45, 0, 1, 1998, ListingStatus.PriceReduced));
        _h.List(_h.Admin, TestHost.Draft("Family flat", "Achrafieh, Beirut", 400_000m, 160, 3, 2, 2010));
        var sold = _h.List(_h.Admin, TestHost.Draft("Old villa", "Byblos", 700_000m, 400, 6, 3, 1975));
        _h.App.Listings.MarkSold(sold, "Buyer", 650_000m, TestHost.Start.Date);
    }

    private List<string> Titles(PropertyQuery q) => _h.App.Listings.Browse(q).Select(p => p.Title).ToList();

    [Fact]
    public void Text_matches_title_and_location_ignoring_case()
    {
        Assert.Equal(["Family flat", "Studio 50% off"], Titles(new PropertyQuery { Text = "beirut", Sort = PropertySort.SizeLargest }));
    }

    [Fact]
    public void Like_wildcards_in_the_search_text_are_literal()
    {
        Assert.Equal(["Studio 50% off"], Titles(new PropertyQuery { Text = "50%" }));
        Assert.Empty(Titles(new PropertyQuery { Text = "_%" }));
    }

    [Fact]
    public void Numeric_filters_combine()
    {
        Assert.Equal(["Family flat"], Titles(new PropertyQuery { MinPrice = 100_000m, MaxPrice = 500_000m }));
        Assert.Equal(["Beach house", "Old villa"], Titles(new PropertyQuery { MinBedrooms = 4, Sort = PropertySort.PriceLowToHigh }).Order().ToList());
        Assert.Equal(["Beach house"], Titles(new PropertyQuery { MinYear = 2015 }));
        Assert.Equal(["Old villa"], Titles(new PropertyQuery { MinSize = 350 }));
    }

    [Fact]
    public void Sold_listings_can_be_hidden()
    {
        Assert.Equal(4, Titles(new PropertyQuery()).Count);
        Assert.DoesNotContain("Old villa", Titles(new PropertyQuery { IncludeSold = false }));
        Assert.Equal(["Old villa"], Titles(new PropertyQuery { Status = ListingStatus.Sold }));
    }

    [Fact]
    public void Sorting()
    {
        Assert.Equal(["Studio 50% off", "Family flat", "Old villa", "Beach house"],
            Titles(new PropertyQuery { Sort = PropertySort.PriceLowToHigh }));
        Assert.Equal("Beach house", Titles(new PropertyQuery { Sort = PropertySort.PriceHighToLow })[0]);
        Assert.Equal("Old villa", Titles(new PropertyQuery { Sort = PropertySort.SizeLargest })[0]);
        Assert.Equal("Old villa", Titles(new PropertyQuery { Sort = PropertySort.PricePerM2Lowest })[0]);
    }

    public void Dispose()
    {
        _h.Dispose();
        GC.SuppressFinalize(this);
    }
}
