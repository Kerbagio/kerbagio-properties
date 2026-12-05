using Kerbagio.App.Controls;
using Kerbagio.App.Pages;
using Kerbagio.App.Theme;
using Kerbagio.Core.Models;
using Kerbagio.Core.Services;

namespace Kerbagio.App.Forms;

public enum PageKey
{
    Dashboard,
    Browse,
    Compare,
    MyListings,
    Inbox,
    Mortgage,
    Approvals,
    Users,
    Reports,
    Settings,
}

/// <summary>
/// Main window: sidebar navigation and one page at a time. v1 opened a new window for
/// every screen and hid the previous one, so closing the wrong window left the app running.
/// </summary>
public partial class ShellForm : Form
{
    private readonly Dictionary<PageKey, PageBase> _pages = [];
    private readonly Dictionary<PageKey, KNavButton> _navButtons;
    private PageKey? _current;

    public ShellForm()
    {
        InitializeComponent();
        Icon = Images.AppIcon;
        _navButtons = new()
        {
            [PageKey.Dashboard] = navDashboard,
            [PageKey.Browse] = navBrowse,
            [PageKey.Compare] = navCompare,
            [PageKey.MyListings] = navListings,
            [PageKey.Inbox] = navInbox,
            [PageKey.Mortgage] = navMortgage,
            [PageKey.Approvals] = navApprovals,
            [PageKey.Users] = navUsers,
            [PageKey.Reports] = navReports,
            [PageKey.Settings] = navSettings,
        };

        foreach (var (key, button) in _navButtons)
        {
            button.Click += (_, _) => Navigate(key);
        }

        navSignOut.Click += (_, _) => SignOut();
        Compare.Changed += (_, _) => RefreshBadges();
        ApplyTheme();
    }

    /// <summary>Raised when the user signs out: the app goes back to the start screen.</summary>
    public event EventHandler? SignedOut;

    /// <summary>Raised when the theme changes: the app reopens this window with the new colors.</summary>
    public event EventHandler? ThemeChanged;

    public CompareList Compare { get; } = new();

    public PageKey? CurrentPage => _current;

    private void ApplyTheme()
    {
        var p = AppTheme.Current;
        BackColor = p.Background;
        sidebar.BackColor = p.Sidebar;
        nav.BackColor = p.Sidebar;
        footer.BackColor = p.Sidebar;
        brandPanel.BackColor = p.Sidebar;
        adminHeader.BackColor = p.Sidebar;
        adminHeader.ForeColor = AppTheme.Mix(p.SidebarText, p.Sidebar, 0.35);
        content.BackColor = p.Background;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        AppTheme.ApplyTitleBar(this);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!AppHost.IsRunning)
        {
            return;
        }

        var user = AppHost.Services.Session.RequireUser();
        userChip.SetUser(user.DisplayName, user.IsAdmin ? "Administrator" : "Member");
        var admin = user.IsAdmin;
        adminHeader.Visible = admin;
        navApprovals.Visible = admin;
        navUsers.Visible = admin;
        navReports.Visible = admin;
        Navigate(PageKey.Dashboard);
    }

    public void Navigate(PageKey key)
    {
        if (!_pages.TryGetValue(key, out var page))
        {
            page = CreatePage(key);
            page.Shell = this;
            page.Dock = DockStyle.Fill;
            page.Visible = false;
            content.Controls.Add(page);
            _pages[key] = page;
        }

        content.SuspendLayout();
        foreach (var other in _pages.Values)
        {
            if (other != page)
            {
                other.Visible = false;
            }
        }

        page.Visible = true;
        toast.BringToFront();
        content.ResumeLayout();
        _current = key;
        foreach (var (k, b) in _navButtons)
        {
            b.Selected = k == key;
        }

        page.RefreshData();
        RefreshBadges();
        page.Focus();
    }

    public T GetPage<T>(PageKey key)
        where T : PageBase
    {
        if (!_pages.ContainsKey(key))
        {
            Navigate(key);
        }

        return (T)_pages[key];
    }

    private static PageBase CreatePage(PageKey key) => key switch
    {
        PageKey.Dashboard => new DashboardPage(),
        PageKey.Browse => new BrowsePage(),
        PageKey.Compare => new ComparePage(),
        PageKey.MyListings => new MyListingsPage(),
        PageKey.Inbox => new InboxPage(),
        PageKey.Mortgage => new MortgagePage(),
        PageKey.Approvals => new ApprovalsPage(),
        PageKey.Users => new UsersPage(),
        PageKey.Reports => new ReportsPage(),
        PageKey.Settings => new SettingsPage(),
        _ => throw new ArgumentOutOfRangeException(nameof(key)),
    };

    public void RefreshBadges()
    {
        if (!AppHost.IsRunning || !AppHost.Services.Session.IsSignedIn)
        {
            return;
        }

        var s = AppHost.Services;
        navInbox.Count = s.Inquiries.UnreadCount();
        navCompare.Count = Compare.Count;
        if (s.Session.IsAdmin)
        {
            navApprovals.Count = s.Listings.AllListings(new PropertyQuery { Approval = ApprovalState.Pending }).Count;
        }
    }

    /// <summary>Opens a listing. Returns after the dialog closes and refreshes the current page.</summary>
    public void OpenProperty(long id)
    {
        using (var detail = new PropertyDetailForm(id, this))
        {
            if (!detail.Loaded)
            {
                ShowToast("This listing is no longer available.", ToastKind.Error);
            }
            else
            {
                detail.ShowDialog(this);
            }
        }

        if (_current is { } key && _pages.TryGetValue(key, out var page))
        {
            page.RefreshData();
        }

        RefreshBadges();
    }

    /// <summary>Opens the listing editor (new when id is null). Returns true when something was saved.</summary>
    public bool EditProperty(long? id)
    {
        using var editor = new PropertyEditorForm(id);
        if (editor.ShowDialog(this) != DialogResult.OK)
        {
            return false;
        }

        ShowToast(id is null
            ? AppHost.Services.Session.IsAdmin ? "Listing published." : "Listing submitted. An administrator will review it soon."
            : "Changes saved.");
        if (_current is { } key && _pages.TryGetValue(key, out var page))
        {
            page.RefreshData();
        }

        RefreshBadges();
        return true;
    }

    public void OpenMortgage(decimal price)
    {
        Navigate(PageKey.Mortgage);
        GetPage<MortgagePage>(PageKey.Mortgage).Prefill(price);
    }

    public void ShowToast(string message, ToastKind kind = ToastKind.Success, string? actionText = null, Action? action = null)
    {
        toast.Show(message, kind, actionText, action);
        if (action is not null)
        {
            void Handler(object? s, EventArgs e)
            {
                toast.Action.Click -= Handler;
                action();
            }

            toast.Action.Click += Handler;
        }
    }

    public void RequestThemeChange() => ThemeChanged?.Invoke(this, EventArgs.Empty);

    private void SignOut()
    {
        AppHost.Services.Auth.SignOut();
        SignedOut?.Invoke(this, EventArgs.Empty);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        // Ctrl+1..6 jump between the main pages; Ctrl+F goes to search.
        var key = keyData switch
        {
            Keys.Control | Keys.D1 => PageKey.Dashboard,
            Keys.Control | Keys.D2 => PageKey.Browse,
            Keys.Control | Keys.D3 => PageKey.Compare,
            Keys.Control | Keys.D4 => PageKey.MyListings,
            Keys.Control | Keys.D5 => PageKey.Inbox,
            Keys.Control | Keys.D6 => PageKey.Mortgage,
            Keys.Control | Keys.F => PageKey.Browse,
            _ => (PageKey?)null,
        };
        if (key is { } k)
        {
            Navigate(k);
            if (keyData == (Keys.Control | Keys.F))
            {
                GetPage<BrowsePage>(PageKey.Browse).FocusSearch();
            }

            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }
}

/// <summary>Up to three listings picked for side-by-side comparison.</summary>
public sealed class CompareList
{
    private readonly List<long> _ids = [];

    public event EventHandler? Changed;

    public IReadOnlyList<long> Ids => _ids;
    public int Count => _ids.Count;
    public bool Contains(long id) => _ids.Contains(id);

    /// <summary>Adds or removes a listing. Returns false when the list is already full.</summary>
    public bool Toggle(long id)
    {
        if (_ids.Remove(id))
        {
            Changed?.Invoke(this, EventArgs.Empty);
            return true;
        }

        if (_ids.Count >= ListingService.MaxCompare)
        {
            return false;
        }

        _ids.Add(id);
        Changed?.Invoke(this, EventArgs.Empty);
        return true;
    }

    public void Remove(long id)
    {
        if (_ids.Remove(id))
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Clear()
    {
        _ids.Clear();
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
