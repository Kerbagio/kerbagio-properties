using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Kerbagio.App.Theme;
using Kerbagio.Core;

namespace Kerbagio.App;

/// <summary>Things the whole UI shares: the services and the user's settings.</summary>
public static class AppHost
{
    private static KerbagioServices? _services;

    /// <summary>False inside the Visual Studio designer, where no database is open.</summary>
    public static bool IsRunning => _services is not null;

    public static KerbagioServices Services => _services ?? throw new InvalidOperationException("The app is not started.");

    public static AppSettings Settings { get; private set; } = new();

    public static void Start(KerbagioServices services)
    {
        _services = services;
        Settings = AppSettings.Load(SettingsFile);
        AppTheme.Use(Settings.Theme);
    }

    public static void SaveSettings() => Settings.Save(SettingsFile);

    private static string SettingsFile => Path.Combine(Services.Paths.DataRoot, "settings.json");

    public static void OpenExternal(string target)
    {
        try
        {
            Process.Start(new ProcessStartInfo(target) { UseShellExecute = true })?.Dispose();
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            Dialogs.Error(null, "Couldn't open it", ex.Message);
        }
    }
}

public sealed class AppSettings
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };

    public ThemeMode Theme { get; set; } = ThemeMode.System;
    public string LastUsername { get; set; } = "";
    public int CameraIndex { get; set; }

    public static AppSettings Load(string file)
    {
        try
        {
            return File.Exists(file) ? JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(file), Json) ?? new() : new();
        }
        catch (JsonException)
        {
            return new();
        }
    }

    public void Save(string file)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, JsonSerializer.Serialize(this, Json));
    }
}

/// <summary>Prices are listed in US dollars, like in v1.</summary>
public static class Fmt
{
    public static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");

    public static string Money(decimal value) => value.ToString("$#,0", Us);
    public static string MoneyCents(decimal value) => value.ToString("$#,0.00", Us);
    public static string Number(double value) => value.ToString("#,0.##", Us);
    public static string Number(decimal value) => value.ToString("#,0.##", Us);
    public static string Area(double m2) => Number(m2) + " m²";
    public static string Date(DateTime d) => d.ToString("MMM d, yyyy", Us);

    public static string Meta(int beds, int baths, double size) =>
        $"{beds} bd  ·  {baths} ba  ·  {Area(size)}";

    public static bool TryMoney(string text, out decimal value) =>
        decimal.TryParse((text ?? "").Replace("$", "", StringComparison.Ordinal).Trim(),
            NumberStyles.Number, Us, out value);

    public static bool TryDouble(string text, out double value) =>
        double.TryParse((text ?? "").Replace("m²", "", StringComparison.Ordinal).Trim(), NumberStyles.Number, Us, out value);

    public static bool TryInt(string text, out int value) =>
        int.TryParse((text ?? "").Trim(), NumberStyles.Integer, Us, out value);

    public static string Status(Core.Models.ListingStatus s) => s switch
    {
        Core.Models.ListingStatus.ComingSoon => "Coming soon",
        Core.Models.ListingStatus.New => "New",
        Core.Models.ListingStatus.PriceReduced => "Price reduced",
        Core.Models.ListingStatus.Available => "Available",
        Core.Models.ListingStatus.Sold => "Sold",
        _ => s.ToString(),
    };

    public static string Approval(Core.Models.ApprovalState a) => a switch
    {
        Core.Models.ApprovalState.Pending => "Pending review",
        Core.Models.ApprovalState.Approved => "Published",
        Core.Models.ApprovalState.Rejected => "Changes requested",
        _ => a.ToString(),
    };

    public static string Ago(DateTime utc)
    {
        var span = DateTime.UtcNow - utc;
        return span.TotalMinutes < 1 ? "just now"
            : span.TotalHours < 1 ? $"{(int)span.TotalMinutes} min ago"
            : span.TotalDays < 1 ? $"{(int)span.TotalHours} h ago"
            : span.TotalDays < 7 ? $"{(int)span.TotalDays} d ago"
            : Date(utc.ToLocalTime());
    }
}
