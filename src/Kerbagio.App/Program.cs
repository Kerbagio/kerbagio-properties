using Kerbagio.App.Forms;
using Kerbagio.App.Theme;
using Kerbagio.Core;

namespace Kerbagio.App;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        KerbagioServices services;
        try
        {
            services = KerbagioServices.OpenDefault();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Microsoft.Data.Sqlite.SqliteException)
        {
            Dialogs.Error(null, "Kerbagio Properties can't start",
                "The database could not be opened: " + ex.Message);
            return;
        }

        using (services)
        {
            AppHost.Start(services);
            CrashLog.Install(services.Paths.DataRoot);
            Application.SetColorMode(AppTheme.Current.IsDark ? SystemColorMode.Dark : SystemColorMode.Classic);
            Application.Run(new KerbagioContext());
        }
    }
}

/// <summary>Switches between the start screen and the main window for the life of the app.</summary>
internal sealed class KerbagioContext : ApplicationContext
{
    public KerbagioContext() => ShowStart();

    private void ShowStart()
    {
        var start = new StartForm();
        start.SignedIn += (_, _) => Switch(CreateShell(PageKey.Dashboard));
        Switch(start);
    }

    private ShellForm CreateShell(PageKey page)
    {
        var shell = new ShellForm();
        shell.SignedOut += (_, _) => ShowStart();
        shell.ThemeChanged += (_, _) =>
        {
            AppTheme.Use(AppHost.Settings.Theme);
            Application.SetColorMode(AppTheme.Current.IsDark ? SystemColorMode.Dark : SystemColorMode.Classic);
            var next = CreateShell(PageKey.Settings);
            foreach (var id in shell.Compare.Ids)
            {
                next.Compare.Toggle(id); // keep the properties picked for comparison
            }

            next.StartPosition = FormStartPosition.Manual;
            next.Bounds = shell.Bounds;
            next.WindowState = shell.WindowState;
            Switch(next);
        };
        if (page != PageKey.Dashboard)
        {
            shell.Shown += (_, _) => shell.Navigate(page);
        }

        return shell;
    }

    private void Switch(Form next)
    {
        var old = MainForm;
        MainForm = next;
        next.Show();
        old?.Close();
        old?.Dispose();
    }

    protected override void OnMainFormClosed(object? sender, EventArgs e)
    {
        // Only quit when the window the user closed is the current one (not one we replaced).
        if (sender == MainForm || MainForm is null || MainForm.IsDisposed)
        {
            ExitThread();
        }
    }
}

/// <summary>
/// Last-resort error handling: the error is written to logs\errors.log in the data folder and the
/// user sees a plain message instead of the .NET crash dialog. (v1 simply closed.)
/// </summary>
internal static class CrashLog
{
    private static string _file = "";

    public static void Install(string dataRoot)
    {
        _file = Path.Combine(dataRoot, "logs", "errors.log");
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Report(e.Exception, canContinue: true);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Report(e.ExceptionObject as Exception, canContinue: false);
    }

    private static void Report(Exception? ex, bool canContinue)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
            File.AppendAllText(_file, $"[{DateTimeOffset.Now:O}] {ex}{Environment.NewLine}{Environment.NewLine}");
        }
        catch (IOException)
        {
            // Logging must never cause a second failure.
        }
        catch (UnauthorizedAccessException)
        {
        }

        if (canContinue)
        {
            Dialogs.Error(Form.ActiveForm, "Something went wrong",
                "That action didn't complete. Your data is safe. The details were saved to logs\\errors.log in the app's data folder.");
        }
    }
}
