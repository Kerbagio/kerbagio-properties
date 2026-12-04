using Kerbagio.Core.Data;
using Kerbagio.Core.Models;

namespace Kerbagio.Core.Services;

public sealed record FaceMatch(long UserId, double Score);

/// <summary>
/// Compares SFace embeddings (128 numbers that describe a face) with cosine similarity.
/// v1 compared raw webcam pixels with an L2 norm, which changes with lighting and
/// crashed when the camera resolution changed.
/// </summary>
public static class FaceMatcher
{
    /// <summary>OpenCV's published SFace cosine threshold is 0.363; login uses a stricter one.</summary>
    public const double DefaultThreshold = 0.42;

    /// <summary>The best user must beat the runner-up by this much, or the match is ambiguous.</summary>
    public const double DefaultMargin = 0.05;

    public static float[] Normalize(float[] v)
    {
        ArgumentNullException.ThrowIfNull(v);
        double sum = 0;
        foreach (var x in v)
        {
            sum += x * x;
        }

        var norm = Math.Sqrt(sum);
        if (norm == 0)
        {
            return (float[])v.Clone();
        }

        var result = new float[v.Length];
        for (var i = 0; i < v.Length; i++)
        {
            result[i] = (float)(v[i] / norm);
        }

        return result;
    }

    public static double Cosine(float[] a, float[] b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);
        if (a.Length != b.Length || a.Length == 0)
        {
            throw new ArgumentException("Embeddings must have the same, non-zero length.");
        }

        double dot = 0, na = 0, nb = 0;
        for (var i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            na += a[i] * a[i];
            nb += b[i] * b[i];
        }

        return na == 0 || nb == 0 ? 0 : dot / (Math.Sqrt(na) * Math.Sqrt(nb));
    }

    /// <summary>Best matching user for a probe face, or null when nobody is close enough.</summary>
    public static FaceMatch? Identify(
        float[] probe,
        IEnumerable<FaceTemplate> templates,
        double threshold = DefaultThreshold,
        double margin = DefaultMargin)
    {
        ArgumentNullException.ThrowIfNull(templates);
        var perUser = templates
            .Where(t => t.Embedding.Length == probe.Length)
            .GroupBy(t => t.UserId)
            .Select(g => new FaceMatch(g.Key, g.Max(t => Cosine(probe, t.Embedding))))
            .OrderByDescending(m => m.Score)
            .ToList();

        if (perUser.Count == 0 || perUser[0].Score < threshold)
        {
            return null;
        }

        if (perUser.Count > 1 && perUser[0].Score - perUser[1].Score < margin)
        {
            return null;
        }

        return perUser[0];
    }
}

/// <summary>
/// Accepts a Face ID login only after the same user matches in several frames in a row,
/// so one lucky frame can't sign someone in.
/// </summary>
public sealed class FaceLoginTracker(int requiredFrames = 3)
{
    private long? _candidate;
    private int _streak;

    public int RequiredFrames { get; } = requiredFrames;
    public int Streak => _streak;

    /// <returns>The user id once <see cref="RequiredFrames"/> consecutive frames agree; otherwise null.</returns>
    public long? Observe(FaceMatch? match)
    {
        if (match is null)
        {
            _candidate = null;
            _streak = 0;
            return null;
        }

        if (_candidate == match.UserId)
        {
            _streak++;
        }
        else
        {
            _candidate = match.UserId;
            _streak = 1;
        }

        return _streak >= RequiredFrames ? _candidate : null;
    }

    public void Reset()
    {
        _candidate = null;
        _streak = 0;
    }
}

/// <summary>Stores Face ID templates. Only the embeddings are kept, never photos of the user's face.</summary>
public sealed class FaceService(FaceTemplateRepository templates, UserSession session)
{
    public const int EnrollmentSamples = 5;

    public bool IsEnrolled() => session.Current is { } u && templates.HasTemplates(u.Id);

    public Result Enroll(IReadOnlyList<float[]> embeddings)
    {
        ArgumentNullException.ThrowIfNull(embeddings);
        var user = session.RequireUser();
        if (embeddings.Count < 3)
        {
            return Result.Fail("Face ID needs at least 3 good captures. Try again with your face in the frame.");
        }

        // Reject an enrollment where the captures don't look like the same person.
        var normalized = embeddings.Select(FaceMatcher.Normalize).ToList();
        for (var i = 1; i < normalized.Count; i++)
        {
            if (FaceMatcher.Cosine(normalized[0], normalized[i]) < 0.5)
            {
                return Result.Fail("The captures didn't match each other. Make sure only you are in front of the camera.");
            }
        }

        templates.ReplaceForUser(user.Id, normalized);
        return Result.Success();
    }

    public void Remove() => templates.DeleteForUser(session.RequireUser().Id);

    /// <summary>Templates of every enrolled user (used before sign-in, so no session is required).</summary>
    public IReadOnlyList<FaceTemplate> AllTemplates() => templates.ListAll();

    public bool AnyEnrolled() => templates.ListAll().Count > 0;
}
