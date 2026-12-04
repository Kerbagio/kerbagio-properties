using Dapper;
using Kerbagio.Core.Models;

namespace Kerbagio.Core.Data;

public sealed class UserRepository(Database db)
{
    private const string Columns = "id, username, email, full_name, password_hash, role, created_at";

    public bool Any()
    {
        using var c = db.Open();
        return c.ExecuteScalar<long>("SELECT COUNT(*) FROM users") > 0;
    }

    public User? GetById(long id)
    {
        using var c = db.Open();
        return c.QuerySingleOrDefault<User>($"SELECT {Columns} FROM users WHERE id = @id", new { id });
    }

    public User? GetByUsername(string username)
    {
        using var c = db.Open();
        return c.QuerySingleOrDefault<User>(
            $"SELECT {Columns} FROM users WHERE username = @username", new { username });
    }

    public IReadOnlyList<User> List()
    {
        using var c = db.Open();
        return c.Query<User>($"SELECT {Columns} FROM users ORDER BY role DESC, username").AsList();
    }

    public int CountAdmins()
    {
        using var c = db.Open();
        return c.ExecuteScalar<int>("SELECT COUNT(*) FROM users WHERE role = @role", new { role = UserRole.Admin });
    }

    public long Insert(User user)
    {
        using var c = db.Open();
        user.CreatedAt = DateTime.UtcNow;
        user.Id = c.ExecuteScalar<long>(
            """
            INSERT INTO users (username, email, full_name, password_hash, role, created_at)
            VALUES (@Username, @Email, @FullName, @PasswordHash, @Role, @CreatedAt)
            RETURNING id
            """, user);
        return user.Id;
    }

    public void UpdatePasswordHash(long id, string passwordHash)
    {
        using var c = db.Open();
        c.Execute("UPDATE users SET password_hash = @passwordHash WHERE id = @id", new { id, passwordHash });
    }

    public void UpdateProfile(long id, string fullName, string email)
    {
        using var c = db.Open();
        c.Execute("UPDATE users SET full_name = @fullName, email = @email WHERE id = @id", new { id, fullName, email });
    }

    public void UpdateRole(long id, UserRole role)
    {
        using var c = db.Open();
        c.Execute("UPDATE users SET role = @role WHERE id = @id", new { id, role });
    }

    public void Delete(long id)
    {
        using var c = db.Open();
        c.Execute("DELETE FROM users WHERE id = @id", new { id });
    }
}
