namespace AnthonyKerbageProject
{
    partial class PropertyListForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PropertyListForm));
            labelSignUp = new Label();
            listView1 = new ListView();
            BackButton = new Button();
            pictureBoxPreview = new PictureBox();
            buttonNextImage = new Button();
            buttonPrevImage = new Button();
            textBoxLocation = new TextBox();
            textBoxMinPrice = new TextBox();
            textBoxMaxPrice = new TextBox();
            textBoxMinBeds = new TextBox();
            textBoxMaxBeds = new TextBox();
            textBoxMinBaths = new TextBox();
            textBoxMaxBaths = new TextBox();
            textBoxMaxYear = new TextBox();
            textBoxMinYear = new TextBox();
            comboBoxStatus = new ComboBox();
            buttonSearch = new Button();
            buttonClearFilters = new Button();
            buttonContactOwner = new Button();
            buttonFavorite = new Button();
            chkFavoritesOnly = new CheckBox();
            buttonRemoveFavorite = new Button();
            buttonAddToCompare = new Button();
            buttonShowComparison = new Button();
            buttonClearCompare = new Button();
            buttonRemoveCompare = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).BeginInit();
            SuspendLayout();
            // 
            // labelSignUp
            // 
            labelSignUp.AutoSize = true;
            labelSignUp.BackColor = Color.Transparent;
            labelSignUp.Font = new Font("Segoe UI Black", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSignUp.ForeColor = Color.White;
            labelSignUp.Location = new Point(152, 19);
            labelSignUp.Name = "labelSignUp";
            labelSignUp.Size = new Size(875, 96);
            labelSignUp.TabIndex = 3;
            labelSignUp.Text = "Saved Property Listings";
            labelSignUp.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // listView1
            // 
            listView1.BackColor = Color.FromArgb(40, 40, 40);
            listView1.BorderStyle = BorderStyle.FixedSingle;
            listView1.ForeColor = Color.Gainsboro;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(12, 137);
            listView1.Name = "listView1";
            listView1.Size = new Size(780, 449);
            listView1.TabIndex = 4;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // BackButton
            // 
            BackButton.BackColor = Color.FromArgb(40, 40, 40);
            BackButton.Cursor = Cursors.Hand;
            BackButton.FlatAppearance.BorderColor = Color.Gray;
            BackButton.FlatStyle = FlatStyle.Flat;
            BackButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BackButton.ForeColor = Color.White;
            BackButton.Location = new Point(12, 687);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(100, 45);
            BackButton.TabIndex = 9;
            BackButton.Text = "Back";
            BackButton.UseVisualStyleBackColor = false;
            BackButton.Click += BackButton_Click;
            // 
            // pictureBoxPreview
            // 
            pictureBoxPreview.BackColor = Color.FromArgb(40, 40, 40);
            pictureBoxPreview.Location = new Point(820, 408);
            pictureBoxPreview.Name = "pictureBoxPreview";
            pictureBoxPreview.Size = new Size(254, 178);
            pictureBoxPreview.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxPreview.TabIndex = 20;
            pictureBoxPreview.TabStop = false;
            pictureBoxPreview.Click += pictureBoxPreview_Click;
            // 
            // buttonNextImage
            // 
            buttonNextImage.BackColor = Color.FromArgb(40, 40, 40);
            buttonNextImage.Cursor = Cursors.Hand;
            buttonNextImage.FlatAppearance.BorderColor = Color.Gray;
            buttonNextImage.FlatStyle = FlatStyle.Flat;
            buttonNextImage.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonNextImage.ForeColor = Color.White;
            buttonNextImage.Location = new Point(950, 592);
            buttonNextImage.Name = "buttonNextImage";
            buttonNextImage.Size = new Size(124, 45);
            buttonNextImage.TabIndex = 21;
            buttonNextImage.Text = "Next";
            buttonNextImage.UseVisualStyleBackColor = false;
            buttonNextImage.Click += buttonNextImage_Click;
            // 
            // buttonPrevImage
            // 
            buttonPrevImage.BackColor = Color.FromArgb(40, 40, 40);
            buttonPrevImage.Cursor = Cursors.Hand;
            buttonPrevImage.FlatAppearance.BorderColor = Color.Gray;
            buttonPrevImage.FlatStyle = FlatStyle.Flat;
            buttonPrevImage.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonPrevImage.ForeColor = Color.White;
            buttonPrevImage.Location = new Point(820, 592);
            buttonPrevImage.Name = "buttonPrevImage";
            buttonPrevImage.Size = new Size(124, 45);
            buttonPrevImage.TabIndex = 22;
            buttonPrevImage.Text = "Prev";
            buttonPrevImage.UseVisualStyleBackColor = false;
            buttonPrevImage.Click += buttonPrevImage_Click;
            // 
            // textBoxLocation
            // 
            textBoxLocation.BackColor = Color.FromArgb(40, 40, 40);
            textBoxLocation.BorderStyle = BorderStyle.FixedSingle;
            textBoxLocation.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxLocation.ForeColor = Color.White;
            textBoxLocation.Location = new Point(820, 137);
            textBoxLocation.Name = "textBoxLocation";
            textBoxLocation.PlaceholderText = "Location";
            textBoxLocation.Size = new Size(254, 39);
            textBoxLocation.TabIndex = 24;
            // 
            // textBoxMinPrice
            // 
            textBoxMinPrice.BackColor = Color.FromArgb(40, 40, 40);
            textBoxMinPrice.BorderStyle = BorderStyle.FixedSingle;
            textBoxMinPrice.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMinPrice.ForeColor = Color.White;
            textBoxMinPrice.Location = new Point(820, 227);
            textBoxMinPrice.Name = "textBoxMinPrice";
            textBoxMinPrice.PlaceholderText = "Min Price";
            textBoxMinPrice.Size = new Size(124, 39);
            textBoxMinPrice.TabIndex = 25;
            // 
            // textBoxMaxPrice
            // 
            textBoxMaxPrice.BackColor = Color.FromArgb(40, 40, 40);
            textBoxMaxPrice.BorderStyle = BorderStyle.FixedSingle;
            textBoxMaxPrice.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMaxPrice.ForeColor = Color.White;
            textBoxMaxPrice.Location = new Point(950, 227);
            textBoxMaxPrice.Name = "textBoxMaxPrice";
            textBoxMaxPrice.PlaceholderText = "Max Price";
            textBoxMaxPrice.Size = new Size(124, 39);
            textBoxMaxPrice.TabIndex = 26;
            // 
            // textBoxMinBeds
            // 
            textBoxMinBeds.BackColor = Color.FromArgb(40, 40, 40);
            textBoxMinBeds.BorderStyle = BorderStyle.FixedSingle;
            textBoxMinBeds.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMinBeds.ForeColor = Color.White;
            textBoxMinBeds.Location = new Point(950, 317);
            textBoxMinBeds.Name = "textBoxMinBeds";
            textBoxMinBeds.PlaceholderText = "Min Bed(s)";
            textBoxMinBeds.Size = new Size(124, 39);
            textBoxMinBeds.TabIndex = 27;
            // 
            // textBoxMaxBeds
            // 
            textBoxMaxBeds.BackColor = Color.FromArgb(40, 40, 40);
            textBoxMaxBeds.BorderStyle = BorderStyle.FixedSingle;
            textBoxMaxBeds.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMaxBeds.ForeColor = Color.White;
            textBoxMaxBeds.Location = new Point(820, 317);
            textBoxMaxBeds.Name = "textBoxMaxBeds";
            textBoxMaxBeds.PlaceholderText = "Max Bed(s)";
            textBoxMaxBeds.Size = new Size(124, 39);
            textBoxMaxBeds.TabIndex = 28;
            // 
            // textBoxMinBaths
            // 
            textBoxMinBaths.BackColor = Color.FromArgb(40, 40, 40);
            textBoxMinBaths.BorderStyle = BorderStyle.FixedSingle;
            textBoxMinBaths.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMinBaths.ForeColor = Color.White;
            textBoxMinBaths.Location = new Point(820, 272);
            textBoxMinBaths.Name = "textBoxMinBaths";
            textBoxMinBaths.PlaceholderText = "Min Bath(s)";
            textBoxMinBaths.Size = new Size(124, 39);
            textBoxMinBaths.TabIndex = 29;
            // 
            // textBoxMaxBaths
            // 
            textBoxMaxBaths.BackColor = Color.FromArgb(40, 40, 40);
            textBoxMaxBaths.BorderStyle = BorderStyle.FixedSingle;
            textBoxMaxBaths.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMaxBaths.ForeColor = Color.White;
            textBoxMaxBaths.Location = new Point(950, 272);
            textBoxMaxBaths.Name = "textBoxMaxBaths";
            textBoxMaxBaths.PlaceholderText = "Max Bath(s)";
            textBoxMaxBaths.Size = new Size(124, 39);
            textBoxMaxBaths.TabIndex = 30;
            // 
            // textBoxMaxYear
            // 
            textBoxMaxYear.BackColor = Color.FromArgb(40, 40, 40);
            textBoxMaxYear.BorderStyle = BorderStyle.FixedSingle;
            textBoxMaxYear.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMaxYear.ForeColor = Color.White;
            textBoxMaxYear.Location = new Point(950, 182);
            textBoxMaxYear.Name = "textBoxMaxYear";
            textBoxMaxYear.PlaceholderText = "Max Year";
            textBoxMaxYear.Size = new Size(124, 39);
            textBoxMaxYear.TabIndex = 31;
            // 
            // textBoxMinYear
            // 
            textBoxMinYear.BackColor = Color.FromArgb(40, 40, 40);
            textBoxMinYear.BorderStyle = BorderStyle.FixedSingle;
            textBoxMinYear.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMinYear.ForeColor = Color.White;
            textBoxMinYear.Location = new Point(820, 182);
            textBoxMinYear.Name = "textBoxMinYear";
            textBoxMinYear.PlaceholderText = "Min Year";
            textBoxMinYear.Size = new Size(124, 39);
            textBoxMinYear.TabIndex = 32;
            textBoxMinYear.TextChanged += textBoxMinYear_TextChanged;
            // 
            // comboBoxStatus
            // 
            comboBoxStatus.BackColor = Color.FromArgb(40, 40, 40);
            comboBoxStatus.Cursor = Cursors.Hand;
            comboBoxStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStatus.FlatStyle = FlatStyle.Flat;
            comboBoxStatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxStatus.ForeColor = Color.White;
            comboBoxStatus.FormattingEnabled = true;
            comboBoxStatus.Location = new Point(820, 362);
            comboBoxStatus.Name = "comboBoxStatus";
            comboBoxStatus.Size = new Size(254, 40);
            comboBoxStatus.TabIndex = 33;
            // 
            // buttonSearch
            // 
            buttonSearch.BackColor = Color.FromArgb(40, 40, 40);
            buttonSearch.Cursor = Cursors.Hand;
            buttonSearch.FlatAppearance.BorderColor = Color.Gray;
            buttonSearch.FlatStyle = FlatStyle.Flat;
            buttonSearch.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSearch.ForeColor = Color.DimGray;
            buttonSearch.Location = new Point(1082, 362);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(84, 40);
            buttonSearch.TabIndex = 34;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = false;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // buttonClearFilters
            // 
            buttonClearFilters.BackColor = Color.FromArgb(40, 40, 40);
            buttonClearFilters.Cursor = Cursors.Hand;
            buttonClearFilters.FlatAppearance.BorderColor = Color.Gray;
            buttonClearFilters.FlatStyle = FlatStyle.Flat;
            buttonClearFilters.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonClearFilters.ForeColor = Color.DimGray;
            buttonClearFilters.Location = new Point(1082, 317);
            buttonClearFilters.Name = "buttonClearFilters";
            buttonClearFilters.Size = new Size(84, 39);
            buttonClearFilters.TabIndex = 36;
            buttonClearFilters.Text = "Clear";
            buttonClearFilters.UseVisualStyleBackColor = false;
            buttonClearFilters.Click += buttonClearFilters_Click;
            // 
            // buttonContactOwner
            // 
            buttonContactOwner.BackColor = Color.FromArgb(40, 40, 40);
            buttonContactOwner.Cursor = Cursors.Hand;
            buttonContactOwner.FlatAppearance.BorderColor = Color.Gray;
            buttonContactOwner.FlatStyle = FlatStyle.Flat;
            buttonContactOwner.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonContactOwner.ForeColor = Color.White;
            buttonContactOwner.Location = new Point(12, 592);
            buttonContactOwner.Name = "buttonContactOwner";
            buttonContactOwner.Size = new Size(105, 68);
            buttonContactOwner.TabIndex = 37;
            buttonContactOwner.Text = "Contact \r\nOwner";
            buttonContactOwner.UseVisualStyleBackColor = false;
            buttonContactOwner.Click += buttonContactOwner_Click;
            // 
            // buttonFavorite
            // 
            buttonFavorite.BackColor = Color.FromArgb(40, 40, 40);
            buttonFavorite.Cursor = Cursors.Hand;
            buttonFavorite.FlatAppearance.BorderColor = Color.Gray;
            buttonFavorite.FlatStyle = FlatStyle.Flat;
            buttonFavorite.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonFavorite.ForeColor = Color.White;
            buttonFavorite.Location = new Point(541, 592);
            buttonFavorite.Name = "buttonFavorite";
            buttonFavorite.Size = new Size(142, 64);
            buttonFavorite.TabIndex = 38;
            buttonFavorite.Text = "Add To\r\nFav";
            buttonFavorite.UseVisualStyleBackColor = false;
            buttonFavorite.Click += buttonFavorite_Click;
            // 
            // chkFavoritesOnly
            // 
            chkFavoritesOnly.BackColor = Color.FromArgb(40, 40, 40);
            chkFavoritesOnly.Cursor = Cursors.Hand;
            chkFavoritesOnly.FlatStyle = FlatStyle.Popup;
            chkFavoritesOnly.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkFavoritesOnly.ForeColor = Color.Gray;
            chkFavoritesOnly.Location = new Point(689, 630);
            chkFavoritesOnly.Name = "chkFavoritesOnly";
            chkFavoritesOnly.Size = new Size(116, 68);
            chkFavoritesOnly.TabIndex = 39;
            chkFavoritesOnly.Text = "Show Favorites";
            chkFavoritesOnly.UseVisualStyleBackColor = false;
            // 
            // buttonRemoveFavorite
            // 
            buttonRemoveFavorite.BackColor = Color.FromArgb(40, 40, 40);
            buttonRemoveFavorite.Cursor = Cursors.Hand;
            buttonRemoveFavorite.FlatAppearance.BorderColor = Color.Gray;
            buttonRemoveFavorite.FlatStyle = FlatStyle.Flat;
            buttonRemoveFavorite.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRemoveFavorite.ForeColor = Color.White;
            buttonRemoveFavorite.Location = new Point(541, 668);
            buttonRemoveFavorite.Name = "buttonRemoveFavorite";
            buttonRemoveFavorite.Size = new Size(142, 64);
            buttonRemoveFavorite.TabIndex = 40;
            buttonRemoveFavorite.Text = "Remove\r\nFav";
            buttonRemoveFavorite.UseVisualStyleBackColor = false;
            buttonRemoveFavorite.Click += buttonRemoveFavorite_Click;
            // 
            // buttonAddToCompare
            // 
            buttonAddToCompare.BackColor = Color.FromArgb(40, 40, 40);
            buttonAddToCompare.Cursor = Cursors.Hand;
            buttonAddToCompare.FlatAppearance.BorderColor = Color.Gray;
            buttonAddToCompare.FlatStyle = FlatStyle.Flat;
            buttonAddToCompare.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold | FontStyle.Italic);
            buttonAddToCompare.ForeColor = Color.White;
            buttonAddToCompare.Location = new Point(182, 592);
            buttonAddToCompare.Name = "buttonAddToCompare";
            buttonAddToCompare.Size = new Size(142, 64);
            buttonAddToCompare.TabIndex = 41;
            buttonAddToCompare.Text = "Add To \r\nCompare";
            buttonAddToCompare.UseVisualStyleBackColor = false;
            buttonAddToCompare.Click += buttonAddToCompare_Click;
            // 
            // buttonShowComparison
            // 
            buttonShowComparison.BackColor = Color.FromArgb(40, 40, 40);
            buttonShowComparison.Cursor = Cursors.Hand;
            buttonShowComparison.FlatAppearance.BorderColor = Color.Gray;
            buttonShowComparison.FlatStyle = FlatStyle.Flat;
            buttonShowComparison.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            buttonShowComparison.ForeColor = Color.White;
            buttonShowComparison.Location = new Point(330, 668);
            buttonShowComparison.Name = "buttonShowComparison";
            buttonShowComparison.Size = new Size(142, 64);
            buttonShowComparison.TabIndex = 42;
            buttonShowComparison.Text = "Show \r\nComparisons";
            buttonShowComparison.UseVisualStyleBackColor = false;
            buttonShowComparison.Click += buttonShowComparison_Click;
            // 
            // buttonClearCompare
            // 
            buttonClearCompare.BackColor = Color.FromArgb(40, 40, 40);
            buttonClearCompare.Cursor = Cursors.Hand;
            buttonClearCompare.FlatAppearance.BorderColor = Color.Gray;
            buttonClearCompare.FlatStyle = FlatStyle.Flat;
            buttonClearCompare.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            buttonClearCompare.ForeColor = Color.White;
            buttonClearCompare.Location = new Point(330, 592);
            buttonClearCompare.Name = "buttonClearCompare";
            buttonClearCompare.Size = new Size(142, 64);
            buttonClearCompare.TabIndex = 43;
            buttonClearCompare.Text = "Clear \r\nCompare";
            buttonClearCompare.UseVisualStyleBackColor = false;
            buttonClearCompare.Click += buttonClearCompare_Click;
            // 
            // buttonRemoveCompare
            // 
            buttonRemoveCompare.BackColor = Color.FromArgb(40, 40, 40);
            buttonRemoveCompare.Cursor = Cursors.Hand;
            buttonRemoveCompare.FlatAppearance.BorderColor = Color.Gray;
            buttonRemoveCompare.FlatStyle = FlatStyle.Flat;
            buttonRemoveCompare.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold | FontStyle.Italic);
            buttonRemoveCompare.ForeColor = Color.White;
            buttonRemoveCompare.Location = new Point(182, 668);
            buttonRemoveCompare.Name = "buttonRemoveCompare";
            buttonRemoveCompare.Size = new Size(142, 64);
            buttonRemoveCompare.TabIndex = 44;
            buttonRemoveCompare.Text = "Remove \r\nfrom Comp";
            buttonRemoveCompare.UseVisualStyleBackColor = false;
            buttonRemoveCompare.Click += buttonRemoveCompare_Click;
            // 
            // PropertyListForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1178, 744);
            Controls.Add(buttonRemoveCompare);
            Controls.Add(buttonClearCompare);
            Controls.Add(buttonShowComparison);
            Controls.Add(buttonAddToCompare);
            Controls.Add(buttonRemoveFavorite);
            Controls.Add(chkFavoritesOnly);
            Controls.Add(buttonFavorite);
            Controls.Add(buttonContactOwner);
            Controls.Add(buttonClearFilters);
            Controls.Add(buttonSearch);
            Controls.Add(comboBoxStatus);
            Controls.Add(textBoxMinYear);
            Controls.Add(textBoxMaxYear);
            Controls.Add(textBoxMaxBaths);
            Controls.Add(textBoxMinBaths);
            Controls.Add(textBoxMaxBeds);
            Controls.Add(textBoxMinBeds);
            Controls.Add(textBoxMaxPrice);
            Controls.Add(textBoxMinPrice);
            Controls.Add(textBoxLocation);
            Controls.Add(buttonPrevImage);
            Controls.Add(buttonNextImage);
            Controls.Add(pictureBoxPreview);
            Controls.Add(BackButton);
            Controls.Add(listView1);
            Controls.Add(labelSignUp);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "PropertyListForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Property List";
            Load += PropertyListForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelSignUp;
        private ListView listView1;
        private Button BackButton;
        private PictureBox pictureBoxPreview;
        private Button buttonNextImage;
        private Button buttonPrevImage;
        private TextBox textBoxLocation;
        private TextBox textBoxMinPrice;
        private TextBox textBoxMaxPrice;
        private TextBox textBoxMinBeds;
        private TextBox textBoxMaxBeds;
        private TextBox textBoxMinBaths;
        private TextBox textBoxMaxBaths;
        private TextBox textBoxMaxYear;
        private TextBox textBoxMinYear;
        private ComboBox comboBoxStatus;
        private Button buttonSearch;
        private Button buttonClearFilters;
        private Button buttonContactOwner;
        private Button buttonFavorite;
        private CheckBox chkFavoritesOnly;
        private Button buttonRemoveFavorite;
        private Button buttonAddToCompare;
        private Button buttonShowComparison;
        private Button buttonClearCompare;
        private Button buttonRemoveCompare;
    }
}