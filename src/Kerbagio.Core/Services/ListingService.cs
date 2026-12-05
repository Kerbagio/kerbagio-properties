using Kerbagio.Core.Data;
using Kerbagio.Core.Models;

namespace Kerbagio.Core.Services;

/// <summary>
/// Listing rules. In v1 these lived in button click handlers, and every logged-in user
/// shared one hardcoded admin password. Here each action checks the signed-in user's role
/// and listings belong to the account that created them.
/// </summary>
public sealed class ListingService(PropertyRepository properties, SaleRepository sales, MediaStore media, UserSession session, TimeProvider? clock = null)
{
    public const int MaxCompare = 3;
    private readonly TimeProvider _clock = clock ?? TimeProvider.System;

    // ---- queries ----

    /// <summary>Approved listings everyone can see.</summary>
    public IReadOnlyList<Property> Browse(PropertyQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var user = session.RequireUser();
        query.Approval = ApprovalState.Approved;
        query.OwnerId = null;
        return properties.Search(query, user.Id);
    }

    /// <summary>The signed-in user's own listings, whatever their approval state.</summary>
    public IReadOnlyList<Property> MyListings(PropertyQuery? query = null)
    {
        var user = session.RequireUser();
        query ??= new PropertyQuery();
        query.OwnerId = user.Id;
        return properties.Search(query, user.Id);
    }

    /// <summary>Every listing, for the admin panel.</summary>
    public IReadOnlyList<Property> AllListings(PropertyQuery? query = null)
    {
        var admin = session.RequireAdmin();
        return properties.Search(query ?? new PropertyQuery(), admin.Id);
    }

    public Property? Get(long id)
    {
        var user = session.RequireUser();
        var p = properties.GetById(id);
        return p is not null && CanView(user, p) ? p : null;
    }

    public IReadOnlyList<PropertyImage> Images(long propertyId) => properties.GetImages(propertyId);
    public IReadOnlyList<PropertyDocument> Documents(long propertyId) => properties.GetDocuments(propertyId);
    public string MediaPath(string storedName) => media.Resolve(storedName);

    public bool CanEdit(Property p)
    {
        ArgumentNullException.ThrowIfNull(p);
        var user = session.Current;
        return user is not null && (user.IsAdmin || p.OwnerId == user.Id);
    }

    private static bool CanView(User user, Property p) =>
        p.Approval == ApprovalState.Approved || user.IsAdmin || p.OwnerId == user.Id;

    // ---- create / edit ----

    public Result<long> Create(PropertyDraft draft, IEnumerable<string> imagePaths, IEnumerable<string> documentPaths)
    {
        ArgumentNullException.ThrowIfNull(draft);
        var user = session.RequireUser();
        var check = Validate(draft, _clock.GetUtcNow().Year);
        if (!check.Ok)
        {
            return Result<long>.Fail(check.Error!, check.Field);
        }

        if (draft.Status == ListingStatus.Sold)
        {
            return Result<long>.Fail("A new listing can't start as Sold.", nameof(draft.Status));
        }

        // Admins publish directly; everyone else waits for approval.
        var id = properties.Insert(user.Id, Normalize(draft), user.IsAdmin ? ApprovalState.Approved : ApprovalState.Pending);
        var attach = AttachFiles(id, imagePaths, documentPaths);
        return attach.Ok ? Result<long>.Success(id) : Result<long>.Fail(attach.Error!);
    }

    public Result Update(long id, PropertyDraft draft)
    {
        ArgumentNullException.ThrowIfNull(draft);
        var p = RequireEditable(id);
        var check = Validate(draft, _clock.GetUtcNow().Year);
        if (!check.Ok)
        {
            return check;
        }

        if (draft.Status == ListingStatus.Sold && !p.IsSold)
        {
            return Result.Fail("Use \"Mark as sold\" so the sale is recorded.", nameof(draft.Status));
        }

        properties.Update(id, Normalize(draft));
        if (p.Approval == ApprovalState.Rejected && !session.IsAdmin)
        {
            properties.SetApproval(id, ApprovalState.Pending); // edited after rejection: resubmit
        }

        return Result.Success();
    }

    public Result AttachFiles(long id, IEnumerable<string> imagePaths, IEnumerable<string> documentPaths)
    {
        ArgumentNullException.ThrowIfNull(imagePaths);
        ArgumentNullException.ThrowIfNull(documentPaths);
        RequireEditable(id);
        var errors = new List<string>();
        foreach (var path in imagePaths)
        {
            var r = media.ImportImage(id, path);
            if (r.Ok)
            {
                properties.AddImage(id, r.Value!);
            }
            else
            {
                errors.Add(r.Error!);
            }
        }

        foreach (var path in documentPaths)
        {
            var r = media.ImportDocument(id, path);
            if (r.Ok)
            {
                properties.AddDocument(id, r.Value!, Path.GetFileName(path));
            }
            else
            {
                errors.Add(r.Error!);
            }
        }

        return errors.Count == 0 ? Result.Success() : Result.Fail(string.Join(Environment.NewLine, errors));
    }

    public void RemoveImage(long propertyId, long imageId)
    {
        RequireEditable(propertyId);
        var image = properties.GetImages(propertyId).FirstOrDefault(i => i.Id == imageId);
        if (image is null)
        {
            return;
        }

        properties.RemoveImage(imageId);
        media.Delete(image.FileName);
    }

    public void RemoveDocument(long propertyId, long documentId)
    {
        RequireEditable(propertyId);
        var doc = properties.GetDocuments(propertyId).FirstOrDefault(d => d.Id == documentId);
        if (doc is null)
        {
            return;
        }

        properties.RemoveDocument(documentId);
        media.Delete(doc.FileName);
    }

    public void Delete(long id)
    {
        RequireEditable(id);
        properties.Delete(id);
        media.DeleteProperty(id);
    }

    // ---- moderation & sales ----

    public const int MaxReviewNote = 300;

    public void SetApproval(long id, ApprovalState approval)
    {
        session.RequireAdmin();
        _ = properties.GetById(id) ?? throw new InvalidOperationException("Listing not found.");
        // Publishing clears the old request; other states keep it so the admin can compare on resubmission.
        properties.SetApproval(id, approval, approval == ApprovalState.Approved ? "" : null);
    }

    /// <summary>Sends a listing back to its owner with a note saying what to change.</summary>
    public Result RequestChanges(long id, string note)
    {
        session.RequireAdmin();
        _ = properties.GetById(id) ?? throw new InvalidOperationException("Listing not found.");
        note = (note ?? "").Trim();
        if (note.Length is < 5 or > MaxReviewNote)
        {
            return Result.Fail($"Say what the owner should change (5–{MaxReviewNote} characters).", nameof(note));
        }

        properties.SetApproval(id, ApprovalState.Rejected, note);
        return Result.Success();
    }

    /// <summary>
    /// Records a sale and marks the listing Sold. v1 matched the listing by its location
    /// text, so two listings in the same area could sell the wrong one.
    /// </summary>
    public Result<Sale> MarkSold(long id, string buyerName, decimal amount, DateTime soldOn)
    {
        var p = RequireEditable(id);
        var user = session.RequireUser();
        buyerName = (buyerName ?? "").Trim();

        if (p.IsSold)
        {
            return Result<Sale>.Fail("This listing is already sold.");
        }

        if (ValidateSale(buyerName, amount, soldOn) is [var first, ..])
        {
            return Result<Sale>.Fail(first.Error!, first.Field);
        }

        var sale = new Sale
        {
            PropertyId = id,
            BuyerName = buyerName,
            Amount = amount,
            SoldOn = soldOn.Date,
            RecordedBy = user.Id,
        };
        sales.Insert(sale);
        properties.SetStatus(id, ListingStatus.Sold);
        return Result<Sale>.Success(sale);
    }

    /// <summary>
    /// Every problem with a sale's details, so a form can show them all at once.
    /// A null amount or date means the form couldn't read it and reports that itself.
    /// </summary>
    public IReadOnlyList<Result> ValidateSale(string? buyerName, decimal? amount, DateTime? soldOn)
    {
        var errors = new List<Result>();
        if ((buyerName ?? "").Trim().Length is < 2 or > 80)
        {
            errors.Add(Result.Fail("Enter the buyer's name (2–80 characters).", "buyerName"));
        }

        if (amount is <= 0 or > 10_000_000_000m)
        {
            errors.Add(Result.Fail("Enter a sale amount greater than 0.", "amount"));
        }

        if (soldOn is { } d && d.Date > _clock.GetLocalNow().Date)
        {
            errors.Add(Result.Fail("The sale date can't be in the future.", "soldOn"));
        }

        return errors;
    }

    public IReadOnlyList<Sale> Sales()
    {
        session.RequireAdmin();
        return sales.List();
    }

    // ---- favorites ----

    public bool IsFavorite(long propertyId) => properties.IsFavorite(session.RequireUser().Id, propertyId);
    public HashSet<long> FavoriteIds() => properties.FavoriteIds(session.RequireUser().Id);
    public void SetFavorite(long propertyId, bool favorite) => properties.SetFavorite(session.RequireUser().Id, propertyId, favorite);

    // ---- validation ----

    public static Result Validate(PropertyDraft d, int currentYear)
    {
        ArgumentNullException.ThrowIfNull(d);
        var title = d.Title?.Trim() ?? "";
        var location = d.Location?.Trim() ?? "";

        if (title.Length is < 3 or > 80)
        {
            return Result.Fail("Title must be 3–80 characters.", nameof(d.Title));
        }

        if (location.Length is < 2 or > 100)
        {
            return Result.Fail("Location must be 2–100 characters.", nameof(d.Location));
        }

        if ((d.Description?.Length ?? 0) > 2000)
        {
            return Result.Fail("Description must be 2000 characters or fewer.", nameof(d.Description));
        }

        if (d.Price <= 0 || d.Price > 10_000_000_000m)
        {
            return Result.Fail("Enter a price greater than 0.", nameof(d.Price));
        }

        if (d.SizeM2 is <= 0 or > 1_000_000 || double.IsNaN(d.SizeM2))
        {
            return Result.Fail("Enter a size greater than 0 m².", nameof(d.SizeM2));
        }

        if (d.Bedrooms is < 0 or > 50)
        {
            return Result.Fail("Bedrooms must be between 0 and 50.", nameof(d.Bedrooms));
        }

        if (d.Bathrooms is < 0 or > 50)
        {
            return Result.Fail("Bathrooms must be between 0 and 50.", nameof(d.Bathrooms));
        }

        // Coming-soon projects can be finished a few years from now.
        if (d.YearBuilt < 1800 || d.YearBuilt > currentYear + 5)
        {
            return Result.Fail($"Year built must be between 1800 and {currentYear + 5}.", nameof(d.YearBuilt));
        }

        return Result.Success();
    }

    private static PropertyDraft Normalize(PropertyDraft d) => d with
    {
        Title = d.Title.Trim(),
        Location = d.Location.Trim(),
        Description = (d.Description ?? "").Trim(),
    };

    private Property RequireEditable(long id)
    {
        var p = properties.GetById(id) ?? throw new InvalidOperationException("Listing not found.");
        return CanEdit(p) ? p : throw new PermissionDeniedException("You can only change your own listings.");
    }
}
