namespace Kerbagio.Core.Services;

/// <summary>
/// Where the app keeps its data. v1 wrote CSV files next to the .exe (bin\Debug),
/// so a clean build or running from another folder lost everything.
/// </summary>
public sealed class AppPaths
{
    public AppPaths(string dataRoot, string reportsFolder)
    {
        DataRoot = dataRoot;
        ReportsFolder = reportsFolder;
    }

    public string DataRoot { get; }
    public string DatabaseFile => Path.Combine(DataRoot, "kerbagio.db");
    public string MediaRoot => Path.Combine(DataRoot, "media");
    public string ReportsFolder { get; }

    /// <summary>
    /// %LOCALAPPDATA%\KerbagioProperties, or the folder in the KERBAGIO_DATA
    /// environment variable (handy for a portable copy or a clean demo).
    /// </summary>
    public static AppPaths Default()
    {
        var overrideRoot = Environment.GetEnvironmentVariable("KERBAGIO_DATA");
        var root = !string.IsNullOrWhiteSpace(overrideRoot)
            ? overrideRoot
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KerbagioProperties");
        var reports = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Kerbagio Properties", "Reports");
        return new AppPaths(root, reports);
    }
}

/// <summary>
/// Copies listing photos and documents into the app's own media folder.
/// v1 stored absolute paths to the user's files (C:\Users\...\Camera Roll\...),
/// so moving a photo silently removed it from the listing.
/// </summary>
public sealed class MediaStore(AppPaths paths)
{
    public const long MaxImageBytes = 15 * 1024 * 1024;
    public const long MaxDocumentBytes = 25 * 1024 * 1024;

    public static readonly IReadOnlySet<string> ImageExtensions =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".bmp", ".webp" };

    public static readonly IReadOnlySet<string> DocumentExtensions =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".pdf", ".docx", ".doc", ".jpg", ".jpeg", ".png" };

    public Result<string> ImportImage(long propertyId, string sourcePath) =>
        Import(propertyId, sourcePath, ImageExtensions, MaxImageBytes, "photo");

    public Result<string> ImportDocument(long propertyId, string sourcePath) =>
        Import(propertyId, sourcePath, DocumentExtensions, MaxDocumentBytes, "document");

    /// <summary>Absolute path of a stored file. Rejects names that try to leave the media folder.</summary>
    public string Resolve(string storedName)
    {
        ArgumentException.ThrowIfNullOrEmpty(storedName);
        var root = Path.GetFullPath(paths.MediaRoot) + Path.DirectorySeparatorChar;
        var full = Path.GetFullPath(Path.Combine(paths.MediaRoot, storedName));
        if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Invalid media path.");
        }

        return full;
    }

    public void Delete(string storedName)
    {
        var path = Resolve(storedName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    public void DeleteProperty(long propertyId)
    {
        var dir = Path.Combine(paths.MediaRoot, "properties", propertyId.ToString(System.Globalization.CultureInfo.InvariantCulture));
        if (Directory.Exists(dir))
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    private Result<string> Import(long propertyId, string sourcePath, IReadOnlySet<string> allowed, long maxBytes, string kind)
    {
        if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
        {
            return Result<string>.Fail($"The {kind} file could not be found.");
        }

        var ext = Path.GetExtension(sourcePath);
        if (!allowed.Contains(ext))
        {
            return Result<string>.Fail($"\"{Path.GetFileName(sourcePath)}\" is not a supported {kind} type ({string.Join(", ", allowed)}).");
        }

        var info = new FileInfo(sourcePath);
        if (info.Length > maxBytes)
        {
            return Result<string>.Fail($"\"{info.Name}\" is larger than {maxBytes / (1024 * 1024)} MB.");
        }

        var relative = Path.Combine("properties",
            propertyId.ToString(System.Globalization.CultureInfo.InvariantCulture),
            Guid.NewGuid().ToString("N") + ext.ToLowerInvariant());
        var target = Resolve(relative);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(sourcePath, target);
        return Result<string>.Success(relative);
    }
}
