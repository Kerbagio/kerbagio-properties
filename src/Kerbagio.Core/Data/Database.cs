using Dapper;
using Microsoft.Data.Sqlite;

namespace Kerbagio.Core.Data;

/// <summary>
/// SQLite database with versioned migrations (PRAGMA user_version).
/// Replaces the v1 CSV files (Users.csv, properties.csv, transactions.csv ...).
/// </summary>
public sealed class Database : IDisposable
{
    private readonly SqliteConnection? _keepAlive;

    static Database()
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;
    }

    public string ConnectionString { get; }

    private Database(string connectionString, bool keepAlive)
    {
        ConnectionString = connectionString;
        if (keepAlive)
        {
            // An in-memory database lives only while at least one connection is open.
            _keepAlive = new SqliteConnection(connectionString);
            _keepAlive.Open();
        }
    }

    public static Database OpenFile(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        var cs = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            ForeignKeys = true,
            Mode = SqliteOpenMode.ReadWriteCreate,
        }.ToString();
        var db = new Database(cs, keepAlive: false);
        db.Migrate();
        using var c = db.Open();
        c.Execute("PRAGMA journal_mode=WAL;");
        return db;
    }

    /// <summary>Private in-memory database, used by the tests.</summary>
    public static Database InMemory()
    {
        var cs = new SqliteConnectionStringBuilder
        {
            DataSource = "kerbagio-" + Guid.NewGuid().ToString("N"),
            Mode = SqliteOpenMode.Memory,
            Cache = SqliteCacheMode.Shared,
            ForeignKeys = true,
        }.ToString();
        var db = new Database(cs, keepAlive: true);
        db.Migrate();
        return db;
    }

    public SqliteConnection Open()
    {
        var c = new SqliteConnection(ConnectionString);
        c.Open();
        return c;
    }

    public int SchemaVersion
    {
        get
        {
            using var c = Open();
            return c.ExecuteScalar<int>("PRAGMA user_version;");
        }
    }

    private void Migrate()
    {
        using var c = Open();
        var version = c.ExecuteScalar<int>("PRAGMA user_version;");
        for (var i = version; i < Migrations.Length; i++)
        {
            using var tx = c.BeginTransaction();
            c.Execute(Migrations[i], transaction: tx);
            c.Execute($"PRAGMA user_version = {i + 1};", transaction: tx);
            tx.Commit();
        }
    }

    // Append new migrations at the end; never edit one that has shipped.
    private static readonly string[] Migrations =
    [
        """
        CREATE TABLE users (
            id            INTEGER PRIMARY KEY AUTOINCREMENT,
            username      TEXT    NOT NULL UNIQUE COLLATE NOCASE,
            email         TEXT    NOT NULL,
            full_name     TEXT    NOT NULL DEFAULT '',
            password_hash TEXT    NOT NULL,
            role          INTEGER NOT NULL DEFAULT 0,
            created_at    TEXT    NOT NULL
        );

        CREATE TABLE properties (
            id          INTEGER PRIMARY KEY AUTOINCREMENT,
            owner_id    INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
            title       TEXT    NOT NULL,
            location    TEXT    NOT NULL,
            description TEXT    NOT NULL DEFAULT '',
            price       NUMERIC NOT NULL,
            size_m2     REAL    NOT NULL,
            bedrooms    INTEGER NOT NULL,
            bathrooms   INTEGER NOT NULL,
            year_built  INTEGER NOT NULL,
            status      INTEGER NOT NULL,
            approval    INTEGER NOT NULL DEFAULT 0,
            created_at  TEXT    NOT NULL,
            updated_at  TEXT    NOT NULL
        );
        CREATE INDEX ix_properties_owner ON properties(owner_id);

        CREATE TABLE property_images (
            id          INTEGER PRIMARY KEY AUTOINCREMENT,
            property_id INTEGER NOT NULL REFERENCES properties(id) ON DELETE CASCADE,
            file_name   TEXT    NOT NULL,
            sort_order  INTEGER NOT NULL DEFAULT 0
        );
        CREATE INDEX ix_images_property ON property_images(property_id);

        CREATE TABLE property_documents (
            id            INTEGER PRIMARY KEY AUTOINCREMENT,
            property_id   INTEGER NOT NULL REFERENCES properties(id) ON DELETE CASCADE,
            file_name     TEXT    NOT NULL,
            original_name TEXT    NOT NULL
        );

        CREATE TABLE favorites (
            user_id     INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
            property_id INTEGER NOT NULL REFERENCES properties(id) ON DELETE CASCADE,
            PRIMARY KEY (user_id, property_id)
        );

        CREATE TABLE sales (
            id          INTEGER PRIMARY KEY AUTOINCREMENT,
            property_id INTEGER NOT NULL REFERENCES properties(id) ON DELETE CASCADE,
            buyer_name  TEXT    NOT NULL,
            amount      NUMERIC NOT NULL,
            sold_on     TEXT    NOT NULL,
            recorded_by INTEGER NOT NULL
        );

        CREATE TABLE inquiries (
            id          INTEGER PRIMARY KEY AUTOINCREMENT,
            property_id INTEGER NOT NULL REFERENCES properties(id) ON DELETE CASCADE,
            sender_id   INTEGER NULL REFERENCES users(id) ON DELETE SET NULL,
            name        TEXT    NOT NULL,
            email       TEXT    NOT NULL,
            message     TEXT    NOT NULL,
            created_at  TEXT    NOT NULL,
            is_read     INTEGER NOT NULL DEFAULT 0
        );

        CREATE TABLE face_templates (
            id         INTEGER PRIMARY KEY AUTOINCREMENT,
            user_id    INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
            embedding  BLOB    NOT NULL,
            created_at TEXT    NOT NULL
        );
        """,
        // 2: the administrator's explanation when they request changes to a listing.
        """
        ALTER TABLE properties ADD COLUMN review_note TEXT NOT NULL DEFAULT '';
        """,
    ];

    public void Dispose() => _keepAlive?.Dispose();
}
