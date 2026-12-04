namespace AnthonyKerbageProject
{
    partial class AddPropertyForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddPropertyForm));
            labelSignUp = new Label();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            textBoxLocation = new TextBox();
            textBoxSize = new TextBox();
            textBoxPrice = new TextBox();
            textBoxBedrooms = new TextBox();
            textBoxYearBuilt = new TextBox();
            textBoxBathrooms = new TextBox();
            textBoxImage = new TextBox();
            label8 = new Label();
            comboBoxStatus = new ComboBox();
            pictureBoxPreview = new PictureBox();
            buttonBrowse = new Button();
            buttonSave = new Button();
            buttonUploadDocs = new Button();
            backButton = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).BeginInit();
            SuspendLayout();
            // 
            // labelSignUp
            // 
            labelSignUp.AutoSize = true;
            labelSignUp.BackColor = Color.Transparent;
            labelSignUp.Font = new Font("Segoe UI Black", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSignUp.ForeColor = Color.White;
            labelSignUp.Location = new Point(330, 9);
            labelSignUp.Name = "labelSignUp";
            labelSignUp.Size = new Size(518, 96);
            labelSignUp.TabIndex = 2;
            labelSignUp.Text = "Add Property";
            labelSignUp.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.WhiteSmoke;
            label2.Location = new Point(205, 115);
            label2.Name = "label2";
            label2.Size = new Size(104, 32);
            label2.TabIndex = 3;
            label2.Text = "Location";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(205, 155);
            label1.Name = "label1";
            label1.Size = new Size(148, 64);
            label1.TabIndex = 4;
            label1.Text = "Price (server:\r\n       $,€,£)";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.WhiteSmoke;
            label3.Location = new Point(205, 227);
            label3.Name = "label3";
            label3.Size = new Size(108, 32);
            label3.TabIndex = 5;
            label3.Text = "Size (m²)\t";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.WhiteSmoke;
            label4.Location = new Point(205, 451);
            label4.Name = "label4";
            label4.Size = new Size(133, 32);
            label4.TabIndex = 6;
            label4.Text = "Image Path\t";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.WhiteSmoke;
            label5.Location = new Point(205, 395);
            label5.Name = "label5";
            label5.Size = new Size(113, 32);
            label5.TabIndex = 7;
            label5.Text = "Year Built\t";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.WhiteSmoke;
            label6.Location = new Point(205, 339);
            label6.Name = "label6";
            label6.Size = new Size(129, 32);
            label6.TabIndex = 8;
            label6.Text = "Bathrooms";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.WhiteSmoke;
            label7.Location = new Point(205, 283);
            label7.Name = "label7";
            label7.Size = new Size(122, 32);
            label7.TabIndex = 9;
            label7.Text = "Bedrooms";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBoxLocation
            // 
            textBoxLocation.BackColor = Color.FromArgb(40, 40, 40);
            textBoxLocation.BorderStyle = BorderStyle.FixedSingle;
            textBoxLocation.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxLocation.ForeColor = Color.White;
            textBoxLocation.Location = new Point(358, 113);
            textBoxLocation.Name = "textBoxLocation";
            textBoxLocation.PlaceholderText = "Beirut, Lebanon";
            textBoxLocation.Size = new Size(432, 39);
            textBoxLocation.TabIndex = 10;
            // 
            // textBoxSize
            // 
            textBoxSize.BackColor = Color.FromArgb(40, 40, 40);
            textBoxSize.BorderStyle = BorderStyle.FixedSingle;
            textBoxSize.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxSize.ForeColor = Color.White;
            textBoxSize.Location = new Point(358, 225);
            textBoxSize.Name = "textBoxSize";
            textBoxSize.PlaceholderText = "95.5";
            textBoxSize.Size = new Size(432, 39);
            textBoxSize.TabIndex = 11;
            // 
            // textBoxPrice
            // 
            textBoxPrice.BackColor = Color.FromArgb(40, 40, 40);
            textBoxPrice.BorderStyle = BorderStyle.FixedSingle;
            textBoxPrice.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPrice.ForeColor = Color.White;
            textBoxPrice.Location = new Point(358, 169);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.PlaceholderText = "120000";
            textBoxPrice.Size = new Size(432, 39);
            textBoxPrice.TabIndex = 12;
            // 
            // textBoxBedrooms
            // 
            textBoxBedrooms.BackColor = Color.FromArgb(40, 40, 40);
            textBoxBedrooms.BorderStyle = BorderStyle.FixedSingle;
            textBoxBedrooms.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxBedrooms.ForeColor = Color.White;
            textBoxBedrooms.Location = new Point(358, 276);
            textBoxBedrooms.Name = "textBoxBedrooms";
            textBoxBedrooms.PlaceholderText = "3";
            textBoxBedrooms.Size = new Size(432, 39);
            textBoxBedrooms.TabIndex = 13;
            // 
            // textBoxYearBuilt
            // 
            textBoxYearBuilt.BackColor = Color.FromArgb(40, 40, 40);
            textBoxYearBuilt.BorderStyle = BorderStyle.FixedSingle;
            textBoxYearBuilt.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxYearBuilt.ForeColor = Color.White;
            textBoxYearBuilt.Location = new Point(358, 393);
            textBoxYearBuilt.Name = "textBoxYearBuilt";
            textBoxYearBuilt.PlaceholderText = "2005";
            textBoxYearBuilt.Size = new Size(432, 39);
            textBoxYearBuilt.TabIndex = 14;
            textBoxYearBuilt.TextChanged += textBoxYearBuilt_TextChanged;
            // 
            // textBoxBathrooms
            // 
            textBoxBathrooms.BackColor = Color.FromArgb(40, 40, 40);
            textBoxBathrooms.BorderStyle = BorderStyle.FixedSingle;
            textBoxBathrooms.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxBathrooms.ForeColor = Color.White;
            textBoxBathrooms.Location = new Point(358, 337);
            textBoxBathrooms.Name = "textBoxBathrooms";
            textBoxBathrooms.PlaceholderText = "2";
            textBoxBathrooms.Size = new Size(432, 39);
            textBoxBathrooms.TabIndex = 15;
            // 
            // textBoxImage
            // 
            textBoxImage.BackColor = Color.FromArgb(40, 40, 40);
            textBoxImage.BorderStyle = BorderStyle.FixedSingle;
            textBoxImage.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxImage.ForeColor = Color.White;
            textBoxImage.Location = new Point(358, 449);
            textBoxImage.Multiline = true;
            textBoxImage.Name = "textBoxImage";
            textBoxImage.ReadOnly = true;
            textBoxImage.Size = new Size(432, 39);
            textBoxImage.TabIndex = 16;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.WhiteSmoke;
            label8.Location = new Point(205, 507);
            label8.Name = "label8";
            label8.Size = new Size(154, 32);
            label8.TabIndex = 17;
            label8.Text = "Listing Status\t";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // comboBoxStatus
            // 
            comboBoxStatus.BackColor = Color.FromArgb(40, 40, 40);
            comboBoxStatus.Cursor = Cursors.Hand;
            comboBoxStatus.FlatStyle = FlatStyle.Flat;
            comboBoxStatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxStatus.ForeColor = Color.White;
            comboBoxStatus.FormattingEnabled = true;
            comboBoxStatus.Location = new Point(365, 507);
            comboBoxStatus.Name = "comboBoxStatus";
            comboBoxStatus.Size = new Size(425, 40);
            comboBoxStatus.TabIndex = 18;
            comboBoxStatus.SelectedIndexChanged += comboBoxStatus_SelectedIndexChanged;
            // 
            // pictureBoxPreview
            // 
            pictureBoxPreview.BackColor = Color.FromArgb(40, 40, 40);
            pictureBoxPreview.Location = new Point(365, 553);
            pictureBoxPreview.Name = "pictureBoxPreview";
            pictureBoxPreview.Size = new Size(240, 141);
            pictureBoxPreview.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxPreview.TabIndex = 19;
            pictureBoxPreview.TabStop = false;
            // 
            // buttonBrowse
            // 
            buttonBrowse.BackColor = Color.FromArgb(40, 40, 40);
            buttonBrowse.Cursor = Cursors.Hand;
            buttonBrowse.FlatAppearance.BorderColor = Color.Gray;
            buttonBrowse.FlatStyle = FlatStyle.Flat;
            buttonBrowse.Font = new Font("Segoe UI Light", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonBrowse.ForeColor = Color.White;
            buttonBrowse.Location = new Point(603, 449);
            buttonBrowse.Name = "buttonBrowse";
            buttonBrowse.Size = new Size(187, 39);
            buttonBrowse.TabIndex = 20;
            buttonBrowse.Text = "Browse";
            buttonBrowse.UseVisualStyleBackColor = false;
            buttonBrowse.Click += buttonBrowse_Click;
            // 
            // buttonSave
            // 
            buttonSave.BackColor = Color.FromArgb(40, 40, 40);
            buttonSave.Cursor = Cursors.Hand;
            buttonSave.FlatAppearance.BorderColor = Color.Gray;
            buttonSave.FlatStyle = FlatStyle.Flat;
            buttonSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSave.ForeColor = Color.White;
            buttonSave.Location = new Point(611, 649);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(179, 45);
            buttonSave.TabIndex = 21;
            buttonSave.Text = "Save Property\t";
            buttonSave.UseVisualStyleBackColor = false;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonUploadDocs
            // 
            buttonUploadDocs.BackColor = Color.FromArgb(40, 40, 40);
            buttonUploadDocs.Cursor = Cursors.Hand;
            buttonUploadDocs.FlatAppearance.BorderColor = Color.Gray;
            buttonUploadDocs.FlatStyle = FlatStyle.Flat;
            buttonUploadDocs.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonUploadDocs.ForeColor = Color.White;
            buttonUploadDocs.Location = new Point(611, 555);
            buttonUploadDocs.Name = "buttonUploadDocs";
            buttonUploadDocs.Size = new Size(179, 88);
            buttonUploadDocs.TabIndex = 23;
            buttonUploadDocs.Text = "Upload \r\nLegal Docs";
            buttonUploadDocs.UseVisualStyleBackColor = false;
            buttonUploadDocs.Click += buttonUploadDocs_Click;
            // 
            // backButton
            // 
            backButton.BackColor = Color.FromArgb(40, 40, 40);
            backButton.Cursor = Cursors.Hand;
            backButton.FlatAppearance.BorderColor = Color.Gray;
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            backButton.ForeColor = Color.White;
            backButton.Location = new Point(12, 667);
            backButton.Name = "backButton";
            backButton.Size = new Size(135, 65);
            backButton.TabIndex = 24;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = false;
            backButton.Click += backButton_Click;
            // 
            // AddPropertyForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1178, 744);
            Controls.Add(backButton);
            Controls.Add(buttonUploadDocs);
            Controls.Add(buttonSave);
            Controls.Add(buttonBrowse);
            Controls.Add(pictureBoxPreview);
            Controls.Add(comboBoxStatus);
            Controls.Add(label8);
            Controls.Add(textBoxImage);
            Controls.Add(textBoxBathrooms);
            Controls.Add(textBoxYearBuilt);
            Controls.Add(textBoxBedrooms);
            Controls.Add(textBoxPrice);
            Controls.Add(textBoxSize);
            Controls.Add(textBoxLocation);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(labelSignUp);
            Name = "AddPropertyForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Property";
            Load += AddPropertyForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelSignUp;
        private Label label2;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox textBoxLocation;
        private TextBox textBoxSize;
        private TextBox textBoxPrice;
        private TextBox textBoxBedrooms;
        private TextBox textBoxYearBuilt;
        private TextBox textBoxBathrooms;
        private TextBox textBoxImage;
        private Label label8;
        private ComboBox comboBoxStatus;
        private PictureBox pictureBoxPreview;
        private Button buttonBrowse;
        private Button buttonSave;
        private Button buttonUploadDocs;
        private Button backButton;
    }
}