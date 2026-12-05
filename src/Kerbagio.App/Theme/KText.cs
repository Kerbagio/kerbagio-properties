namespace Kerbagio.App.Theme;

/// <summary>
/// TextRenderer wrappers that never treat '&amp;' as a keyboard mnemonic, so
/// "Reports &amp; sales" or a listing called "Bed &amp; Breakfast" draws as written.
/// </summary>
public static class KText
{
    public static void Draw(IDeviceContext dc, string? text, Font font, Rectangle bounds, Color color, TextFormatFlags flags) =>
        TextRenderer.DrawText(dc, text, font, bounds, color, flags | TextFormatFlags.NoPrefix);

    public static void Draw(IDeviceContext dc, string? text, Font font, Point at, Color color,
        TextFormatFlags flags = TextFormatFlags.Default) =>
        TextRenderer.DrawText(dc, text, font, at, color, flags | TextFormatFlags.NoPrefix);

    public static Size Measure(string? text, Font font) =>
        TextRenderer.MeasureText(text, font, Size.Empty, TextFormatFlags.NoPrefix);

    public static Size Measure(string? text, Font font, Size proposed, TextFormatFlags flags) =>
        TextRenderer.MeasureText(text, font, proposed, flags | TextFormatFlags.NoPrefix);

    public static Size Measure(IDeviceContext dc, string? text, Font font, Size proposed, TextFormatFlags flags) =>
        TextRenderer.MeasureText(dc, text, font, proposed, flags | TextFormatFlags.NoPrefix);
}

/// <summary>Logical (96 DPI) pixels to device pixels for the control's monitor.</summary>
public static class Dpi
{
    public static int S(this Control control, int logical)
    {
        ArgumentNullException.ThrowIfNull(control);
        return control.LogicalToDeviceUnits(logical);
    }

    public static float Sf(this Control control, float logical)
    {
        ArgumentNullException.ThrowIfNull(control);
        return logical * control.DeviceDpi / 96f;
    }

    public static Padding S(this Control control, Padding logical)
    {
        ArgumentNullException.ThrowIfNull(control);
        return new Padding(
            control.LogicalToDeviceUnits(logical.Left),
            control.LogicalToDeviceUnits(logical.Top),
            control.LogicalToDeviceUnits(logical.Right),
            control.LogicalToDeviceUnits(logical.Bottom));
    }

    public static Size S(this Control control, Size logical)
    {
        ArgumentNullException.ThrowIfNull(control);
        return control.LogicalToDeviceUnits(logical);
    }
}
