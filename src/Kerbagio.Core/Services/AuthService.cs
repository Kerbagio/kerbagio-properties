using System.Net.Mail;
using System.Text.RegularExpressions;
using Kerbagio.Core.Data;
using Kerbagio.Core.Models;
using Kerbagio.Core.Security;

namespace Kerbagio.Core.Services;

/// <summary>Who is signed in. Replaces the v1 static Session.CurrentOwnerId string.</summary>
public sealed class UserSession
{
    public User? Current { get; private set; }

    public bool IsSignedIn => Current is not null;
    public bool IsAdmin => Current?.IsAdmin == true;

    public User RequireUser() =>
        Current ?? throw new PermissionDeniedException("You need to sign in first.");

    public User RequireAdmin()
    {
        var user = RequireUser();
        return user.IsAdmin ? user : throw new PermissionDeniedException("Only administrators can do this.");
    }

    public event EventHandler? Changed;

    internal void Set(User? user)
    {
        Current = user;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Reloads the signed-in user after a profile or role change.</summary>
    internal void Refresh(User user)
    {
        if (Current?.Id == user.Id)
        {
            Set(user);
        }
    }
}

public sealed partial class AuthService(UserRepository users, PasswordHasher hasher, UserSession session, TimeProvider? clock = null)
{
    public const int MaxFailedAttempts = 5;
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromSeconds(30);

    private readonly TimeProvider _clock = clock ?? TimeProvider.System;
    private readonly Dictionary<string, (int Count, DateTimeOffset LockedUntil)> _failures =
        new(StringComparer.OrdinalIgnoreCase);

    /// <summary>First launch: there are no accounts yet, so the UI asks for an administrator.</summary>
    public bool NeedsInitialAdmin => !users.Any();

    public Result<User> Register(string username, string email, string password, string fullName, bool asAdmin = false)
    {
        username = (username ?? "").Trim();
        email = (email ?? "").Trim();
        fullName = (fullName ?? "").Trim();

        if (ValidateUsername(username) is { } usernameError)
        {
            return Result<User>.Fail(usernameError, nameof(username));
        }

        if (!IsValidEmail(email))
        {
            return Result<User>.Fail("Enter a valid email address, like name@example.com.", nameof(email));
        }

        if (ValidatePassword(password) is { } passwordError)
        {
            return Result<User>.Fail(passwordError, nameof(password));
        }

        if (fullName.Length > 80)
        {
            return Result<User>.Fail("Full name must be 80 characters or fewer.", nameof(fullName));
        }

        if (users.GetByUsername(username) is not null)
        {
            return Result<User>.Fail("That username is taken. Try another one.", nameof(username));
        }

        // Only the very first account may make itself an administrator.
        if (asAdmin && users.Any())
        {
            throw new PermissionDeniedException("Administrator accounts are created by another administrator.");
        }

        var user = new User
        {
            Username = username,
            Email = email,
            FullName = fullName,
            PasswordHash = hasher.Hash(password),
            Role = asAdmin ? UserRole.Admin : UserRole.User,
        };
        users.Insert(user);
        return Result<User>.Success(user);
    }

    public Result<User> SignIn(string username, string password)
    {
        username = (username ?? "").Trim();
        var now = _clock.GetUtcNow();

        if (_failures.TryGetValue(username, out var f) && f.LockedUntil > now)
        {
            var seconds = (int)Math.Ceiling((f.LockedUntil - now).TotalSeconds);
            return Result<User>.Fail($"Too many failed attempts. Try again in {seconds} s.");
        }

        var user = users.GetByUsername(username);
        if (user is null || !hasher.Verify(password ?? "", user.PasswordHash))
        {
            var count = (_failures.TryGetValue(username, out f) ? f.Count : 0) + 1;
            _failures[username] = count >= MaxFailedAttempts
                ? (0, now + LockoutDuration)
                : (count, DateTimeOffset.MinValue);
            // Same message for unknown user and wrong password: don't reveal which usernames exist.
            return Result<User>.Fail("Wrong username or password.");
        }

        _failures.Remove(username);
        if (hasher.NeedsRehash(user.PasswordHash))
        {
            user.PasswordHash = hasher.Hash(password!);
            users.UpdatePasswordHash(user.Id, user.PasswordHash);
        }

        session.Set(user);
        return Result<User>.Success(user);
    }

    /// <summary>Signs in a user whose identity was verified another way (Face ID).</summary>
    public User SignInVerified(long userId)
    {
        var user = users.GetById(userId) ?? throw new InvalidOperationException("The account no longer exists.");
        session.Set(user);
        return user;
    }

    public void SignOut() => session.Set(null);

    /// <summary>
    /// Re-checks the signed-in user's password before a sensitive change (like setting up
    /// Face ID), so someone at an unlocked computer can't enroll their own face.
    /// </summary>
    public bool ConfirmPassword(string password) =>
        hasher.Verify(password ?? "", session.RequireUser().PasswordHash);

    public Result ChangePassword(string currentPassword, string newPassword)
    {
        var user = session.RequireUser();
        if (!hasher.Verify(currentPassword ?? "", user.PasswordHash))
        {
            return Result.Fail("Your current password is not correct.", nameof(currentPassword));
        }

        if (ValidatePassword(newPassword) is { } error)
        {
            return Result.Fail(error, nameof(newPassword));
        }

        user.PasswordHash = hasher.Hash(newPassword);
        users.UpdatePasswordHash(user.Id, user.PasswordHash);
        return Result.Success();
    }

    public Result UpdateProfile(string fullName, string email)
    {
        var user = session.RequireUser();
        fullName = (fullName ?? "").Trim();
        email = (email ?? "").Trim();
        if (!IsValidEmail(email))
        {
            return Result.Fail("Enter a valid email address.", nameof(email));
        }

        if (fullName.Length > 80)
        {
            return Result.Fail("Full name must be 80 characters or fewer.", nameof(fullName));
        }

        users.UpdateProfile(user.Id, fullName, email);
        session.Refresh(users.GetById(user.Id)!);
        return Result.Success();
    }

    // ---- administration ----

    public IReadOnlyList<User> ListUsers()
    {
        session.RequireAdmin();
        return users.List();
    }

    public Result SetRole(long userId, UserRole role)
    {
        var admin = session.RequireAdmin();
        var target = users.GetById(userId);
        if (target is null)
        {
            return Result.Fail("That account no longer exists.");
        }

        if (target.Role == UserRole.Admin && role != UserRole.Admin && users.CountAdmins() <= 1)
        {
            return Result.Fail("There must always be at least one administrator.");
        }

        users.UpdateRole(userId, role);
        if (target.Id == admin.Id)
        {
            session.Refresh(users.GetById(userId)!);
        }

        return Result.Success();
    }

    public Result DeleteUser(long userId)
    {
        var admin = session.RequireAdmin();
        if (userId == admin.Id)
        {
            return Result.Fail("You can't delete your own account while signed in.");
        }

        var target = users.GetById(userId);
        if (target is null)
        {
            return Result.Success();
        }

        if (target.IsAdmin && users.CountAdmins() <= 1)
        {
            return Result.Fail("There must always be at least one administrator.");
        }

        users.Delete(userId);
        return Result.Success();
    }

    // ---- validation ----

    public static string? ValidateUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return "Choose a username.";
        }

        return UsernamePattern().IsMatch(username)
            ? null
            : "Username must be 3–32 characters: letters, numbers, dot, dash or underscore.";
    }

    public static string? ValidatePassword(string? password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
        {
            return "Password must be at least 8 characters.";
        }

        if (password.Length > 128)
        {
            return "Password must be 128 characters or fewer.";
        }

        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
        {
            return "Password must contain at least one letter and one number.";
        }

        return null;
    }

    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email) || email.Length > 254)
        {
            return false;
        }

        try
        {
            var addr = new MailAddress(email);
            return addr.Address == email && addr.Host.Contains('.', StringComparison.Ordinal);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    [GeneratedRegex("^[A-Za-z0-9._-]{3,32}$")]
    private static partial Regex UsernamePattern();
}
