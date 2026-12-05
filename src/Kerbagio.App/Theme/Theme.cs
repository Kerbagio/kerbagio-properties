using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace Kerbagio.App.Theme;

public enum ThemeMode
{
    System,
    Light,
    Dark,
}

/// <summary>Design tokens. Navy and gold come from the original 2025 skyline artwork.</summary>
public sealed record Palette(
    bool IsDark,
    Color Background,
    Color Surface,
    Color SurfaceAlt,
    Color Border,
    Color Text,
    Color TextMuted,
    Color Primary,
    Color PrimaryHover,
    Color PrimaryPressed,
    Color OnPrimary,
    Color Accent,
    Color AccentSoft,
    Color Focus,
    Color Success,
    Color SuccessSoft,
    Color Warning,
    Color WarningSoft,
    Color Danger,
    Color DangerSoft,
    Color InfoSoft,
    Color Hover,
    Color Sidebar,
    Color SidebarText,
    Color SidebarActive,
    Color SidebarAccent,
    Color Chart1,
    Color Chart2);

public static class Tokens
{
    public static readonly Palette Light = new(
        IsDark: false,
        Background: Hex("#F5F7FB"),
        Surface: Hex("#FFFFFF"),
        SurfaceAlt: Hex("#EEF1F8"),
        Border: Hex("#D9DEE8"),
        Text: Hex("#0F172A"),
        TextMuted: Hex("#4B5565"),
        Primary: Hex("#1E3A8A"),
        PrimaryHover: Hex("#1A3278"),
        PrimaryPressed: Hex("#142863"),
        OnPrimary: Hex("#FFFFFF"),
        Accent: Hex("#A16207"),
        AccentSoft: Hex("#FDF3D7"),
        Focus: Hex("#CA8A04"),
        Success: Hex("#15803D"),
        SuccessSoft: Hex("#DCFCE7"),
        Warning: Hex("#B45309"),
        WarningSoft: Hex("#FEF3C7"),
        Danger: Hex("#B91C1C"),
        DangerSoft: Hex("#FEE2E2"),
        InfoSoft: Hex("#E0E7FF"),
        Hover: Hex("#E8ECF5"),
        Sidebar: Hex("#0B1B3F"),
        SidebarText: Hex("#C9D3E6"),
        SidebarActive: Hex("#172C5E"),
        SidebarAccent: Hex("#E0B341"),
        Chart1: Hex("#3B5BDB"),
        Chart2: Hex("#A16207"));

    public static readonly Palette Dark = new(
        IsDark: true,
        Background: Hex("#0B1220"),
        Surface: Hex("#111A2E"),
        SurfaceAlt: Hex("#18233C"),
        Border: Hex("#27344F"),
        Text: Hex("#E6EAF2"),
        TextMuted: Hex("#9DA8BD"),
        Primary: Hex("#7B97F5"),
        PrimaryHover: Hex("#93AAF7"),
        PrimaryPressed: Hex("#6582EA"),
        OnPrimary: Hex("#0B1220"),
        Accent: Hex("#E0B341"),
        AccentSoft: Hex("#3A2F12"),
        Focus: Hex("#E0B341"),
        Success: Hex("#4ADE80"),
        SuccessSoft: Hex("#12321F"),
        Warning: Hex("#FBBF24"),
        WarningSoft: Hex("#3A2A0B"),
        Danger: Hex("#F87171"),
        DangerSoft: Hex("#3B1518"),
        InfoSoft: Hex("#1C2A52"),
        Hover: Hex("#1D2944"),
        Sidebar: Hex("#08101F"),
        SidebarText: Hex("#B8C3D9"),
        SidebarActive: Hex("#15213D"),
        SidebarAccent: Hex("#E0B341"),
        Chart1: Hex("#6E8EF5"),
        Chart2: Hex("#C08A1E"));

    public static Color Hex(string hex) =>
        Color.FromArgb(int.Parse(hex.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture) | unchecked((int)0xFF000000));
}

public static class AppTheme
{
    public static Palette Current { get; private set; } = Tokens.Light;
    public static ThemeMode Mode { get; private set; } = ThemeMode.System;

    public static void Use(ThemeMode mode)
    {
        Mode = mode;
        Current = mode switch
        {
            ThemeMode.Dark => Tokens.Dark,
            ThemeMode.Light => Tokens.Light,
            _ => SystemPrefersDark() ? Tokens.Dark : Tokens.Light,
        };
    }

    public static bool SystemPrefersDark()
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
        return key?.GetValue("AppsUseLightTheme") is int v && v == 0;
    }

    /// <summary>Dark or light window title bar to match the theme (Windows 10 20H1+).</summary>
    public static void ApplyTitleBar(Form form)
    {
        ArgumentNullException.ThrowIfNull(form);
        var dark = Current.IsDark ? 1 : 0;
        _ = NativeMethods.DwmSetWindowAttribute(form.Handle, 20, ref dark, sizeof(int));

        // Windows 11: paint the caption in the app's own colors so a system accent color
        // (e.g. orange title bars) doesn't clash with the navy theme. Ignored on Windows 10.
        var caption = ColorTranslator.ToWin32(Current.Background);
        var text = ColorTranslator.ToWin32(Current.Text);
        _ = NativeMethods.DwmSetWindowAttribute(form.Handle, 35, ref caption, sizeof(int));
        _ = NativeMethods.DwmSetWindowAttribute(form.Handle, 36, ref text, sizeof(int));
    }

    public static GraphicsPath RoundRect(RectangleF r, float radius)
    {
        var path = new GraphicsPath();
        var d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        if (d <= 0.5f)
        {
            path.AddRectangle(r);
            return path;
        }

        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void HighQuality(Graphics g)
    {
        ArgumentNullException.ThrowIfNull(g);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
    }

    /// <summary>Blend two colors; amount 0 = a, 1 = b.</summary>
    public static Color Mix(Color a, Color b, double amount) => Color.FromArgb(
        (int)Math.Round(a.R + ((b.R - a.R) * amount)),
        (int)Math.Round(a.G + ((b.G - a.G) * amount)),
        (int)Math.Round(a.B + ((b.B - a.B) * amount)));

    /// <summary>Colors built-in controls (text boxes, lists, grids) that don't paint themselves.</summary>
    public static void StyleGrid(DataGridView grid)
    {
        ArgumentNullException.ThrowIfNull(grid);
        var p = Current;
        grid.BackgroundColor = p.Surface;
        grid.GridColor = p.Border;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.EnableHeadersVisualStyles = false;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 40;
        grid.RowTemplate.Height = 40;
        grid.ColumnHeadersDefaultCellStyle.BackColor = p.SurfaceAlt;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = p.TextMuted;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = p.SurfaceAlt;
        grid.ColumnHeadersDefaultCellStyle.Font = Fonts.CaptionStrong;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        grid.DefaultCellStyle.BackColor = p.Surface;
        grid.DefaultCellStyle.ForeColor = p.Text;
        grid.DefaultCellStyle.SelectionBackColor = p.InfoSoft;
        grid.DefaultCellStyle.SelectionForeColor = p.Text;
        grid.DefaultCellStyle.Font = Fonts.Body;
        grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        grid.AlternatingRowsDefaultCellStyle.BackColor = p.Surface;
    }

    public static void StyleInput(Control c)
    {
        ArgumentNullException.ThrowIfNull(c);
        c.BackColor = Current.Surface;
        c.ForeColor = Current.Text;
        c.Font = Fonts.Body;
    }

    private static class NativeMethods
    {
        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
    }
}

public static class Fonts
{
    private const string Ui = "Segoe UI";
    private const string UiSemibold = "Segoe UI Semibold";

    private static readonly PrivateFontCollection Private = new();
    private static readonly FontFamily? Cinzel = LoadCinzel();

    public static readonly Font Caption = new(Ui, 9f);
    public static readonly Font CaptionStrong = new(UiSemibold, 9f);
    public static readonly Font Body = new(Ui, 10f);
    public static readonly Font BodyStrong = new(UiSemibold, 10f);
    public static readonly Font Subtitle = new(UiSemibold, 12f);
    public static readonly Font Title = new(UiSemibold, 17f);
    public static readonly Font Display = new(UiSemibold, 24f);
    public static readonly Font Price = new(UiSemibold, 14f);

    public static readonly string IconFamily = FontInstalled("Segoe Fluent Icons") ? "Segoe Fluent Icons" : "Segoe MDL2 Assets";

    public static Font Icon(float size) => new(IconFamily, size);

    public static Font Brand(float size) =>
        Cinzel is not null ? new Font(Cinzel, size, FontStyle.Regular) : new Font("Georgia", size, FontStyle.Regular);

    private static bool FontInstalled(string name)
    {
        using var probe = new Font(name, 10f);
        return string.Equals(probe.Name, name, StringComparison.OrdinalIgnoreCase);
    }

    private static FontFamily? LoadCinzel()
    {
        using var stream = typeof(Fonts).Assembly.GetManifestResourceStream("Kerbagio.Cinzel.ttf");
        if (stream is null)
        {
            return null;
        }

        var bytes = new byte[stream.Length];
        stream.ReadExactly(bytes);
        var mem = Marshal.AllocCoTaskMem(bytes.Length); // must outlive the collection: never freed
        Marshal.Copy(bytes, 0, mem, bytes.Length);
        Private.AddMemoryFont(mem, bytes.Length);
        return Private.Families.Length > 0 ? Private.Families[0] : null;
    }
}

/// <summary>Segoe Fluent Icons code points (same in Segoe MDL2 Assets on Windows 10).</summary>
public static class Glyphs
{
    public const string Dashboard = "";
    public const string Home = "";
    public const string Search = "";
    public const string Heart = "";
    public const string HeartFill = "";
    public const string Compare = "";
    public const string Listings = "";
    public const string Mail = "";
    public const string Calculator = "";
    public const string Approvals = "";
    public const string People = "";
    public const string Report = "";
    public const string Settings = "";
    public const string SignOut = "";
    public const string Add = "";
    public const string Edit = "";
    public const string Delete = "";
    public const string Check = "";
    public const string Close = "";
    public const string ChevronLeft = "";
    public const string ChevronRight = "";
    public const string Pin = "";
    public const string Photo = "";
    public const string Document = "";
    public const string Open = "";
    public const string Folder = "";
    public const string Download = "";
    public const string Camera = "";
    public const string Lock = "";
    public const string Person = "";
    public const string Info = "";
    public const string Warning = "";
    public const string Error = "";
    public const string Success = "";
    public const string Tag = "";
    public const string Sold = "";
    public const string Clear = "";
}
