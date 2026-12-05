using Kerbagio.App.Controls;
using Kerbagio.App.Theme;
using Kerbagio.Core.Models;

namespace Kerbagio.App.Forms;

/// <summary>Everything about one listing, with the actions the signed-in user is allowed to take.</summary>
public partial class PropertyDetailForm : Form
{
    private readonly long _id;
    private readonly ShellForm? _shell;
    private Property? _property;

    public PropertyDetailForm()
        : this(0, null)
    {
    }

    public PropertyDetailForm(long id, ShellForm? shell)
    {
        _id = id;
        _shell = shell;
        InitializeComponent();
        Icon = Images.AppIcon;
        var p = AppTheme.Current;
        BackColor = p.Background;
        left.BackColor = p.Background;

        btnContact.Click += (_, _) => Contact();
        btnFavorite.Click += (_, _) => ToggleFavorite();
        btnCompare.Click += (_, _) => ToggleCompare();
        btnMortgage.Click += (_, _) =>
        {
            Close();
            _shell?.OpenMortgage(_property!.Price);
        };
        btnEdit.Click += (_, _) =>
        {
            if (_shell?.EditProperty(_id) == true)
            {
                Reload();
            }
        };
        btnSold.Click += (_, _) => MarkSold();
        btnDelete.Click += (_, _) => Delete();
        btnApprove.Click += (_, _) => SetApproval(ApprovalState.Approved);
        btnReject.Click += (_, _) => SetApproval(ApprovalState.Rejected);
        left.Resize += (_, _) => FitLeft();

        // The administrator's request, shown under the photos to the owner (and to admins).
        left.Controls.Add(_reviewHeader);
        left.Controls.Add(_reviewNote);
        left.Controls.SetChildIndex(_reviewHeader, 1);
        left.Controls.SetChildIndex(_reviewNote, 2);

        if (AppHost.IsRunning)
        {
            Reload();
        }
    }

    private readonly KLabel _reviewHeader = new()
    {
        Text = "Changes requested",
        TextStyle = TextStyle.Subtitle,
        Margin = new Padding(0, 0, 0, 8),
        Visible = false,
    };

    private readonly KLabel _reviewNote = new()
    {
        TextStyle = TextStyle.Body,
        Margin = new Padding(0, 0, 0, 20),
        Visible = false,
        AccessibleName = "What the administrator asked to change",
    };

    /// <summary>False when the listing doesn't exist or this user may not see it.</summary>
    public bool Loaded => _property is not null;

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        AppTheme.ApplyTitleBar(this);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape)
        {
            Close();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void Reload()
    {
        var s = AppHost.Services;
        _property = s.Listings.Get(_id);
        if (_property is not { } prop)
        {
            return;
        }

        Text = prop.Title + " · Kerbagio Properties";
        viewer.Paths = s.Listings.Images(_id).Select(i => s.Listings.MediaPath(i.FileName)).ToList();

        badgeStatus.Text = Fmt.Status(prop.Status);
        badgeStatus.Kind = prop.Status switch
        {
            ListingStatus.Sold => BadgeKind.Danger,
            ListingStatus.PriceReduced => BadgeKind.Warning,
            ListingStatus.New => BadgeKind.Accent,
            ListingStatus.ComingSoon => BadgeKind.Info,
            _ => BadgeKind.Success,
        };
        badgeApproval.Visible = prop.Approval != ApprovalState.Approved;
        badgeApproval.Text = Fmt.Approval(prop.Approval);
        badgeApproval.Kind = prop.Approval == ApprovalState.Rejected ? BadgeKind.Danger : BadgeKind.Warning;

        lblTitle.Text = prop.Title;
        lblLocation.Text = prop.Location;
        lblPrice.Text = Fmt.Money(prop.Price);
        lblPricePerM2.Text = prop.SizeM2 > 0 ? $"{Fmt.Money(prop.PricePerM2)} per m²" : "";
        lblBeds.Text = $"{prop.Bedrooms} bedroom{(prop.Bedrooms == 1 ? "" : "s")}";
        lblBaths.Text = $"{prop.Bathrooms} bathroom{(prop.Bathrooms == 1 ? "" : "s")}";
        lblSize.Text = Fmt.Area(prop.SizeM2);
        lblYear.Text = prop.Status == ListingStatus.ComingSoon && prop.YearBuilt > DateTime.Today.Year
            ? $"Ready {prop.YearBuilt}"
            : $"Built {prop.YearBuilt}";
        lblOwner.Text = $"Listed by {prop.OwnerName}  ·  {Fmt.Date(prop.CreatedAt.ToLocalTime())}";
        lblDescription.Text = string.IsNullOrWhiteSpace(prop.Description) ? "No description yet." : prop.Description;
        var showNote = prop.ReviewNote.Length > 0 && prop.Approval != ApprovalState.Approved &&
                       (prop.OwnerId == s.Session.RequireUser().Id || s.Session.IsAdmin);
        _reviewHeader.Visible = _reviewNote.Visible = showNote;
        _reviewHeader.Text = prop.Approval == ApprovalState.Rejected ? "Changes requested" : "Changes requested earlier";
        _reviewNote.Text = prop.ReviewNote;

        var user = s.Session.RequireUser();
        var mine = prop.OwnerId == user.Id;
        var canEdit = s.Listings.CanEdit(prop);
        btnContact.Visible = !mine && prop.Approval == ApprovalState.Approved && !prop.IsSold;
        btnFavorite.Visible = prop.Approval == ApprovalState.Approved;
        btnCompare.Visible = prop.Approval == ApprovalState.Approved;
        UpdateFavoriteButton();
        UpdateCompareButton();

        lblManage.Visible = manage.Visible = canEdit;
        btnSold.Visible = !prop.IsSold;
        lblModerate.Visible = moderate.Visible = user.IsAdmin && prop.Approval != ApprovalState.Approved;
        btnReject.Visible = prop.Approval != ApprovalState.Rejected;

        if (!mine && prop.Approval == ApprovalState.Rejected && user.IsAdmin)
        {
            lblModerate.Text = "REVIEW  ·  CHANGES REQUESTED";
        }

        LoadDocuments();
        FitLeft();
    }

    private void LoadDocuments()
    {
        var s = AppHost.Services;
        foreach (Control c in docs.Controls)
        {
            c.Dispose();
        }

        docs.Controls.Clear();
        var list = s.Listings.Documents(_id);
        lblDocsHeader.Visible = list.Count > 0;
        foreach (var d in list)
        {
            var b = new KButton
            {
                Text = d.OriginalName,
                Glyph = Glyphs.Document,
                Variant = ButtonVariant.Secondary,
                AutoSize = true,
                Margin = this.S(new Padding(0, 0, 0, 8)),
            };
            var path = s.Listings.MediaPath(d.FileName);
            b.Click += (_, _) => AppHost.OpenExternal(path);
            docs.Controls.Add(b);
        }
    }

    private void FitLeft()
    {
        var w = Math.Max(300, left.ClientSize.Width - 4);
        viewer.Width = w;
        viewer.Height = Math.Clamp((int)(w * 0.7), 300, 560);
        lblDescription.MaximumSize = new Size(w, 0);
        _reviewNote.MaximumSize = new Size(w, 0);
    }

    private void UpdateFavoriteButton()
    {
        var fav = AppHost.Services.Listings.IsFavorite(_id);
        btnFavorite.Text = fav ? "Saved" : "Save";
        btnFavorite.Glyph = fav ? Glyphs.HeartFill : Glyphs.Heart;
    }

    private void UpdateCompareButton()
    {
        var on = _shell?.Compare.Contains(_id) == true;
        btnCompare.Text = on ? "Comparing" : "Compare";
        btnCompare.Glyph = on ? Glyphs.Check : Glyphs.Compare;
    }

    private void ToggleFavorite()
    {
        var fav = !AppHost.Services.Listings.IsFavorite(_id);
        AppHost.Services.Listings.SetFavorite(_id, fav);
        UpdateFavoriteButton();
    }

    private void ToggleCompare()
    {
        if (_shell is null)
        {
            return;
        }

        if (!_shell.Compare.Toggle(_id))
        {
            Dialogs.Info(this, "Compare is full", "You can compare up to 3 properties. Remove one on the Compare page first.");
        }

        UpdateCompareButton();
    }

    private void Contact()
    {
        using var form = new ContactOwnerForm(_property!);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            // The shell's toast is hidden behind this window, so confirm on the button too.
            btnContact.Text = "Message sent";
            btnContact.AccessibleDescription = "Your message was sent. The owner will see it in their inbox.";
            _shell?.ShowToast("Message sent. The owner will see it in their inbox.");
        }
    }

    private void MarkSold()
    {
        using var form = new MarkSoldForm(_property!);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            _shell?.ShowToast("Sale recorded.");
            Reload();
        }
    }

    private void Delete()
    {
        if (!Dialogs.Confirm(this, "Delete this listing?",
                $"\"{_property!.Title}\", its photos and documents will be deleted. This can't be undone.", "Delete listing"))
        {
            return;
        }

        AppHost.Services.Listings.Delete(_id);
        _shell?.Compare.Remove(_id);
        _shell?.ShowToast("Listing deleted.");
        Close();
    }

    private void SetApproval(ApprovalState state)
    {
        if (state == ApprovalState.Rejected)
        {
            using var form = new RequestChangesForm(_property!);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }
        }
        else
        {
            AppHost.Services.Listings.SetApproval(_id, state);
        }

        _shell?.ShowToast(state == ApprovalState.Approved ? "Listing published." : "Changes requested. The owner can edit and resubmit.");
        Reload();
    }
}
