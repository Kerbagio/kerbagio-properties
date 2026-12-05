using Kerbagio.App.Controls;
using Kerbagio.App.Theme;
using Kerbagio.Core.Models;
using Kerbagio.Core.Services;

namespace Kerbagio.App.Forms;

/// <summary>
/// Create or edit a listing. v1 accepted any text in the number fields and crashed on save;
/// here every field is checked and the message appears under the field that needs fixing.
/// </summary>
public partial class PropertyEditorForm : Form
{
    private readonly long? _id;
    private readonly List<string> _newPhotos = [];
    private readonly List<string> _newDocs = [];
    private readonly HashSet<long> _removedPhotos = [];
    private readonly HashSet<long> _removedDocs = [];
    private readonly ToolTip tips = new();
    private Property? _existing;

    public PropertyEditorForm()
        : this(null)
    {
    }

    public PropertyEditorForm(long? id)
    {
        _id = id;
        InitializeComponent();
        Icon = Images.AppIcon;
        var p = AppTheme.Current;
        BackColor = p.Background;
        header.BackColor = footer.BackColor = p.Background;
        fldDescription.TextBox.AcceptsReturn = true;
        btnSave.Click += (_, _) => Save();
        btnAddPhotos.Click += (_, _) => AddFiles(photos: true);
        btnAddDocs.Click += (_, _) => AddFiles(photos: false);

        if (!AppHost.IsRunning)
        {
            return;
        }

        fldYear.Text = DateTime.Today.Year.ToString(Fmt.Us);
        var statuses = Enum.GetValues<ListingStatus>().Where(s => s != ListingStatus.Sold)
            .Select(s => (object)new Choice<ListingStatus>(Fmt.Status(s), s)).ToList();
        selStatus.SetItems(statuses, statuses.FindIndex(s => ((Choice<ListingStatus>)s).Value == ListingStatus.Available));

        var s = AppHost.Services;
        lblReviewNote.Visible = !s.Session.IsAdmin;
        if (id is { } existingId)
        {
            _existing = s.Listings.Get(existingId) ?? throw new InvalidOperationException("Listing not found.");
            Fill(_existing);
        }

        Text = _existing is null ? "New listing" : "Edit listing";
        lblHeading.Text = Text;
        lblReviewNote.Text = _existing?.Approval == ApprovalState.Rejected && !s.Session.IsAdmin
            ? (_existing.ReviewNote.Length > 0 ? $"Requested: \"{_existing.ReviewNote}\"  ·  " : "") +
              "Saving sends this listing back for review."
            : _existing is null ? "An administrator reviews new listings before they appear in Browse." : "";
        lblReviewNote.MaximumSize = new Size(this.S(560), 0); // a long request wraps instead of running under the buttons
        RenderMedia();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        AppTheme.ApplyTitleBar(this);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        tips.Dispose();
        base.OnFormClosed(e);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        fldTitle.Focus();
    }

    private void Fill(Property p)
    {
        fldTitle.Text = p.Title;
        fldLocation.Text = p.Location;
        fldPrice.Text = p.Price.ToString("#,0.##", Fmt.Us);
        fldSize.Text = Fmt.Number(p.SizeM2);
        fldBedrooms.Text = p.Bedrooms.ToString(Fmt.Us);
        fldBathrooms.Text = p.Bathrooms.ToString(Fmt.Us);
        fldYear.Text = p.YearBuilt.ToString(Fmt.Us);
        fldDescription.Text = p.Description;
        if (p.IsSold)
        {
            selStatus.SetItems([new Choice<ListingStatus>("Sold", ListingStatus.Sold)]);
            selStatus.Enabled = false;
        }
        else
        {
            var index = selStatus.ComboBox.Items.Cast<Choice<ListingStatus>>().ToList().FindIndex(c => c.Value == p.Status);
            selStatus.SelectedIndex = Math.Max(0, index);
        }
    }

    private void AddFiles(bool photos)
    {
        var exts = photos ? MediaStore.ImageExtensions : MediaStore.DocumentExtensions;
        var pattern = string.Join(";", exts.Select(e => "*" + e));
        using var dialog = new OpenFileDialog
        {
            Multiselect = true,
            Title = photos ? "Add photos" : "Add documents",
            Filter = $"{(photos ? "Photos" : "Documents")} ({pattern})|{pattern}",
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var target = photos ? _newPhotos : _newDocs;
        foreach (var f in dialog.FileNames)
        {
            if (!target.Contains(f, StringComparer.OrdinalIgnoreCase))
            {
                target.Add(f);
            }
        }

        RenderMedia();
    }

    private void RenderMedia()
    {
        var s = AppHost.Services;
        photos.SuspendLayout();
        foreach (Control c in photos.Controls)
        {
            c.Dispose();
        }

        photos.Controls.Clear();
        if (_existing is not null)
        {
            foreach (var img in s.Listings.Images(_existing.Id).Where(i => !_removedPhotos.Contains(i.Id)))
            {
                var tile = new MediaTile(s.Listings.MediaPath(img.FileName));
                tile.RemoveRequested += (_, _) =>
                {
                    _removedPhotos.Add(img.Id);
                    RenderMedia();
                };
                photos.Controls.Add(tile);
            }
        }

        foreach (var path in _newPhotos.ToList())
        {
            var tile = new MediaTile(path);
            tile.RemoveRequested += (_, _) =>
            {
                _newPhotos.Remove(path);
                RenderMedia();
            };
            photos.Controls.Add(tile);
        }

        photos.ResumeLayout();
        if (photos.Controls.Count > 0 && photos.Controls[0] is MediaTile cover)
        {
            cover.IsCover = true;
        }

        docs.SuspendLayout();
        foreach (Control c in docs.Controls)
        {
            c.Dispose();
        }

        docs.Controls.Clear();
        if (_existing is not null)
        {
            foreach (var d in s.Listings.Documents(_existing.Id).Where(d => !_removedDocs.Contains(d.Id)))
            {
                docs.Controls.Add(DocRow(d.OriginalName, () => _removedDocs.Add(d.Id)));
            }
        }

        foreach (var path in _newDocs.ToList())
        {
            docs.Controls.Add(DocRow(Path.GetFileName(path), () => _newDocs.Remove(path)));
        }

        docs.ResumeLayout();
    }

    private KButton DocRow(string name, Action remove)
    {
        var b = new KButton
        {
            Text = name,
            Glyph = Glyphs.Close,
            Variant = ButtonVariant.Secondary,
            AutoSize = true,
            Margin = this.S(new Padding(0, 0, 0, 6)),
            AccessibleName = $"Remove {name}",
        };
        tips.SetToolTip(b, "Remove this document");
        b.Click += (_, _) =>
        {
            remove();
            RenderMedia();
        };
        return b;
    }

    private void Save()
    {
        foreach (var f in new KField[] { fldTitle, fldLocation, fldPrice, fldSize, fldBedrooms, fldBathrooms, fldYear, fldDescription })
        {
            f.Error = null;
        }

        var ok = true;
        decimal price = 0;
        double size = 0;
        int beds = 0, baths = 0, year = 0;
        if (!Fmt.TryMoney(fldPrice.Text, out price))
        {
            ok = Fail(fldPrice, "Enter the price as a number, e.g. 250,000");
        }

        if (!Fmt.TryDouble(fldSize.Text, out size))
        {
            ok = Fail(fldSize, "Enter the size in m², e.g. 120");
        }

        if (!Fmt.TryInt(fldBedrooms.Text, out beds))
        {
            ok = Fail(fldBedrooms, "Enter a whole number");
        }

        if (!Fmt.TryInt(fldBathrooms.Text, out baths))
        {
            ok = Fail(fldBathrooms, "Enter a whole number");
        }

        if (!Fmt.TryInt(fldYear.Text, out year))
        {
            ok = Fail(fldYear, "Enter a year, e.g. 2015");
        }

        var status = (selStatus.SelectedItem as Choice<ListingStatus>)?.Value ?? ListingStatus.Available;
        if (!ok)
        {
            // Also report title, location and description problems now, not after the numbers are fixed.
            // Placeholder numbers that always pass let the core rules check only the text fields.
            var text = new PropertyDraft(fldTitle.Text, fldLocation.Text, fldDescription.Text, 1, 1, 0, 0, DateTime.Today.Year, status);
            for (var i = 0; i < 3 && ListingService.Validate(text, DateTime.Today.Year) is { Ok: false } textCheck; i++)
            {
                Fail(FieldFor(textCheck.Field), textCheck.Error!);
                text = textCheck.Field switch // make that field pass so the next check can run
                {
                    nameof(PropertyDraft.Title) => text with { Title = "Valid title" },
                    nameof(PropertyDraft.Location) => text with { Location = "Valid location" },
                    _ => text with { Description = "" },
                };
            }

            FocusFirstError();
            return;
        }

        var draft = new PropertyDraft(fldTitle.Text, fldLocation.Text, fldDescription.Text, price, size, beds, baths, year, status);
        var check = ListingService.Validate(draft, DateTime.Today.Year);
        if (!check.Ok)
        {
            Fail(FieldFor(check.Field), check.Error!);
            FocusFirstError();
            return;
        }

        var listings = AppHost.Services.Listings;
        btnSave.IsBusy = true;
        try
        {
            long id;
            if (_existing is null)
            {
                // Create first, then attach: a bad file shouldn't lose the listing that was just saved.
                var created = listings.Create(draft, [], []);
                if (!created.Ok)
                {
                    Fail(FieldFor(created.Field), created.Error!);
                    FocusFirstError();
                    return;
                }

                id = created.Value;
                var attached = listings.AttachFiles(id, _newPhotos, _newDocs);
                if (!attached.Ok)
                {
                    Dialogs.Error(this, "Some files weren't added", attached.Error!);
                }
            }
            else
            {
                id = _existing.Id;
                var updated = listings.Update(id, draft);
                if (!updated.Ok)
                {
                    Fail(FieldFor(updated.Field), updated.Error!);
                    FocusFirstError();
                    return;
                }

                foreach (var img in _removedPhotos)
                {
                    listings.RemoveImage(id, img);
                }

                foreach (var doc in _removedDocs)
                {
                    listings.RemoveDocument(id, doc);
                }

                var attached = listings.AttachFiles(id, _newPhotos, _newDocs);
                if (!attached.Ok)
                {
                    Dialogs.Error(this, "Some files weren't added", attached.Error!);
                }
            }

            DialogResult = DialogResult.OK;
        }
        finally
        {
            btnSave.IsBusy = false;
        }
    }

    private KField FieldFor(string? field) => field switch
    {
        "Location" => fldLocation,
        "Description" => fldDescription,
        "Price" => fldPrice,
        "SizeM2" => fldSize,
        "Bedrooms" => fldBedrooms,
        "Bathrooms" => fldBathrooms,
        "YearBuilt" => fldYear,
        "Status" => selStatus,
        _ => fldTitle,
    };

    private static bool Fail(KField field, string message)
    {
        field.Error = message;
        return false;
    }

    /// <summary>Puts the cursor in the first field, top to bottom, that shows an error.</summary>
    private void FocusFirstError()
    {
        KField[] order = [fldTitle, fldLocation, fldPrice, fldSize, fldBedrooms, fldBathrooms, fldYear, selStatus, fldDescription];
        order.FirstOrDefault(f => f.Error is not null)?.Focus();
    }

    /// <summary>Photo thumbnail with a remove button.</summary>
    private sealed class MediaTile : Control
    {
        private readonly string _path;
        private bool _hoverRemove;
        private bool _isCover;

        public MediaTile(string path)
        {
            _path = path;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Size = this.S(new Size(104, 76));
            Margin = this.S(new Padding(0, 0, 8, 8));
            TabStop = true;
            AccessibleName = "Photo " + Path.GetFileName(path) + ". Press Delete to remove.";
        }

        public event EventHandler? RemoveRequested;

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool IsCover
        {
            get => _isCover;
            set
            {
                _isCover = value;
                Invalidate();
            }
        }

        private Rectangle RemoveRect => new(Width - this.S(28), this.S(4), this.S(24), this.S(24));

        protected override void OnMouseMove(MouseEventArgs e)
        {
            var hot = RemoveRect.Contains(e.Location);
            if (hot != _hoverRemove)
            {
                _hoverRemove = hot;
                Cursor = hot ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }

            base.OnMouseMove(e);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (RemoveRect.Contains(e.Location))
            {
                RemoveRequested?.Invoke(this, EventArgs.Empty);
            }

            base.OnMouseClick(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                RemoveRequested?.Invoke(this, EventArgs.Empty);
            }

            base.OnKeyDown(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            var p = AppTheme.Current;
            g.Clear(p.Surface);
            AppTheme.HighQuality(g);
            using var path = AppTheme.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), this.Sf(8));
            var state = g.Save();
            g.SetClip(path);
            var img = Images.Load(_path, 240);
            if (img is not null)
            {
                Images.DrawCover(g, img, ClientRectangle);
            }
            else
            {
                Images.DrawPlaceholder(g, ClientRectangle, "Can't open");
            }

            if (_isCover)
            {
                using var band = new SolidBrush(Color.FromArgb(190, 10, 16, 32));
                var bandHeight = this.S(20);
                g.FillRectangle(band, 0, Height - bandHeight, Width, bandHeight);
                KText.Draw(g, "Cover", Fonts.Caption, new Rectangle(0, Height - bandHeight, Width, bandHeight), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            g.Restore(state);
            using (var b = new SolidBrush(_hoverRemove ? p.Danger : Color.FromArgb(200, 10, 16, 32)))
            {
                g.FillEllipse(b, RemoveRect);
            }

            using (var icon = Fonts.Icon(8f))
            {
                KText.Draw(g, Glyphs.Close, icon, RemoveRect, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            if (Focused)
            {
                using var pen = new Pen(p.Focus, this.Sf(2f));
                g.DrawPath(pen, path);
            }
        }
    }
}
