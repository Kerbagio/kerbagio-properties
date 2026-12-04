using Kerbagio.Core.Data;
using Kerbagio.Core.Models;
using Kerbagio.Core.Services;
using Kerbagio.FaceId;

namespace Kerbagio.Core.Tests;

public class FaceMatcherTests
{
    private static float[] Vec(params float[] v) => FaceMatcher.Normalize(v);

    private static FaceTemplate T(long user, params float[] v) => new() { UserId = user, Embedding = Vec(v) };

    [Fact]
    public void Cosine_basics()
    {
        Assert.Equal(1, FaceMatcher.Cosine(Vec(1, 2, 3), Vec(2, 4, 6)), 6);
        Assert.Equal(0, FaceMatcher.Cosine(Vec(1, 0), Vec(0, 1)), 6);
        Assert.Equal(-1, FaceMatcher.Cosine(Vec(1, 0), Vec(-1, 0)), 6);
        Assert.Equal(0, FaceMatcher.Cosine([0, 0], [1, 0]));
        Assert.Throws<ArgumentException>(() => FaceMatcher.Cosine([1], [1, 2]));
    }

    [Fact]
    public void Identify_picks_the_closest_user_above_threshold()
    {
        var templates = new[] { T(1, 1, 0, 0), T(1, 0.9f, 0.1f, 0), T(2, 0, 1, 0) };
        var match = FaceMatcher.Identify(Vec(0.95f, 0.05f, 0), templates);
        Assert.Equal(1, match!.UserId);
        Assert.True(match.Score > 0.99);
    }

    [Fact]
    public void Identify_rejects_strangers()
    {
        var templates = new[] { T(1, 1, 0, 0), T(2, 0, 1, 0) };
        Assert.Null(FaceMatcher.Identify(Vec(0, 0, 1), templates));
    }

    [Fact]
    public void Identify_rejects_ambiguous_matches()
    {
        // Equally close to two users: refusing is safer than guessing.
        var templates = new[] { T(1, 1, 0, 0), T(2, 0, 1, 0) };
        Assert.Null(FaceMatcher.Identify(Vec(1, 1, 0), templates));
    }

    [Fact]
    public void Login_needs_consecutive_agreeing_frames()
    {
        var tracker = new FaceLoginTracker(3);
        var alice = new FaceMatch(1, 0.8);
        var bob = new FaceMatch(2, 0.8);

        Assert.Null(tracker.Observe(alice));
        Assert.Null(tracker.Observe(alice));
        Assert.Null(tracker.Observe(bob));   // streak broken
        Assert.Null(tracker.Observe(bob));
        Assert.Null(tracker.Observe(null));  // face lost
        Assert.Null(tracker.Observe(alice));
        Assert.Null(tracker.Observe(alice));
        Assert.Equal(1, tracker.Observe(alice));
    }

    [Fact]
    public void Embeddings_round_trip_through_bytes()
    {
        var v = new[] { 0.5f, -1.25f, float.Epsilon, 3.0e7f };
        Assert.Equal(v, FaceTemplateRepository.FromBytes(FaceTemplateRepository.ToBytes(v)));
    }
}

public class FaceServiceTests
{
    private static float[] Noisy(float[] baseVec, int seed)
    {
        var rng = new Random(seed);
        return baseVec.Select(x => x + (float)((rng.NextDouble() - 0.5) * 0.1)).ToArray();
    }

    private static float[] RandomFace(int seed)
    {
        var rng = new Random(seed);
        return Enumerable.Range(0, 128).Select(_ => (float)((rng.NextDouble() * 2) - 1)).ToArray();
    }

    [Fact]
    public void Enroll_stores_templates_and_identifies_the_user()
    {
        using var h = new TestHost().WithAdmin();
        var face = RandomFace(1);
        h.SignIn(h.Admin);
        Assert.False(h.App.Faces.IsEnrolled());

        var r = h.App.Faces.Enroll(Enumerable.Range(0, FaceService.EnrollmentSamples).Select(i => Noisy(face, i)).ToList());
        Assert.True(r.Ok, r.Error);
        Assert.True(h.App.Faces.IsEnrolled());

        h.App.Auth.SignOut();
        var match = FaceMatcher.Identify(FaceMatcher.Normalize(Noisy(face, 99)), h.App.Faces.AllTemplates());
        Assert.Equal(h.Admin.Id, match!.UserId);
        Assert.Null(FaceMatcher.Identify(FaceMatcher.Normalize(RandomFace(2)), h.App.Faces.AllTemplates()));
    }

    [Fact]
    public void Enroll_rejects_too_few_or_mismatched_captures()
    {
        using var h = new TestHost().WithAdmin();
        h.SignIn(h.Admin);
        Assert.False(h.App.Faces.Enroll([RandomFace(1), RandomFace(1)]).Ok);
        Assert.False(h.App.Faces.Enroll([RandomFace(1), RandomFace(1), RandomFace(2)]).Ok);
        Assert.False(h.App.Faces.AnyEnrolled());
    }

    [Fact]
    public void Re_enrolling_replaces_and_removing_deletes()
    {
        using var h = new TestHost().WithAdmin();
        h.SignIn(h.Admin);
        var face = RandomFace(5);
        var samples = Enumerable.Range(0, 5).Select(i => Noisy(face, i)).ToList();
        h.App.Faces.Enroll(samples);
        h.App.Faces.Enroll(samples);
        Assert.Equal(5, h.App.Faces.AllTemplates().Count);

        h.App.Faces.Remove();
        Assert.False(h.App.Faces.IsEnrolled());
    }
}

public class FaceAlignmentTests
{
    [Fact]
    public void Reference_points_map_onto_themselves()
    {
        var m = FaceAlignment.SimilarityTransform(FaceAlignment.SFaceReference, FaceAlignment.SFaceReference);
        Assert.Equal(1, m[0, 0], 6);
        Assert.Equal(0, m[1, 0], 6);
        Assert.Equal(0, m[0, 2], 4);
        Assert.Equal(0, m[1, 2], 4);
    }

    [Fact]
    public void Recovers_a_known_rotation_scale_and_shift()
    {
        // Build a face that is the reference rotated 30°, scaled ×3 and moved to (200, 150).
        var angle = 30 * Math.PI / 180;
        var (cos, sin) = (Math.Cos(angle) * 3, Math.Sin(angle) * 3);
        var src = FaceAlignment.SFaceReference
            .Select(p => ((float)((cos * p.X) - (sin * p.Y) + 200), (float)((sin * p.X) + (cos * p.Y) + 150)))
            .ToArray();

        var m = FaceAlignment.SimilarityTransform(src, FaceAlignment.SFaceReference);
        for (var i = 0; i < src.Length; i++)
        {
            var (x, y) = FaceAlignment.Apply(m, src[i].Item1, src[i].Item2);
            Assert.Equal(FaceAlignment.SFaceReference[i].X, x, 3);
            Assert.Equal(FaceAlignment.SFaceReference[i].Y, y, 3);
        }
    }

    [Fact]
    public void Degenerate_points_are_rejected()
    {
        var same = Enumerable.Repeat((10f, 10f), 5).ToArray();
        Assert.Throws<ArgumentException>(() => FaceAlignment.SimilarityTransform(same, FaceAlignment.SFaceReference));
    }
}
