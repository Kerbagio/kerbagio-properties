namespace Kerbagio.FaceId;

/// <summary>
/// Computes the rotation + uniform scale + translation that best maps the 5 detected
/// landmarks onto SFace's reference positions (least squares, Umeyama 1991).
/// Aligning the face this way is what makes the embedding stable when the head tilts.
/// </summary>
public static class FaceAlignment
{
    /// <summary>Where SFace expects the eyes, nose tip and mouth corners in its 112×112 input.</summary>
    public static readonly (float X, float Y)[] SFaceReference =
    [
        (38.2946f, 51.6963f), // right eye (left side of the image)
        (73.5318f, 51.5014f), // left eye
        (56.0252f, 71.7366f), // nose tip
        (41.5493f, 92.3655f), // right mouth corner
        (70.7299f, 92.2041f), // left mouth corner
    ];

    public const int SFaceSize = 112;

    /// <summary>
    /// Returns the 2×3 matrix [a, -b, tx; b, a, ty] mapping <paramref name="src"/> onto <paramref name="dst"/>.
    /// </summary>
    public static double[,] SimilarityTransform(IReadOnlyList<(float X, float Y)> src, IReadOnlyList<(float X, float Y)> dst)
    {
        ArgumentNullException.ThrowIfNull(src);
        ArgumentNullException.ThrowIfNull(dst);
        if (src.Count != dst.Count || src.Count < 2)
        {
            throw new ArgumentException("Need at least two matching point pairs.");
        }

        double sx = 0, sy = 0, dx = 0, dy = 0;
        var n = src.Count;
        for (var i = 0; i < n; i++)
        {
            sx += src[i].X;
            sy += src[i].Y;
            dx += dst[i].X;
            dy += dst[i].Y;
        }

        sx /= n;
        sy /= n;
        dx /= n;
        dy /= n;

        double num1 = 0, num2 = 0, den = 0;
        for (var i = 0; i < n; i++)
        {
            var x = src[i].X - sx;
            var y = src[i].Y - sy;
            var u = dst[i].X - dx;
            var v = dst[i].Y - dy;
            num1 += (x * u) + (y * v);
            num2 += (x * v) - (y * u);
            den += (x * x) + (y * y);
        }

        if (den == 0)
        {
            throw new ArgumentException("Source points are all identical.");
        }

        var a = num1 / den;
        var b = num2 / den;
        var tx = dx - ((a * sx) - (b * sy));
        var ty = dy - ((b * sx) + (a * sy));
        return new[,] { { a, -b, tx }, { b, a, ty } };
    }

    public static (double X, double Y) Apply(double[,] m, double x, double y)
    {
        ArgumentNullException.ThrowIfNull(m);
        return ((m[0, 0] * x) + (m[0, 1] * y) + m[0, 2], (m[1, 0] * x) + (m[1, 1] * y) + m[1, 2]);
    }
}
