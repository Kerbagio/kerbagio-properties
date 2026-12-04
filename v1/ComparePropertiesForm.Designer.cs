namespace AnthonyKerbageProject
{
    partial class ComparePropertiesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ComparePropertiesForm));
            tableLayoutPanel1 = new TableLayoutPanel();
            backButton = new Button();
            labelSignUp = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AutoScroll = true;
            tableLayoutPanel1.BackColor = Color.FromArgb(40, 40, 40);
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ForeColor = SystemColors.ControlDark;
            tableLayoutPanel1.Location = new Point(181, 256);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(817, 233);
            tableLayoutPanel1.TabIndex = 0;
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
            backButton.TabIndex = 25;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = false;
            backButton.Click += backButton_Click;
            // 
            // labelSignUp
            // 
            labelSignUp.AutoSize = true;
            labelSignUp.BackColor = Color.Transparent;
            labelSignUp.Font = new Font("Segoe UI Black", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSignUp.ForeColor = Color.White;
            labelSignUp.Location = new Point(204, 90);
            labelSignUp.Name = "labelSignUp";
            labelSignUp.Size = new Size(688, 96);
            labelSignUp.TabIndex = 26;
            labelSignUp.Text = "Compare Property";
            labelSignUp.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe Print", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(886, 127);
            label4.Name = "label4";
            label4.Size = new Size(88, 56);
            label4.TabIndex = 34;
            label4.Text = "⚖️ ";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ComparePropertiesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1178, 744);
            Controls.Add(label4);
            Controls.Add(labelSignUp);
            Controls.Add(backButton);
            Controls.Add(tableLayoutPanel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ComparePropertiesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Compare Properties";
            Load += ComparePropertiesForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Button backButton;
        private Label labelSignUp;
        private Label label4;
    }
}