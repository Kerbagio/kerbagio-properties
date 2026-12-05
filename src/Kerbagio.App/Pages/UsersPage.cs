using Kerbagio.App.Controls;
using Kerbagio.App.Theme;
using Kerbagio.Core.Models;

namespace Kerbagio.App.Pages;

/// <summary>Account administration. v1 had one shared admin password hardcoded in AdminAuth.cs.</summary>
public partial class UsersPage : PageBase
{
    private IReadOnlyList<User> _users = [];

    public UsersPage()
    {
        InitializeComponent();
        header.BackColor = AppTheme.Current.Background;
        AppTheme.StyleGrid(grid);
        grid.Columns.Add("Name", "Name");
        grid.Columns.Add("Username", "Username");
        grid.Columns.Add("Email", "Email");
        grid.Columns.Add("Role", "Role");
        grid.Columns.Add("Joined", "Joined");
        grid.Columns["Email"]!.FillWeight = 150;
        grid.SelectionChanged += (_, _) => UpdateButtons();
        btnRole.Click += (_, _) => ToggleRole();
        btnDelete.Click += (_, _) => DeleteSelected();
    }

    private User? Selected => grid.CurrentRow is { Index: >= 0 } r && r.Index < _users.Count ? _users[r.Index] : null;

    public override void RefreshData()
    {
        var selected = Selected?.Id;
        _users = Services.Auth.ListUsers();
        var admins = _users.Count(u => u.IsAdmin);
        lblSubtitle.Text = $"{_users.Count} account{(_users.Count == 1 ? "" : "s")}  ·  {admins} administrator{(admins == 1 ? "" : "s")}";
        grid.Rows.Clear();
        foreach (var u in _users)
        {
            var me = u.Id == Services.Session.Current?.Id ? "  (you)" : "";
            grid.Rows.Add(u.DisplayName + me, u.Username, u.Email, u.IsAdmin ? "Administrator" : "Member",
                Fmt.Date(u.CreatedAt.ToLocalTime()));
        }

        var index = selected is { } id ? _users.ToList().FindIndex(u => u.Id == id) : -1;
        if (index >= 0)
        {
            grid.CurrentCell = grid.Rows[index].Cells[0];
        }

        UpdateButtons();
    }

    private void UpdateButtons()
    {
        var u = Selected;
        btnRole.Enabled = u is not null;
        btnRole.Text = u?.IsAdmin == true ? "Make member" : "Make administrator";
        btnDelete.Enabled = u is not null && u.Id != Services.Session.Current?.Id;
    }

    private void ToggleRole()
    {
        if (Selected is not { } u)
        {
            return;
        }

        var role = u.IsAdmin ? UserRole.User : UserRole.Admin;
        if (u.Id == Services.Session.Current?.Id && role == UserRole.User &&
            !Dialogs.Confirm(FindForm(), "Remove your own admin rights?",
                "You'll lose access to approvals, users and reports as soon as you confirm.", "Make me a member"))
        {
            return;
        }

        var r = Services.Auth.SetRole(u.Id, role);
        if (!r.Ok)
        {
            Toast(r.Error!, ToastKind.Error);
            return;
        }

        Toast($"{u.DisplayName} is now {(role == UserRole.Admin ? "an administrator" : "a member")}.");
        if (!Services.Session.IsAdmin)
        {
            // Our own rights changed: reopen the window so the admin pages disappear.
            Shell?.RequestThemeChange();
            return;
        }

        RefreshData();
    }

    private void DeleteSelected()
    {
        if (Selected is not { } u)
        {
            return;
        }

        if (!Dialogs.Confirm(FindForm(), $"Delete {u.DisplayName}'s account?",
                "Their listings, photos, saved properties and Face ID will be deleted too. This can't be undone.", "Delete account"))
        {
            return;
        }

        foreach (var p in Services.Listings.AllListings(new PropertyQuery { OwnerId = u.Id }))
        {
            Services.Listings.Delete(p.Id); // removes the photo files as well
        }

        var r = Services.Auth.DeleteUser(u.Id);
        Toast(r.Ok ? "Account deleted." : r.Error!, r.Ok ? ToastKind.Success : ToastKind.Error);
        RefreshData();
    }
}
