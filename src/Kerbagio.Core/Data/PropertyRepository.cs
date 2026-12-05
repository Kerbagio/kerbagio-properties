using System.Text;
using Dapper;
using Kerbagio.Core.Models;

namespace Kerbagio.Core.Data;

public sealed class PropertyRepository(Database db)
{
    private const string SelectProperty =
        """
        SELECT p.id, p.owner_id, p.title, p.location, p.description, p.price, p.size_m2,
               p.bedrooms, p.bathrooms, p.year_built, p.status, p.approval, p.review_note, p.created_at, p.updated_at,
               COALESCE(NULLIF(u.full_name, ''), u.username) AS owner_name,
               (SELECT i.file_name FROM property_images i WHERE i.property_id = p.id
                ORDER BY i.sort_order, i.id LIMIT 1) AS cover_image,
               (SELECT COUNT(*) FROM property_images i WHERE i.property_id = p.id) AS image_count
        FROM properties p
        JOIN users u ON u.id = p.owner_id
        """;

    public Property? GetById(long id)
    {
        using var c = db.Open();
        return c.QuerySingleOrDefault<Property>(SelectProperty + " WHERE p.id = @id", new { id });
    }

    /// <summary>
    /// Filtered search. Every filter is a SQL parameter: v1 filtered in memory after
    /// re-reading properties.csv, and a comma in a location broke the file.
    /// </summary>
    /// <param name="query">Filters.</param>
    /// <param name="viewerId">Signed-in user, for the favorites filter.</param>
    public IReadOnlyList<Property> Search(PropertyQuery query, long viewerId)
    {
        ArgumentNullException.ThrowIfNull(query);
        var sql = new StringBuilder(SelectProperty).Append(" WHERE 1 = 1");
        var args = new DynamicParameters();

        if (!string.IsNullOrWhiteSpace(query.Text))
        {
            sql.Append(" AND (p.title LIKE @text ESCAPE '\\' OR p.location LIKE @text ESCAPE '\\' OR p.description LIKE @text ESCAPE '\\')");
            args.Add("text", "%" + EscapeLike(query.Text.Trim()) + "%");
        }

        AddRange(sql, args, "p.price >= @minPrice", "minPrice", query.MinPrice);
        AddRange(sql, args, "p.price <= @maxPrice", "maxPrice", query.MaxPrice);
        AddRange(sql, args, "p.bedrooms >= @minBeds", "minBeds", query.MinBedrooms);
        AddRange(sql, args, "p.bathrooms >= @minBaths", "minBaths", query.MinBathrooms);
        AddRange(sql, args, "p.size_m2 >= @minSize", "minSize", query.MinSize);
        AddRange(sql, args, "p.year_built >= @minYear", "minYear", query.MinYear);
        AddRange(sql, args, "p.owner_id = @ownerId", "ownerId", query.OwnerId);

        if (query.Status is { } status)
        {
            sql.Append(" AND p.status = @status");
            args.Add("status", (int)status);
        }
        else if (!query.IncludeSold)
        {
            sql.Append(" AND p.status <> @sold");
            args.Add("sold", (int)ListingStatus.Sold);
        }

        if (query.Approval is { } approval)
        {
            sql.Append(" AND p.approval = @approval");
            args.Add("approval", (int)approval);
        }

        if (query.FavoritesOnly)
        {
            sql.Append(" AND EXISTS (SELECT 1 FROM favorites f WHERE f.property_id = p.id AND f.user_id = @viewerId)");
            args.Add("viewerId", viewerId);
        }

        sql.Append(query.Sort switch
        {
            PropertySort.PriceLowToHigh => " ORDER BY p.price ASC, p.id DESC",
            PropertySort.PriceHighToLow => " ORDER BY p.price DESC, p.id DESC",
            PropertySort.SizeLargest => " ORDER BY p.size_m2 DESC, p.id DESC",
            PropertySort.PricePerM2Lowest => " ORDER BY p.price / NULLIF(p.size_m2, 0) ASC, p.id DESC",
            _ => " ORDER BY p.created_at DESC, p.id DESC",
        });

        using var c = db.Open();
        return c.Query<Property>(sql.ToString(), args).AsList();
    }

    public long Insert(long ownerId, PropertyDraft d, ApprovalState approval)
    {
        ArgumentNullException.ThrowIfNull(d);
        var now = DateTime.UtcNow;
        using var c = db.Open();
        return c.ExecuteScalar<long>(
            """
            INSERT INTO properties (owner_id, title, location, description, price, size_m2, bedrooms,
                                    bathrooms, year_built, status, approval, created_at, updated_at)
            VALUES (@ownerId, @Title, @Location, @Description, @Price, @SizeM2, @Bedrooms,
                    @Bathrooms, @YearBuilt, @Status, @approval, @now, @now)
            RETURNING id
            """,
            new
            {
                ownerId, d.Title, d.Location, d.Description, d.Price, d.SizeM2, d.Bedrooms,
                d.Bathrooms, d.YearBuilt, d.Status, approval, now,
            });
    }

    public void Update(long id, PropertyDraft d)
    {
        ArgumentNullException.ThrowIfNull(d);
        using var c = db.Open();
        c.Execute(
            """
            UPDATE properties SET title = @Title, location = @Location, description = @Description,
                price = @Price, size_m2 = @SizeM2, bedrooms = @Bedrooms, bathrooms = @Bathrooms,
                year_built = @YearBuilt, status = @Status, updated_at = @now
            WHERE id = @id
            """,
            new
            {
                id, d.Title, d.Location, d.Description, d.Price, d.SizeM2, d.Bedrooms,
                d.Bathrooms, d.YearBuilt, d.Status, now = DateTime.UtcNow,
            });
    }

    /// <summary>Sets the review state. A null note keeps the current one.</summary>
    public void SetApproval(long id, ApprovalState approval, string? note = null)
    {
        using var c = db.Open();
        c.Execute(
            "UPDATE properties SET approval = @approval, review_note = COALESCE(@note, review_note), updated_at = @now WHERE id = @id",
            new { id, approval, note, now = DateTime.UtcNow });
    }

    public void SetStatus(long id, ListingStatus status)
    {
        using var c = db.Open();
        c.Execute("UPDATE properties SET status = @status, updated_at = @now WHERE id = @id",
            new { id, status, now = DateTime.UtcNow });
    }

    public void Delete(long id)
    {
        using var c = db.Open();
        c.Execute("DELETE FROM properties WHERE id = @id", new { id });
    }

    // ---- images & documents ----

    public IReadOnlyList<PropertyImage> GetImages(long propertyId)
    {
        using var c = db.Open();
        return c.Query<PropertyImage>(
            "SELECT id, property_id, file_name, sort_order FROM property_images WHERE property_id = @propertyId ORDER BY sort_order, id",
            new { propertyId }).AsList();
    }

    public void AddImage(long propertyId, string fileName)
    {
        using var c = db.Open();
        c.Execute(
            """
            INSERT INTO property_images (property_id, file_name, sort_order)
            VALUES (@propertyId, @fileName,
                    (SELECT COALESCE(MAX(sort_order), -1) + 1 FROM property_images WHERE property_id = @propertyId))
            """, new { propertyId, fileName });
    }

    public void RemoveImage(long imageId)
    {
        using var c = db.Open();
        c.Execute("DELETE FROM property_images WHERE id = @imageId", new { imageId });
    }

    public IReadOnlyList<PropertyDocument> GetDocuments(long propertyId)
    {
        using var c = db.Open();
        return c.Query<PropertyDocument>(
            "SELECT id, property_id, file_name, original_name FROM property_documents WHERE property_id = @propertyId ORDER BY id",
            new { propertyId }).AsList();
    }

    public void AddDocument(long propertyId, string fileName, string originalName)
    {
        using var c = db.Open();
        c.Execute(
            "INSERT INTO property_documents (property_id, file_name, original_name) VALUES (@propertyId, @fileName, @originalName)",
            new { propertyId, fileName, originalName });
    }

    public void RemoveDocument(long documentId)
    {
        using var c = db.Open();
        c.Execute("DELETE FROM property_documents WHERE id = @documentId", new { documentId });
    }

    // ---- favorites ----

    public bool IsFavorite(long userId, long propertyId)
    {
        using var c = db.Open();
        return c.ExecuteScalar<long>(
            "SELECT COUNT(*) FROM favorites WHERE user_id = @userId AND property_id = @propertyId",
            new { userId, propertyId }) > 0;
    }

    public HashSet<long> FavoriteIds(long userId)
    {
        using var c = db.Open();
        return c.Query<long>("SELECT property_id FROM favorites WHERE user_id = @userId", new { userId }).ToHashSet();
    }

    public void SetFavorite(long userId, long propertyId, bool favorite)
    {
        using var c = db.Open();
        c.Execute(favorite
                ? "INSERT OR IGNORE INTO favorites (user_id, property_id) VALUES (@userId, @propertyId)"
                : "DELETE FROM favorites WHERE user_id = @userId AND property_id = @propertyId",
            new { userId, propertyId });
    }

    private static void AddRange<T>(StringBuilder sql, DynamicParameters args, string clause, string name, T? value)
        where T : struct
    {
        if (value is { } v)
        {
            sql.Append(" AND ").Append(clause);
            args.Add(name, v);
        }
    }

    internal static string EscapeLike(string text) =>
        text.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal);
}
