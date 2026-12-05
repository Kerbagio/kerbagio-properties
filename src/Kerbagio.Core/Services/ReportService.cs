using System.Globalization;
using System.Text;
using Kerbagio.Core.Models;

namespace Kerbagio.Core.Services;

public sealed record StatusCount(ListingStatus Status, int Count);

public sealed record DashboardStats(
    int TotalListings,
    int ActiveListings,
    int PendingApproval,
    int SoldListings,
    decimal SalesVolume,
    decimal AveragePricePerM2,
    IReadOnlyList<StatusCount> ByStatus,
    IReadOnlyList<Property> Recent);

/// <summary>Writes RFC 4180 CSV. v1 joined fields with commas, so a comma inside a value broke the row.</summary>
public static class Csv
{
    /// <param name="value">Cell text.</param>
    /// <param name="isText">
    /// User-entered text gets a leading apostrophe when it starts with = + - @, so Excel
    /// shows it instead of running it as a formula (CSV injection). Numbers are left alone.
    /// </param>
    public static string Field(string? value, bool isText = true)
    {
        value ??= "";
        if (isText && value.Length > 0 && value[0] is '=' or '+' or '-' or '@' or '\t' or '\r')
        {
            value = "'" + value;
        }

        return value.IndexOfAny([',', '"', '\n', '\r']) >= 0
            ? "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\""
            : value;
    }

    public static string Row(params object?[] values) =>
        string.Join(',', values.Select(v => v switch
        {
            null => "",
            string s => Field(s),
            Enum e => Field(e.ToString(), isText: false),
            decimal d => Field(d.ToString("0.##", CultureInfo.InvariantCulture), isText: false),
            double x => Field(x.ToString("0.##", CultureInfo.InvariantCulture), isText: false),
            DateTime t => Field(t.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), isText: false),
            IFormattable f => Field(f.ToString(null, CultureInfo.InvariantCulture), isText: false),
            _ => Field(v.ToString()),
        }));
}

public sealed class ReportService(ListingService listings, UserSession session, AppPaths paths, TimeProvider? clock = null)
{
    private readonly TimeProvider _clock = clock ?? TimeProvider.System;

    public DashboardStats Dashboard()
    {
        var user = session.RequireUser();
        // Admins see the whole platform; everyone else sees the public market.
        var all = user.IsAdmin
            ? listings.AllListings()
            : listings.Browse(new PropertyQuery());
        var approved = all.Where(p => p.Approval == ApprovalState.Approved).ToList();
        var sold = approved.Where(p => p.IsSold).ToList();
        var active = approved.Where(p => !p.IsSold).ToList();

        var salesVolume = user.IsAdmin ? listings.Sales().Sum(s => s.Amount) : 0m;
        var withSize = active.Where(p => p.SizeM2 > 0).ToList();
        var avgPpm = withSize.Count == 0 ? 0m : Math.Round(withSize.Average(p => p.PricePerM2), 0);

        var byStatus = Enum.GetValues<ListingStatus>()
            .Select(s => new StatusCount(s, approved.Count(p => p.Status == s)))
            .ToList();

        return new DashboardStats(
            TotalListings: approved.Count,
            ActiveListings: active.Count,
            PendingApproval: user.IsAdmin
                ? all.Count(p => p.Approval == ApprovalState.Pending)
                : listings.MyListings().Count(p => p.Approval == ApprovalState.Pending),
            SoldListings: sold.Count,
            SalesVolume: salesVolume,
            AveragePricePerM2: avgPpm,
            ByStatus: byStatus,
            Recent: active.OrderByDescending(p => p.CreatedAt).Take(4).ToList());
    }

    /// <summary>Builds the admin CSV report (same three sections as v1, with correct headers).</summary>
    public string BuildCsv()
    {
        session.RequireAdmin();
        var all = listings.AllListings();
        var sales = listings.Sales();
        var sb = new StringBuilder();

        sb.AppendLine("Kerbagio Properties - Report");
        sb.AppendLine(Csv.Row("Generated on", _clock.GetLocalNow().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)));
        sb.AppendLine();

        sb.AppendLine(Csv.Row("Section", "Status", "Count"));
        foreach (var status in Enum.GetValues<ListingStatus>())
        {
            sb.AppendLine(Csv.Row("Availability summary", Labels.Status(status), all.Count(p => p.Status == status)));
        }

        sb.AppendLine(Csv.Row("Availability summary", "Pending approval", all.Count(p => p.Approval == ApprovalState.Pending)));
        sb.AppendLine();

        sb.AppendLine(Csv.Row("Section", "ID", "Title", "Location", "Price (USD)", "Size (m2)", "Price per m2",
            "Bedrooms", "Bathrooms", "Year built", "Owner", "Status", "Approval"));
        foreach (var p in all)
        {
            sb.AppendLine(Csv.Row("Listing", p.Id, p.Title, p.Location, p.Price, p.SizeM2, p.PricePerM2,
                p.Bedrooms, p.Bathrooms, p.YearBuilt, p.OwnerName, Labels.Status(p.Status), Labels.Approval(p.Approval)));
        }

        sb.AppendLine();
        sb.AppendLine(Csv.Row("Section", "Property ID", "Property", "Buyer", "Sale amount (USD)", "Asking price (USD)", "Date"));
        foreach (var s in sales)
        {
            sb.AppendLine(Csv.Row("Sale", s.PropertyId, s.PropertyTitle, s.BuyerName, s.Amount, s.AskingPrice, s.SoldOn));
        }

        sb.AppendLine(Csv.Row("Total sales", "", "", "", sales.Sum(s => s.Amount)));
        return sb.ToString();
    }

    /// <summary>Saves the report to Documents\Kerbagio Properties\Reports and returns its path.</summary>
    public string SaveCsv()
    {
        var csv = BuildCsv();
        Directory.CreateDirectory(paths.ReportsFolder);
        var file = Path.Combine(paths.ReportsFolder,
            $"Report_{_clock.GetLocalNow().ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture)}.csv");
        // UTF-8 with BOM so Excel shows accents and the m² sign correctly.
        File.WriteAllText(file, csv, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        return file;
    }
}
