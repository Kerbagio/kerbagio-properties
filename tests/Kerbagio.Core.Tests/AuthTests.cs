using Kerbagio.Core.Models;
using Kerbagio.Core.Security;
using Kerbagio.Core.Services;

namespace Kerbagio.Core.Tests;

public class PasswordHasherTests
{
    private readonly PasswordHasher _hasher = new(1_000);

    [Fact]
    public void Hash_then_verify_round_trips()
    {
        var stored = _hasher.Hash("hunter2-but-longer");
        Assert.True(_hasher.Verify("hunter2-but-longer", stored));
        Assert.False(_hasher.Verify("hunter2-but-longer!", stored));
    }

    [Fact]
    public void Same_password_gets_a_different_salt_each_time()
    {
        // v1 stored unsalted SHA-256, so equal passwords had equal hashes.
        Assert.NotEqual(_hasher.Hash("same password 1"), _hasher.Hash("same password 1"));
    }

    [Fact]
    public void Stored_format_names_scheme_and_iterations()
    {
        var parts = _hasher.Hash("abc12345").Split('$');
        Assert.Equal(4, parts.Length);
        Assert.Equal("pbkdf2-sha256", parts[0]);
        Assert.Equal("1000", parts[1]);
    }

    [Theory]
    [InlineData("")]
    [InlineData("a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3")] // v1-style SHA-256 of "123"
    [InlineData("pbkdf2-sha256$abc$AAAA$AAAA")]
    [InlineData("pbkdf2-sha256$1000$not base64!$AAAA")]
    [InlineData("md5$1$a$b")]
    public void Malformed_or_legacy_hashes_never_verify(string stored)
    {
        Assert.False(_hasher.Verify("123", stored));
    }

    [Fact]
    public void Weaker_hashes_need_rehash()
    {
        var weak = new PasswordHasher(10).Hash("abc12345");
        Assert.True(_hasher.NeedsRehash(weak));
        Assert.False(_hasher.NeedsRehash(_hasher.Hash("abc12345")));
    }
}

public class AuthServiceTests
{
    [Fact]
    public void First_account_can_be_admin_and_later_ones_cannot()
    {
        using var h = new TestHost();
        Assert.True(h.App.Auth.NeedsInitialAdmin);

        var admin = h.App.Auth.Register("owner", "owner@example.com", TestHost.Password, "Owner", asAdmin: true);
        Assert.True(admin.Ok);
        Assert.Equal(UserRole.Admin, admin.Value!.Role);
        Assert.False(h.App.Auth.NeedsInitialAdmin);

        Assert.Throws<PermissionDeniedException>(() =>
            h.App.Auth.Register("sneaky", "s@example.com", TestHost.Password, "", asAdmin: true));
        Assert.Equal(UserRole.User, h.CreateUser("normal").Role);
    }

    [Theory]
    [InlineData("ab", "a@example.com", "abcdefg1", "username")]
    [InlineData("has space", "a@example.com", "abcdefg1", "username")]
    [InlineData("valid", "not-an-email", "abcdefg1", "email")]
    [InlineData("valid", "a@localhost", "abcdefg1", "email")]
    [InlineData("valid", "a@example.com", "short1", "password")]
    [InlineData("valid", "a@example.com", "onlyletters", "password")]
    [InlineData("valid", "a@example.com", "12345678", "password")]
    public void Register_rejects_invalid_input_and_names_the_field(string user, string email, string password, string field)
    {
        using var h = new TestHost();
        var r = h.App.Auth.Register(user, email, password, "");
        Assert.False(r.Ok);
        Assert.Equal(field, r.Field);
    }

    [Fact]
    public void Usernames_are_unique_ignoring_case()
    {
        using var h = new TestHost().WithAdmin("Anthony");
        var r = h.App.Auth.Register("anthony", "x@example.com", TestHost.Password, "");
        Assert.False(r.Ok);
        Assert.Equal("username", r.Field);
    }

    [Fact]
    public void Sign_in_with_any_case_username_and_correct_password()
    {
        using var h = new TestHost().WithAdmin("Anthony");
        var r = h.App.Auth.SignIn("  ANTHONY ", TestHost.Password);
        Assert.True(r.Ok);
        Assert.True(h.App.Session.IsAdmin);
    }

    [Fact]
    public void Unknown_user_and_wrong_password_get_the_same_message()
    {
        using var h = new TestHost().WithAdmin();
        var unknown = h.App.Auth.SignIn("nobody", TestHost.Password);
        var wrong = h.App.Auth.SignIn("admin", "wrong password 1");
        Assert.False(unknown.Ok);
        Assert.Equal(unknown.Error, wrong.Error);
        Assert.False(h.App.Session.IsSignedIn);
    }

    [Fact]
    public void Five_failures_lock_the_account_for_30_seconds()
    {
        using var h = new TestHost().WithAdmin();
        for (var i = 0; i < AuthService.MaxFailedAttempts; i++)
        {
            h.App.Auth.SignIn("admin", "wrong password 1");
        }

        var locked = h.App.Auth.SignIn("admin", TestHost.Password);
        Assert.False(locked.Ok);
        Assert.Contains("Too many failed attempts", locked.Error, StringComparison.Ordinal);

        h.Clock.Advance(AuthService.LockoutDuration + TimeSpan.FromSeconds(1));
        Assert.True(h.App.Auth.SignIn("admin", TestHost.Password).Ok);
    }

    [Fact]
    public void Successful_sign_in_resets_the_failure_count()
    {
        using var h = new TestHost().WithAdmin();
        for (var i = 0; i < AuthService.MaxFailedAttempts - 1; i++)
        {
            h.App.Auth.SignIn("admin", "wrong password 1");
        }

        Assert.True(h.App.Auth.SignIn("admin", TestHost.Password).Ok);
        h.App.Auth.SignIn("admin", "wrong password 1");
        Assert.True(h.App.Auth.SignIn("admin", TestHost.Password).Ok);
    }

    [Fact]
    public void Change_password_checks_the_current_one()
    {
        using var h = new TestHost().WithAdmin();
        h.SignIn(h.Admin);
        Assert.Equal("currentPassword", h.App.Auth.ChangePassword("nope", "brand new 22").Field);
        Assert.True(h.App.Auth.ChangePassword(TestHost.Password, "brand new 22").Ok);

        h.App.Auth.SignOut();
        Assert.False(h.App.Auth.SignIn("admin", TestHost.Password).Ok);
        Assert.True(h.App.Auth.SignIn("admin", "brand new 22").Ok);
    }

    [Fact]
    public void Confirm_password_rechecks_the_signed_in_user()
    {
        using var h = new TestHost().WithAdmin();
        h.SignIn(h.Admin);
        Assert.True(h.App.Auth.ConfirmPassword(TestHost.Password));
        Assert.False(h.App.Auth.ConfirmPassword("not it 123"));
        h.App.Auth.SignOut();
        Assert.Throws<PermissionDeniedException>(() => h.App.Auth.ConfirmPassword(TestHost.Password));
    }

    [Fact]
    public void Profile_update_refreshes_the_session()
    {
        using var h = new TestHost().WithAdmin();
        h.SignIn(h.Admin);
        Assert.True(h.App.Auth.UpdateProfile("New Name", "new@example.com").Ok);
        Assert.Equal("New Name", h.App.Session.Current!.DisplayName);
    }

    [Fact]
    public void Last_admin_cannot_be_demoted_or_deleted()
    {
        using var h = new TestHost().WithAdmin();
        var other = h.CreateUser("other");
        h.SignIn(h.Admin);

        Assert.False(h.App.Auth.SetRole(h.Admin.Id, UserRole.User).Ok);
        Assert.False(h.App.Auth.DeleteUser(h.Admin.Id).Ok);

        Assert.True(h.App.Auth.SetRole(other.Id, UserRole.Admin).Ok);
        Assert.True(h.App.Auth.SetRole(h.Admin.Id, UserRole.User).Ok);
        Assert.False(h.App.Session.IsAdmin); // the session follows the role change
    }

    [Fact]
    public void Regular_users_cannot_use_admin_functions()
    {
        using var h = new TestHost().WithAdmin();
        var user = h.CreateUser("user1");
        h.SignIn(user);
        Assert.Throws<PermissionDeniedException>(() => h.App.Auth.ListUsers());
        Assert.Throws<PermissionDeniedException>(() => h.App.Auth.DeleteUser(h.Admin.Id));
    }

    [Fact]
    public void Deleting_a_user_removes_their_listings()
    {
        using var h = new TestHost().WithAdmin();
        var user = h.CreateUser("seller");
        var id = h.List(user);
        h.SignIn(h.Admin);
        Assert.True(h.App.Auth.DeleteUser(user.Id).Ok);
        Assert.Null(h.App.Listings.Get(id));
    }
}
