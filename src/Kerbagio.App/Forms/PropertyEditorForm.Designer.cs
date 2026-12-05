#nullable disable

namespace Kerbagio.App.Forms;

partial class PropertyEditorForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        layout = new TableLayoutPanel();
        fieldsCard = new Kerbagio.App.Controls.KCard();
        fields = new TableLayoutPanel();
        fldTitle = new Kerbagio.App.Controls.KTextField();
        fldLocation = new Kerbagio.App.Controls.KTextField();
        fldPrice = new Kerbagio.App.Controls.KTextField();
        fldSize = new Kerbagio.App.Controls.KTextField();
        fldBedrooms = new Kerbagio.App.Controls.KTextField();
        fldBathrooms = new Kerbagio.App.Controls.KTextField();
        fldYear = new Kerbagio.App.Controls.KTextField();
        selStatus = new Kerbagio.App.Controls.KSelect();
        fldDescription = new Kerbagio.App.Controls.KTextField();
        mediaCard = new Kerbagio.App.Controls.KCard();
        lblPhotos = new Kerbagio.App.Controls.KLabel();
        lblPhotosHint = new Kerbagio.App.Controls.KLabel();
        photos = new FlowLayoutPanel();
        btnAddPhotos = new Kerbagio.App.Controls.KButton();
        lblDocs = new Kerbagio.App.Controls.KLabel();
        docs = new FlowLayoutPanel();
        btnAddDocs = new Kerbagio.App.Controls.KButton();
        footer = new Panel();
        lblReviewNote = new Kerbagio.App.Controls.KLabel();
        btnSave = new Kerbagio.App.Controls.KButton();
        btnCancel = new Kerbagio.App.Controls.KButton();
        header = new Panel();
        lblHeading = new Kerbagio.App.Controls.KLabel();
        layout.SuspendLayout();
        fieldsCard.SuspendLayout();
        fields.SuspendLayout();
        mediaCard.SuspendLayout();
        footer.SuspendLayout();
        header.SuspendLayout();
        SuspendLayout();
        //
        // layout
        //
        layout.ColumnCount = 2;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380F));
        layout.Controls.Add(fieldsCard, 0, 0);
        layout.Controls.Add(mediaCard, 1, 0);
        layout.Dock = DockStyle.Fill;
        layout.Name = "layout";
        layout.Size = new Size(1032, 620);
        layout.RowCount = 1;
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.TabIndex = 1;
        //
        // fieldsCard
        //
        fieldsCard.Controls.Add(fields);
        fieldsCard.Dock = DockStyle.Fill;
        fieldsCard.Margin = new Padding(0, 0, 16, 0);
        fieldsCard.Name = "fieldsCard";
        fieldsCard.Size = new Size(636, 620);
        fieldsCard.Padding = new Padding(24, 16, 24, 8);
        fieldsCard.TabIndex = 0;
        //
        // fields
        //
        fields.ColumnCount = 2;
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        fields.Controls.Add(fldTitle, 0, 0);
        fields.Controls.Add(fldLocation, 0, 1);
        fields.Controls.Add(fldPrice, 0, 2);
        fields.Controls.Add(fldSize, 1, 2);
        fields.Controls.Add(fldBedrooms, 0, 3);
        fields.Controls.Add(fldBathrooms, 1, 3);
        fields.Controls.Add(fldYear, 0, 4);
        fields.Controls.Add(selStatus, 1, 4);
        fields.Controls.Add(fldDescription, 0, 5);
        fields.SetColumnSpan(fldTitle, 2);
        fields.SetColumnSpan(fldLocation, 2);
        fields.SetColumnSpan(fldDescription, 2);
        fields.Dock = DockStyle.Fill;
        fields.Name = "fields";
        fields.RowCount = 6;
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        fields.TabIndex = 0;
        //
        // fldTitle
        //
        fldTitle.Dock = DockStyle.Fill;
        fldTitle.LabelText = "Title";
        fldTitle.Margin = new Padding(0);
        fldTitle.MaxLength = 80;
        fldTitle.Name = "fldTitle";
        fldTitle.Placeholder = "e.g. Sea-view apartment";
        fldTitle.TabIndex = 0;
        //
        // fldLocation
        //
        fldLocation.Dock = DockStyle.Fill;
        fldLocation.LabelText = "Location";
        fldLocation.Margin = new Padding(0);
        fldLocation.MaxLength = 100;
        fldLocation.Name = "fldLocation";
        fldLocation.Placeholder = "Area, city";
        fldLocation.TabIndex = 1;
        //
        // fldPrice
        //
        fldPrice.Dock = DockStyle.Fill;
        fldPrice.LabelText = "Price (USD)";
        fldPrice.Margin = new Padding(0, 0, 12, 0);
        fldPrice.Name = "fldPrice";
        fldPrice.Placeholder = "250,000";
        fldPrice.TabIndex = 2;
        //
        // fldSize
        //
        fldSize.Dock = DockStyle.Fill;
        fldSize.LabelText = "Size (m²)";
        fldSize.Margin = new Padding(0);
        fldSize.Name = "fldSize";
        fldSize.Placeholder = "120";
        fldSize.TabIndex = 3;
        //
        // fldBedrooms
        //
        fldBedrooms.Dock = DockStyle.Fill;
        fldBedrooms.LabelText = "Bedrooms";
        fldBedrooms.Margin = new Padding(0, 0, 12, 0);
        fldBedrooms.Name = "fldBedrooms";
        fldBedrooms.TabIndex = 4;
        fldBedrooms.Text = "2";
        //
        // fldBathrooms
        //
        fldBathrooms.Dock = DockStyle.Fill;
        fldBathrooms.LabelText = "Bathrooms";
        fldBathrooms.Margin = new Padding(0);
        fldBathrooms.Name = "fldBathrooms";
        fldBathrooms.TabIndex = 5;
        fldBathrooms.Text = "1";
        //
        // fldYear
        //
        fldYear.Dock = DockStyle.Fill;
        fldYear.LabelText = "Year built";
        fldYear.Margin = new Padding(0, 0, 12, 0);
        fldYear.Name = "fldYear";
        fldYear.TabIndex = 6;
        //
        // selStatus
        //
        selStatus.Dock = DockStyle.Fill;
        selStatus.LabelText = "Status";
        selStatus.Margin = new Padding(0);
        selStatus.Name = "selStatus";
        selStatus.TabIndex = 7;
        //
        // fldDescription
        //
        fldDescription.BoxHeight = 120;
        fldDescription.Dock = DockStyle.Top;
        fldDescription.LabelText = "Description";
        fldDescription.Margin = new Padding(0);
        fldDescription.MaxLength = 2000;
        fldDescription.Multiline = true;
        fldDescription.Name = "fldDescription";
        fldDescription.Placeholder = "What makes this place special? Views, parking, recent renovations…";
        fldDescription.TabIndex = 8;
        //
        // mediaCard
        //
        mediaCard.Controls.Add(lblPhotos);
        mediaCard.Controls.Add(lblPhotosHint);
        mediaCard.Controls.Add(photos);
        mediaCard.Controls.Add(btnAddPhotos);
        mediaCard.Controls.Add(lblDocs);
        mediaCard.Controls.Add(docs);
        mediaCard.Controls.Add(btnAddDocs);
        mediaCard.Dock = DockStyle.Fill;
        mediaCard.Margin = new Padding(0);
        mediaCard.Name = "mediaCard";
        mediaCard.Size = new Size(380, 620);
        mediaCard.Padding = new Padding(20);
        mediaCard.TabIndex = 1;
        //
        // lblPhotos
        //
        lblPhotos.Location = new Point(20, 16);
        lblPhotos.Name = "lblPhotos";
        lblPhotos.TabIndex = 0;
        lblPhotos.Text = "Photos";
        lblPhotos.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        //
        // lblPhotosHint
        //
        lblPhotosHint.Location = new Point(20, 44);
        lblPhotosHint.Name = "lblPhotosHint";
        lblPhotosHint.TabIndex = 1;
        lblPhotosHint.Text = "The first photo is the cover. JPG, PNG or WebP, up to 15 MB.";
        lblPhotosHint.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // photos
        //
        photos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        photos.AutoScroll = true;
        photos.Location = new Point(20, 70);
        photos.Name = "photos";
        photos.Size = new Size(340, 236);
        photos.TabIndex = 2;
        //
        // btnAddPhotos
        //
        btnAddPhotos.AutoSize = true;
        btnAddPhotos.Glyph = "";
        btnAddPhotos.Location = new Point(20, 314);
        btnAddPhotos.Name = "btnAddPhotos";
        btnAddPhotos.Size = new Size(130, 40);
        btnAddPhotos.TabIndex = 3;
        btnAddPhotos.Text = "Add photos";
        btnAddPhotos.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // lblDocs
        //
        lblDocs.Location = new Point(20, 376);
        lblDocs.Name = "lblDocs";
        lblDocs.TabIndex = 4;
        lblDocs.Text = "Documents";
        lblDocs.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        //
        // docs
        //
        docs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        docs.AutoScroll = true;
        docs.FlowDirection = FlowDirection.TopDown;
        docs.Location = new Point(20, 408);
        docs.Name = "docs";
        docs.Size = new Size(340, 120);
        docs.TabIndex = 5;
        docs.WrapContents = false;
        //
        // btnAddDocs
        //
        btnAddDocs.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAddDocs.AutoSize = true;
        btnAddDocs.Glyph = "";
        btnAddDocs.Location = new Point(20, 536);
        btnAddDocs.Name = "btnAddDocs";
        btnAddDocs.Size = new Size(160, 40);
        btnAddDocs.TabIndex = 6;
        btnAddDocs.Text = "Add documents";
        btnAddDocs.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // footer
        //
        footer.Controls.Add(lblReviewNote);
        footer.Controls.Add(btnSave);
        footer.Controls.Add(btnCancel);
        footer.Dock = DockStyle.Bottom;
        footer.Name = "footer";
        footer.Size = new Size(1032, 68);
        footer.TabIndex = 2;
        //
        // lblReviewNote
        //
        lblReviewNote.Anchor = AnchorStyles.Left;
        lblReviewNote.Location = new Point(0, 28);
        lblReviewNote.Name = "lblReviewNote";
        lblReviewNote.TabIndex = 2;
        lblReviewNote.Text = "An administrator reviews new listings before they appear in Browse.";
        lblReviewNote.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // btnSave
        //
        btnSave.Anchor = AnchorStyles.Right;
        btnSave.BusyText = "Saving…";
        btnSave.Location = new Point(892, 20);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(140, 44);
        btnSave.TabIndex = 1;
        btnSave.Text = "Save listing";
        //
        // btnCancel
        //
        btnCancel.Anchor = AnchorStyles.Right;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(776, 20);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(104, 44);
        btnCancel.TabIndex = 0;
        btnCancel.Text = "Cancel";
        btnCancel.Variant = Kerbagio.App.Controls.ButtonVariant.Secondary;
        //
        // header
        //
        header.Controls.Add(lblHeading);
        header.Dock = DockStyle.Top;
        header.Name = "header";
        header.Size = new Size(1032, 56);
        header.TabIndex = 0;
        //
        // lblHeading
        //
        lblHeading.Location = new Point(0, 0);
        lblHeading.Name = "lblHeading";
        lblHeading.TabIndex = 0;
        lblHeading.Text = "New listing";
        lblHeading.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // PropertyEditorForm
        //
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnCancel;
        ClientSize = new Size(1080, 780);
        Controls.Add(layout);
        Controls.Add(footer);
        Controls.Add(header);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(980, 760);
        Name = "PropertyEditorForm";
        Padding = new Padding(24, 20, 24, 16);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Listing";
        layout.ResumeLayout(false);
        fieldsCard.ResumeLayout(false);
        fields.ResumeLayout(false);
        mediaCard.ResumeLayout(false);
        mediaCard.PerformLayout();
        footer.ResumeLayout(false);
        footer.PerformLayout();
        header.ResumeLayout(false);
        header.PerformLayout();
        ResumeLayout(false);
    }

    private TableLayoutPanel layout;
    private Kerbagio.App.Controls.KCard fieldsCard;
    private TableLayoutPanel fields;
    private Kerbagio.App.Controls.KTextField fldTitle;
    private Kerbagio.App.Controls.KTextField fldLocation;
    private Kerbagio.App.Controls.KTextField fldPrice;
    private Kerbagio.App.Controls.KTextField fldSize;
    private Kerbagio.App.Controls.KTextField fldBedrooms;
    private Kerbagio.App.Controls.KTextField fldBathrooms;
    private Kerbagio.App.Controls.KTextField fldYear;
    private Kerbagio.App.Controls.KSelect selStatus;
    private Kerbagio.App.Controls.KTextField fldDescription;
    private Kerbagio.App.Controls.KCard mediaCard;
    private Kerbagio.App.Controls.KLabel lblPhotos;
    private Kerbagio.App.Controls.KLabel lblPhotosHint;
    private FlowLayoutPanel photos;
    private Kerbagio.App.Controls.KButton btnAddPhotos;
    private Kerbagio.App.Controls.KLabel lblDocs;
    private FlowLayoutPanel docs;
    private Kerbagio.App.Controls.KButton btnAddDocs;
    private Panel footer;
    private Kerbagio.App.Controls.KLabel lblReviewNote;
    private Kerbagio.App.Controls.KButton btnSave;
    private Kerbagio.App.Controls.KButton btnCancel;
    private Panel header;
    private Kerbagio.App.Controls.KLabel lblHeading;
}
