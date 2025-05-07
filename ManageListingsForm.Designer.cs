namespace AnthonyKerbageProject
{
    partial class ManageListingsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageListingsForm));
            labelSignIn = new Label();
            label1 = new Label();
            listView1 = new ListView();
            buttonApprove = new Button();
            buttonEdit = new Button();
            buttonDelete = new Button();
            buttonMarkAsSold = new Button();
            buttonViewDocs = new Button();
            backButton = new Button();
            SuspendLayout();
            // 
            // labelSignIn
            // 
            labelSignIn.AutoSize = true;
            labelSignIn.BackColor = Color.Transparent;
            labelSignIn.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSignIn.ForeColor = Color.White;
            labelSignIn.Location = new Point(446, 37);
            labelSignIn.Name = "labelSignIn";
            labelSignIn.Size = new Size(305, 130);
            labelSignIn.TabIndex = 3;
            labelSignIn.Text = " KERBAGIO \r\nPROPERTIES";
            labelSignIn.TextAlign = ContentAlignment.MiddleCenter;
            labelSignIn.Click += labelSignIn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.IndianRed;
            label1.Location = new Point(539, 22);
            label1.Name = "label1";
            label1.Size = new Size(99, 32);
            label1.TabIndex = 4;
            label1.Text = "ADMIN";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // listView1
            // 
            listView1.BackColor = Color.FromArgb(40, 40, 40);
            listView1.BorderStyle = BorderStyle.FixedSingle;
            listView1.ForeColor = Color.Gainsboro;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(12, 170);
            listView1.Name = "listView1";
            listView1.Size = new Size(891, 474);
            listView1.TabIndex = 5;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // buttonApprove
            // 
            buttonApprove.BackColor = Color.FromArgb(40, 40, 40);
            buttonApprove.Cursor = Cursors.Hand;
            buttonApprove.FlatAppearance.BorderColor = Color.Gray;
            buttonApprove.FlatStyle = FlatStyle.Flat;
            buttonApprove.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonApprove.ForeColor = Color.White;
            buttonApprove.Location = new Point(771, 659);
            buttonApprove.Name = "buttonApprove";
            buttonApprove.Size = new Size(132, 45);
            buttonApprove.TabIndex = 10;
            buttonApprove.Text = "Approve";
            buttonApprove.UseVisualStyleBackColor = false;
            buttonApprove.Click += buttonApprove_Click;
            // 
            // buttonEdit
            // 
            buttonEdit.BackColor = Color.FromArgb(40, 40, 40);
            buttonEdit.Cursor = Cursors.Hand;
            buttonEdit.FlatAppearance.BorderColor = Color.Gray;
            buttonEdit.FlatStyle = FlatStyle.Flat;
            buttonEdit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonEdit.ForeColor = Color.White;
            buttonEdit.Location = new Point(633, 659);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(132, 45);
            buttonEdit.TabIndex = 11;
            buttonEdit.Text = "Edit";
            buttonEdit.UseVisualStyleBackColor = false;
            buttonEdit.Click += buttonEdit_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.BackColor = Color.FromArgb(40, 40, 40);
            buttonDelete.Cursor = Cursors.Hand;
            buttonDelete.FlatAppearance.BorderColor = Color.Gray;
            buttonDelete.FlatStyle = FlatStyle.Flat;
            buttonDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDelete.ForeColor = Color.White;
            buttonDelete.Location = new Point(495, 659);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(132, 45);
            buttonDelete.TabIndex = 12;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = false;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonMarkAsSold
            // 
            buttonMarkAsSold.BackColor = Color.FromArgb(40, 40, 40);
            buttonMarkAsSold.Cursor = Cursors.Hand;
            buttonMarkAsSold.FlatAppearance.BorderColor = Color.Gray;
            buttonMarkAsSold.FlatStyle = FlatStyle.Flat;
            buttonMarkAsSold.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonMarkAsSold.ForeColor = Color.White;
            buttonMarkAsSold.Location = new Point(909, 458);
            buttonMarkAsSold.Name = "buttonMarkAsSold";
            buttonMarkAsSold.Size = new Size(126, 70);
            buttonMarkAsSold.TabIndex = 24;
            buttonMarkAsSold.Text = "Mark as \r\nSold";
            buttonMarkAsSold.UseVisualStyleBackColor = false;
            buttonMarkAsSold.Click += buttonMarkAsSold_Click;
            // 
            // buttonViewDocs
            // 
            buttonViewDocs.BackColor = Color.FromArgb(40, 40, 40);
            buttonViewDocs.Cursor = Cursors.Hand;
            buttonViewDocs.FlatAppearance.BorderColor = Color.Gray;
            buttonViewDocs.FlatStyle = FlatStyle.Flat;
            buttonViewDocs.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonViewDocs.ForeColor = Color.White;
            buttonViewDocs.Location = new Point(909, 375);
            buttonViewDocs.Name = "buttonViewDocs";
            buttonViewDocs.Size = new Size(126, 77);
            buttonViewDocs.TabIndex = 25;
            buttonViewDocs.Text = "View Legal\r\nDocs";
            buttonViewDocs.UseVisualStyleBackColor = false;
            buttonViewDocs.Click += buttonViewDocs_Click;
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
            backButton.TabIndex = 26;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = false;
            backButton.Click += backButton_Click;
            // 
            // ManageListingsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1178, 744);
            Controls.Add(backButton);
            Controls.Add(buttonViewDocs);
            Controls.Add(buttonMarkAsSold);
            Controls.Add(buttonDelete);
            Controls.Add(buttonEdit);
            Controls.Add(buttonApprove);
            Controls.Add(listView1);
            Controls.Add(label1);
            Controls.Add(labelSignIn);
            Name = "ManageListingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manage Listings";
            Load += ManageListingsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelSignIn;
        private Label label1;
        private ListView listView1;
        private Button buttonApprove;
        private Button buttonEdit;
        private Button buttonDelete;
        private Button buttonMarkAsSold;
        private Button buttonViewDocs;
        private Button backButton;
    }
}