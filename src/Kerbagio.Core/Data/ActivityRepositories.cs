using Dapper;
using Kerbagio.Core.Models;

namespace Kerbagio.Core.Data;

public sealed class SaleRepository(Database db)
{
    public long Insert(Sale sale)
    {
        ArgumentNullException.ThrowIfNull(sale);
        using var c = db.Open();
        sale.Id = c.ExecuteScalar<long>(
            """
            INSERT INTO sales (property_id, buyer_name, amount, sold_on, recorded_by)
            VALUES (@PropertyId, @BuyerName, @Amount, @SoldOn, @RecordedBy)
            RETURNING id
            """, sale);
        return sale.Id;
    }

    public IReadOnlyList<Sale> List()
    {
        using var c = db.Open();
        return c.Query<Sale>(
            """
            SELECT s.id, s.property_id, s.buyer_name, s.amount, s.sold_on, s.recorded_by,
                   p.title AS property_title, p.location AS property_location, p.price AS asking_price
            FROM sales s JOIN properties p ON p.id = s.property_id
            ORDER BY s.sold_on DESC, s.id DESC
            """).AsList();
    }
}

public sealed class InquiryRepository(Database db)
{
    private const string Select =
        """
        SELECT q.id, q.property_id, q.sender_id, q.name, q.email, q.message, q.created_at, q.is_read,
               p.title AS property_title, p.owner_id
        FROM inquiries q JOIN properties p ON p.id = q.property_id
        """;

    public long Insert(Inquiry inquiry)
    {
        ArgumentNullException.ThrowIfNull(inquiry);
        using var c = db.Open();
        inquiry.CreatedAt = DateTime.UtcNow;
        inquiry.Id = c.ExecuteScalar<long>(
            """
            INSERT INTO inquiries (property_id, sender_id, name, email, message, created_at, is_read)
            VALUES (@PropertyId, @SenderId, @Name, @Email, @Message, @CreatedAt, 0)
            RETURNING id
            """, inquiry);
        return inquiry.Id;
    }

    /// <summary>Inquiries about listings owned by <paramref name="ownerId"/>, or all when null.</summary>
    public IReadOnlyList<Inquiry> ListForOwner(long? ownerId)
    {
        using var c = db.Open();
        return ownerId is null
            ? c.Query<Inquiry>(Select + " ORDER BY q.created_at DESC, q.id DESC").AsList()
            : c.Query<Inquiry>(Select + " WHERE p.owner_id = @ownerId ORDER BY q.created_at DESC, q.id DESC",
                new { ownerId }).AsList();
    }

    public Inquiry? GetById(long id)
    {
        using var c = db.Open();
        return c.QuerySingleOrDefault<Inquiry>(Select + " WHERE q.id = @id", new { id });
    }

    public int CountUnread(long? ownerId)
    {
        using var c = db.Open();
        return ownerId is null
            ? c.ExecuteScalar<int>("SELECT COUNT(*) FROM inquiries WHERE is_read = 0")
            : c.ExecuteScalar<int>(
                "SELECT COUNT(*) FROM inquiries q JOIN properties p ON p.id = q.property_id WHERE q.is_read = 0 AND p.owner_id = @ownerId",
                new { ownerId });
    }

    public void MarkRead(long id, bool read)
    {
        using var c = db.Open();
        c.Execute("UPDATE inquiries SET is_read = @read WHERE id = @id", new { id, read });
    }

    public void Delete(long id)
    {
        using var c = db.Open();
        c.Execute("DELETE FROM inquiries WHERE id = @id", new { id });
    }
}

public sealed class FaceTemplateRepository(Database db)
{
    public void ReplaceForUser(long userId, IEnumerable<float[]> embeddings)
    {
        ArgumentNullException.ThrowIfNull(embeddings);
        using var c = db.Open();
        using var tx = c.BeginTransaction();
        c.Execute("DELETE FROM face_templates WHERE user_id = @userId", new { userId }, tx);
        var now = DateTime.UtcNow;
        foreach (var e in embeddings)
        {
            c.Execute(
                "INSERT INTO face_templates (user_id, embedding, created_at) VALUES (@userId, @blob, @now)",
                new { userId, blob = ToBytes(e), now }, tx);
        }

        tx.Commit();
    }

    public void DeleteForUser(long userId)
    {
        using var c = db.Open();
        c.Execute("DELETE FROM face_templates WHERE user_id = @userId", new { userId });
    }

    public bool HasTemplates(long userId)
    {
        using var c = db.Open();
        return c.ExecuteScalar<long>("SELECT COUNT(*) FROM face_templates WHERE user_id = @userId", new { userId }) > 0;
    }

    public IReadOnlyList<FaceTemplate> ListAll()
    {
        using var c = db.Open();
        return c.Query<(long Id, long UserId, byte[] Embedding, DateTime CreatedAt)>(
                "SELECT id, user_id, embedding, created_at FROM face_templates")
            .Select(r => new FaceTemplate
            {
                Id = r.Id,
                UserId = r.UserId,
                Embedding = FromBytes(r.Embedding),
                CreatedAt = r.CreatedAt,
            })
            .AsList();
    }

    internal static byte[] ToBytes(float[] v)
    {
        var bytes = new byte[v.Length * sizeof(float)];
        Buffer.BlockCopy(v, 0, bytes, 0, bytes.Length);
        return bytes;
    }

    internal static float[] FromBytes(byte[] bytes)
    {
        var v = new float[bytes.Length / sizeof(float)];
        Buffer.BlockCopy(bytes, 0, v, 0, v.Length * sizeof(float));
        return v;
    }
}
