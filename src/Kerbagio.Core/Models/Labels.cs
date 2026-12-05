namespace Kerbagio.Core.Models;

/// <summary>
/// The words people see for each status, shared by the app's screens and the CSV report so both
/// say "Coming soon" and "Changes requested" rather than the code names.
/// </summary>
public static class Labels
{
    public static string Status(ListingStatus s) => s switch
    {
        ListingStatus.ComingSoon => "Coming soon",
        ListingStatus.New => "New",
        ListingStatus.PriceReduced => "Price reduced",
        ListingStatus.Available => "Available",
        ListingStatus.Sold => "Sold",
        _ => s.ToString(),
    };

    public static string Approval(ApprovalState a) => a switch
    {
        ApprovalState.Pending => "Pending review",
        ApprovalState.Approved => "Published",
        ApprovalState.Rejected => "Changes requested",
        _ => a.ToString(),
    };
}
