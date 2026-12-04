namespace Kerbagio.Core;

/// <summary>Outcome of an operation that can fail for a user-facing reason.</summary>
public sealed class Result
{
    private Result(bool ok, string? error, string? field)
    {
        Ok = ok;
        Error = error;
        Field = field;
    }

    public bool Ok { get; }

    /// <summary>Message to show the user when <see cref="Ok"/> is false.</summary>
    public string? Error { get; }

    /// <summary>Name of the input the error belongs to, so the UI can show it next to that field.</summary>
    public string? Field { get; }

    public static Result Success() => new(true, null, null);
    public static Result Fail(string error, string? field = null) => new(false, error, field);
}

public sealed class Result<T>
{
    private Result(T? value, string? error, string? field)
    {
        Value = value;
        Error = error;
        Field = field;
    }

    public T? Value { get; }
    public string? Error { get; }
    public string? Field { get; }
    public bool Ok => Error is null;

    public static Result<T> Success(T value) => new(value, null, null);
    public static Result<T> Fail(string error, string? field = null) => new(default, error, field);
}

/// <summary>Thrown when the signed-in user is not allowed to perform an action.</summary>
public sealed class PermissionDeniedException(string message) : Exception(message);
