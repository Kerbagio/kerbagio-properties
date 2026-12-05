using System.Globalization;
using Kerbagio.Core.Models;
using Kerbagio.Core.Services;

namespace Kerbagio.Core.Tests;

public class InquiryServiceTests
{
    private const string Message = "Is the price negotiable? I would like to visit this week.";

    [Fact]
    public void Inquiries_reach_the_owner_and_admins_only()
    {
        using var h = new TestHost().WithAdmin();
        var seller = h.CreateUser("seller");
        var buyer = h.CreateUser("buyer");
        var stranger = h.CreateUser("stranger");
        var id = h.List(seller);
        h.SignIn(h.Admin);
        h.App.Listings.SetApproval(id, ApprovalState.Approved);

        h.SignIn(buyer);
        Assert.True(h.App.Inquiries.Send(id, "Buyer Person", "buyer@example.com", Message).Ok);

        h.SignIn(seller);
        var inquiry = Assert.Single(h.App.Inquiries.Inbox());
        Assert.Equal(1, h.App.Inquiries.UnreadCount());
        h.App.Inquiries.MarkRead(inquiry.Id);
        Assert.Equal(0, h.App.Inquiries.UnreadCount());

        h.SignIn(stranger);
        Assert.Empty(h.App.Inquiries.Inbox());
        Assert.Throws<PermissionDeniedException>(() => h.App.Inquiries.Delete(inquiry.Id));

        h.SignIn(h.Admin);
        Assert.Single(h.App.Inquiries.Inbox());
    }

    [Fact]
    public void Cannot_message_yourself_or_a_pending_listing()
    {
        using var h = new TestHost().WithAdmin();
        var seller = h.CreateUser("seller");
        var pending = h.List(seller);
        var buyer = h.CreateUser("buyer");
        h.SignIn(buyer);
        Assert.False(h.App.Inquiries.Send(pending, "Buyer", "b@example.com", Message).Ok);

        h.SignIn(h.Admin);
        h.App.Listings.SetApproval(pending, ApprovalState.Approved);
        h.SignIn(seller);
        Assert.Equal("This is your own listing.", h.App.Inquiries.Send(pending, "Me Myself", "me@example.com", Message).Error);
    }

    [Theory]
    [InlineData("B", "b@example.com", Message, "name")]
    [InlineData("Buyer", "nope", Message, "email")]
    [InlineData("Buyer", "b@example.com", "Hi", "message")]
    public void Validation(string name, string email, string message, string field)
    {
        using var h = new TestHost().WithAdmin();
        var id = h.List(h.Admin);
        h.SignIn(h.CreateUser("buyer"));
        Assert.Equal(field, h.App.Inquiries.Send(id, name, email, message).Field);
    }
}

public class MortgageCalculatorTests
{
    [Fact]
    public void Standard_amortization()
    {
        // 300k price, 60k down, 6 % over 30 years: 240k loan → 1,438.92 a month.
        var r = MortgageCalculator.Calculate(new MortgageInput(300_000m, 60_000m, 6, 30));
        Assert.True(r.Ok);
        Assert.Equal(240_000m, r.Value!.LoanAmount);
        Assert.Equal(1_438.92m, r.Value.MonthlyPayment);
        Assert.Equal(360, r.Value.Months);
        Assert.Equal(r.Value.TotalPaid - 240_000m, r.Value.TotalInterest);
        Assert.InRange(r.Value.TotalInterest, 278_000m, 279_000m);
    }

    [Fact]
    public void Zero_interest_divides_evenly()
    {
        var r = MortgageCalculator.Calculate(new MortgageInput(120_000m, 0m, 0, 10)).Value!;
        Assert.Equal(1_000m, r.MonthlyPayment);
        Assert.Equal(0m, r.TotalInterest);
    }

    [Theory]
    [InlineData(0, 0, 5, 30, "Price")]
    [InlineData(100, 100, 5, 30, "DownPayment")]
    [InlineData(100, -1, 5, 30, "DownPayment")]
    [InlineData(100, 0, -1, 30, "AnnualRatePercent")]
    [InlineData(100, 0, 5, 0, "Years")]
    public void Rejects_bad_input(int price, int down, double rate, int years, string field)
    {
        var r = MortgageCalculator.Calculate(new MortgageInput(price, down, rate, years));
        Assert.False(r.Ok);
        Assert.Equal(field, r.Field);
    }

    [Fact]
    public void Rent_comparison()
    {
        Assert.Equal(new RentComparison(RentVerdict.RentingCheaper, 200m), MortgageCalculator.CompareWithRent(1_200m, 1_000m));
        Assert.Equal(new RentComparison(RentVerdict.BuyingCheaper, 300m), MortgageCalculator.CompareWithRent(900m, 1_200m));
        Assert.Equal(RentVerdict.Equal, MortgageCalculator.CompareWithRent(1_000m, 1_000m).Verdict);
    }
}

public class CsvTests
{
    [Theory]
    [InlineData("plain", "plain")]
    [InlineData("Hamra, Beirut", "\"Hamra, Beirut\"")]
    [InlineData("say \"hi\"", "\"say \"\"hi\"\"\"")]
    [InlineData("two\nlines", "\"two\nlines\"")]
    [InlineData("=HYPERLINK(\"http://x\")", "\"'=HYPERLINK(\"\"http://x\"\")\"")]
    [InlineData("+961 70 000000", "'+961 70 000000")]
    [InlineData("@SUM(A1)", "'@SUM(A1)")]
    [InlineData("", "")]
    public void Text_fields_are_escaped(string input, string expected)
    {
        Assert.Equal(expected, Csv.Field(input));
    }

    [Fact]
    public void Numbers_are_not_treated_as_formulas()
    {
        Assert.Equal("-12.5", Csv.Row(-12.5m));
        Assert.Equal("Listing,-3,PriceReduced,2026-05-30", Csv.Row("Listing", -3, ListingStatus.PriceReduced, new DateTime(2026, 5, 30)));
    }

    [Fact]
    public void Numbers_use_invariant_culture()
    {
        var before = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("fr-FR"); // decimal comma
            Assert.Equal("1234.5,87.25", Csv.Row(1234.5m, 87.25));
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }
}

public class ReportServiceTests
{
    [Fact]
    public void Dashboard_counts()
    {
        using var h = new TestHost().WithAdmin();
        var seller = h.CreateUser("seller");
        h.List(seller); // pending
        h.List(h.Admin, TestHost.Draft(price: 200_000m, size: 100));
        var sold = h.List(h.Admin, TestHost.Draft(price: 500_000m, size: 250));
        h.App.Listings.MarkSold(sold, "Buyer", 480_000m, TestHost.Start.Date);

        var stats = h.App.Reports.Dashboard();
        Assert.Equal(2, stats.TotalListings);
        Assert.Equal(1, stats.ActiveListings);
        Assert.Equal(1, stats.SoldListings);
        Assert.Equal(1, stats.PendingApproval);
        Assert.Equal(480_000m, stats.SalesVolume);
        Assert.Equal(2_000m, stats.AveragePricePerM2);

        h.SignIn(seller);
        var mine = h.App.Reports.Dashboard();
        Assert.Equal(0m, mine.SalesVolume); // sales totals are admin-only
        Assert.Equal(1, mine.PendingApproval);
    }

    [Fact]
    public void Csv_report_has_all_sections_and_is_admin_only()
    {
        using var h = new TestHost().WithAdmin();
        var id = h.List(h.Admin, TestHost.Draft(title: "=cmd|' /C calc'!A0", location: "Hamra, Beirut"));
        h.App.Listings.MarkSold(id, "Buyer", 99_000m, TestHost.Start.Date);

        var csv = h.App.Reports.BuildCsv();
        Assert.Contains("Availability summary,Sold,1", csv, StringComparison.Ordinal);
        Assert.Contains("\"Hamra, Beirut\"", csv, StringComparison.Ordinal);
        Assert.Contains("'=cmd", csv, StringComparison.Ordinal);
        Assert.Contains("Total sales,,,,99000", csv, StringComparison.Ordinal);

        var file = h.App.Reports.SaveCsv();
        Assert.StartsWith(h.Root, file, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, File.ReadAllBytes(file)[..3]);

        h.SignIn(h.CreateUser("user1"));
        Assert.Throws<PermissionDeniedException>(() => h.App.Reports.BuildCsv());
    }

    [Fact]
    public void Csv_report_uses_the_words_shown_in_the_app()
    {
        using var h = new TestHost().WithAdmin();
        var id = h.List(h.Admin, TestHost.Draft(status: ListingStatus.ComingSoon, year: 2028));
        h.App.Listings.SetApproval(id, ApprovalState.Rejected);

        var csv = h.App.Reports.BuildCsv();
        Assert.Contains("Availability summary,Coming soon,1", csv, StringComparison.Ordinal);
        Assert.Contains(",Coming soon,Changes requested", csv, StringComparison.Ordinal);
        Assert.DoesNotContain("ComingSoon", csv, StringComparison.Ordinal);
        Assert.DoesNotContain("Rejected", csv, StringComparison.Ordinal);
    }
}

public class MediaStoreTests
{
    [Theory]
    [InlineData("../kerbagio.db")]
    [InlineData("..\\..\\Windows\\win.ini")]
    [InlineData("C:\\Windows\\win.ini")]
    public void Paths_cannot_leave_the_media_folder(string name)
    {
        using var h = new TestHost();
        Assert.Throws<InvalidOperationException>(() => h.App.Media.Resolve(name));
    }

    [Fact]
    public void Oversized_photos_are_rejected()
    {
        using var h = new TestHost();
        var big = h.TempFile("huge.png", (int)MediaStore.MaxImageBytes + 1);
        Assert.False(h.App.Media.ImportImage(1, big).Ok);
    }
}
