using Kerbagio.Core.Data;
using Kerbagio.Core.Models;
using Kerbagio.Core.Security;
using Kerbagio.Core.Services;

namespace Kerbagio.Core.Tests;

/// <summary>A clock the tests can move by hand.</summary>
public sealed class ManualClock(DateTimeOffset start) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = start;
    public override DateTimeOffset GetUtcNow() => Now;
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    public void Advance(TimeSpan by) => Now += by;
}

/// <summary>A full app on a private in-memory database and a temp data folder.</summary>
public sealed class TestHost : IDisposable
{
    public static readonly DateTimeOffset Start = new(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly string _root;

    public TestHost()
    {
        _root = Path.Combine(Path.GetTempPath(), "kerbagio-tests", Guid.NewGuid().ToString("N"));
        Clock = new ManualClock(Start);
        // Few iterations: the tests check behavior, not hashing cost.
        App = new KerbagioServices(Database.InMemory(), new AppPaths(Path.Combine(_root, "data"), Path.Combine(_root, "reports")),
            new PasswordHasher(1_000), Clock);
    }

    public KerbagioServices App { get; }
    public ManualClock Clock { get; }
    public string Root => _root;

    public const string Password = "correct horse 9";

    public User Admin { get; private set; } = null!;

    /// <summary>Creates the first account (an administrator) and signs out.</summary>
    public TestHost WithAdmin(string username = "admin")
    {
        Admin = App.Auth.Register(username, "admin@example.com", Password, "Site Admin", asAdmin: true).Value!;
        return this;
    }

    public User CreateUser(string username)
    {
        var r = App.Auth.Register(username, $"{username}@example.com", Password, username.ToUpperInvariant());
        Assert.True(r.Ok, r.Error);
        return r.Value!;
    }

    public void SignIn(User user) => App.Auth.SignInVerified(user.Id);

    public static PropertyDraft Draft(
        string title = "Sea view apartment",
        string location = "Jounieh",
        decimal price = 250_000m,
        double size = 120,
        int bedrooms = 3,
        int bathrooms = 2,
        int year = 2015,
        ListingStatus status = ListingStatus.Available) =>
        new(title, location, "Bright apartment close to the coast.", price, size, bedrooms, bathrooms, year, status);

    /// <summary>Creates a listing as <paramref name="owner"/> and leaves them signed in.</summary>
    public long List(User owner, PropertyDraft? draft = null)
    {
        SignIn(owner);
        var r = App.Listings.Create(draft ?? Draft(), [], []);
        Assert.True(r.Ok, r.Error);
        return r.Value;
    }

    public string TempFile(string name, int bytes = 64)
    {
        var dir = Path.Combine(_root, "incoming");
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, name);
        File.WriteAllBytes(path, new byte[bytes]);
        return path;
    }

    public void Dispose()
    {
        App.Dispose();
        try
        {
            Directory.Delete(_root, recursive: true);
        }
        catch (DirectoryNotFoundException)
        {
        }
    }
}
