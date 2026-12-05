using System.Drawing.Imaging;

namespace Kerbagio.App.Theme;

/// <summary>
/// Loads listing photos without locking the files (v1 used Image.FromFile, which keeps
/// the file open until the image is disposed) and caches scaled-down copies.
/// </summary>
public static class Images
{
    private const int MaxCacheEntries = 120;
    private static readonly Dictionary<string, Image> Cache = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Queue<string> Order = new();

    public static Icon? AppIcon { get; } = LoadIcon();

    /// <summary>A copy of the photo no larger than <paramref name="maxSide"/> pixels, or null if it can't be read.</summary>
    public static Image? Load(string path, int maxSide)
    {
        var key = path + "|" + maxSide;
        if (Cache.TryGetValue(key, out var cached))
        {
            return cached;
        }

        try
        {
            using var stream = new MemoryStream(File.ReadAllBytes(path));
            using var original = Image.FromStream(stream);
            ApplyExifRotation(original);
            var scale = Math.Min(1.0, maxSide / (double)Math.Max(original.Width, original.Height));
            var size = new Size(Math.Max(1, (int)(original.Width * scale)), Math.Max(1, (int)(original.Height * scale)));
            var copy = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(copy))
            {
                AppTheme.HighQuality(g);
                g.DrawImage(original, new Rectangle(Point.Empty, size));
            }

            Remember(key, copy);
            return copy;
        }
        catch (Exception ex) when (ex is IOException or ArgumentException or UnauthorizedAccessException or OutOfMemoryException)
        {
            return null;
        }
    }

    /// <summary>Draws an image scaled to fill the rectangle (cropping the overflow).</summary>
    public static void DrawCover(Graphics g, Image image, RectangleF dest)
    {
        ArgumentNullException.ThrowIfNull(g);
        ArgumentNullException.ThrowIfNull(image);
        var scale = Math.Max(dest.Width / image.Width, dest.Height / image.Height);
        var w = dest.Width / scale;
        var h = dest.Height / scale;
        var src = new RectangleF((image.Width - w) / 2, (image.Height - h) / 2, w, h);
        g.DrawImage(image, dest, src, GraphicsUnit.Pixel);
    }

    /// <summary>Draws an image scaled to fit inside the rectangle, centered.</summary>
    public static RectangleF DrawContain(Graphics g, Image image, RectangleF dest)
    {
        ArgumentNullException.ThrowIfNull(g);
        ArgumentNullException.ThrowIfNull(image);
        var scale = Math.Min(dest.Width / image.Width, dest.Height / image.Height);
        var w = image.Width * scale;
        var h = image.Height * scale;
        var r = new RectangleF(dest.X + ((dest.Width - w) / 2), dest.Y + ((dest.Height - h) / 2), w, h);
        g.DrawImage(image, r);
        return r;
    }

    /// <summary>Placeholder for listings without photos.</summary>
    public static void DrawPlaceholder(Graphics g, RectangleF r, string caption = "No photos yet")
    {
        ArgumentNullException.ThrowIfNull(g);
        var p = AppTheme.Current;
        using var bg = new SolidBrush(p.SurfaceAlt);
        g.FillRectangle(bg, r);
        using var icon = Fonts.Icon(Math.Clamp(r.Height / 5, 14, 40));
        using var muted = new SolidBrush(p.TextMuted);
        var iconSize = g.MeasureString(Glyphs.Home, icon);
        var capSize = g.MeasureString(caption, Fonts.Caption);
        var top = r.Y + ((r.Height - iconSize.Height - capSize.Height) / 2);
        g.DrawString(Glyphs.Home, icon, muted, r.X + ((r.Width - iconSize.Width) / 2), top);
        g.DrawString(caption, Fonts.Caption, muted, r.X + ((r.Width - capSize.Width) / 2), top + iconSize.Height);
    }

    public static void Forget(string path)
    {
        foreach (var key in Cache.Keys.Where(k => k.StartsWith(path + "|", StringComparison.OrdinalIgnoreCase)).ToList())
        {
            Cache.Remove(key, out var img);
            img?.Dispose();
        }
    }

    private static void Remember(string key, Image image)
    {
        Cache[key] = image;
        Order.Enqueue(key);
        while (Order.Count > MaxCacheEntries)
        {
            var old = Order.Dequeue();
            // Don't dispose: a control may still be painting it. The GC will collect it.
            Cache.Remove(old);
        }
    }

    private static void ApplyExifRotation(Image image)
    {
        const int orientationId = 0x0112;
        if (!image.PropertyIdList.Contains(orientationId))
        {
            return;
        }

        var flip = image.GetPropertyItem(orientationId)?.Value?[0] switch
        {
            3 => RotateFlipType.Rotate180FlipNone,
            6 => RotateFlipType.Rotate90FlipNone,
            8 => RotateFlipType.Rotate270FlipNone,
            _ => RotateFlipType.RotateNoneFlipNone,
        };
        image.RotateFlip(flip);
    }

    private static Icon? LoadIcon()
    {
        using var s = typeof(Images).Assembly.GetManifestResourceStream("Kerbagio.icon.ico");
        return s is null ? null : new Icon(s);
    }
}
