namespace Kerbagio.Core.Models;

public enum UserRole
{
    User = 0,
    Admin = 1,
}

/// <summary>Marketing status of a listing (same values as v1).</summary>
public enum ListingStatus
{
    ComingSoon = 0,
    New = 1,
    PriceReduced = 2,
    Available = 3,
    Sold = 4,
}

/// <summary>Moderation state. New listings wait for an administrator.</summary>
public enum ApprovalState
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
}

public sealed class User
{
    public long Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string FullName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; set; }

    public bool IsAdmin => Role == UserRole.Admin;
    public string DisplayName => string.IsNullOrWhiteSpace(FullName) ? Username : FullName;
}

public sealed class Property
{
    public long Id { get; set; }
    public long OwnerId { get; set; }
    public string Title { get; set; } = "";
    public string Location { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public double SizeM2 { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public int YearBuilt { get; set; }
    public ListingStatus Status { get; set; }
    public ApprovalState Approval { get; set; }

    /// <summary>What the administrator asked the owner to change. Empty unless changes were requested.</summary>
    public string ReviewNote { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Filled by queries that join other tables.
    public string OwnerName { get; set; } = "";
    public string? CoverImage { get; set; }
    public int ImageCount { get; set; }

    public decimal PricePerM2 => SizeM2 > 0 ? Math.Round(Price / (decimal)SizeM2, 2) : 0m;
    public bool IsSold => Status == ListingStatus.Sold;
}

/// <summary>The editable fields of a listing, used for create and update.</summary>
public sealed record PropertyDraft(
    string Title,
    string Location,
    string Description,
    decimal Price,
    double SizeM2,
    int Bedrooms,
    int Bathrooms,
    int YearBuilt,
    ListingStatus Status)
{
    public static PropertyDraft From(Property p) =>
        new(p.Title, p.Location, p.Description, p.Price, p.SizeM2, p.Bedrooms, p.Bathrooms, p.YearBuilt, p.Status);
}

public sealed class PropertyImage
{
    public long Id { get; set; }
    public long PropertyId { get; set; }
    public string FileName { get; set; } = "";
    public int SortOrder { get; set; }
}

public sealed class PropertyDocument
{
    public long Id { get; set; }
    public long PropertyId { get; set; }
    public string FileName { get; set; } = "";
    public string OriginalName { get; set; } = "";
}

public sealed class Sale
{
    public long Id { get; set; }
    public long PropertyId { get; set; }
    public string BuyerName { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime SoldOn { get; set; }
    public long RecordedBy { get; set; }

    public string PropertyTitle { get; set; } = "";
    public string PropertyLocation { get; set; } = "";
    public decimal AskingPrice { get; set; }
}

public sealed class Inquiry
{
    public long Id { get; set; }
    public long PropertyId { get; set; }
    public long? SenderId { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Message { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public bool IsRead { get; set; }

    public string PropertyTitle { get; set; } = "";
    public long OwnerId { get; set; }
}

public sealed class FaceTemplate
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public float[] Embedding { get; set; } = [];
    public DateTime CreatedAt { get; set; }
}

/// <summary>Search filters for the browse screen. Null means "no filter".</summary>
public sealed class PropertyQuery
{
    public string? Text { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinBedrooms { get; set; }
    public int? MinBathrooms { get; set; }
    public double? MinSize { get; set; }
    public int? MinYear { get; set; }
    public ListingStatus? Status { get; set; }
    public bool IncludeSold { get; set; } = true;
    public bool FavoritesOnly { get; set; }
    public long? OwnerId { get; set; }
    public ApprovalState? Approval { get; set; }
    public PropertySort Sort { get; set; } = PropertySort.Newest;
}

public enum PropertySort
{
    Newest,
    PriceLowToHigh,
    PriceHighToLow,
    SizeLargest,
    PricePerM2Lowest,
}
