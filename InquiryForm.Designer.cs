namespace AnthonyKerbageProject
{
    partial class InquiryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InquiryForm));
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            textBoxEmail = new TextBox();
            textBoxName = new TextBox();
            labelSignUp = new Label();
            label2 = new Label();
            textBoxMessage = new TextBox();
            buttonSend = new Button();
            backButton = new Button();
            SuspendLayout();
            // 
            // textBoxEmail
            // 
            textBoxEmail.BackColor = Color.FromArgb(40, 40, 40);
            textBoxEmail.BorderStyle = BorderStyle.FixedSingle;
            textBoxEmail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxEmail.ForeColor = Color.White;
            textBoxEmail.Location = new Point(350, 367);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.PlaceholderText = "Your Email";
            textBoxEmail.Size = new Size(479, 39);
            textBoxEmail.TabIndex = 11;
            // 
            // textBoxName
            // 
            textBoxName.BackColor = Color.FromArgb(40, 40, 40);
            textBoxName.BorderStyle = BorderStyle.FixedSingle;
            textBoxName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxName.ForeColor = Color.White;
            textBoxName.Location = new Point(350, 306);
            textBoxName.Name = "textBoxName";
            textBoxName.PlaceholderText = "Your Name";
            textBoxName.Size = new Size(479, 39);
            textBoxName.TabIndex = 9;
            // 
            // labelSignUp
            // 
            labelSignUp.AutoSize = true;
            labelSignUp.BackColor = Color.Transparent;
            labelSignUp.Font = new Font("Segoe UI Black", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSignUp.ForeColor = Color.White;
            labelSignUp.Location = new Point(350, 47);
            labelSignUp.Name = "labelSignUp";
            labelSignUp.Size = new Size(479, 192);
            labelSignUp.TabIndex = 8;
            labelSignUp.Text = " KERBAGIO \r\nPROPERTIES";
            labelSignUp.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.WhiteSmoke;
            label2.Location = new Point(423, 255);
            label2.Name = "label2";
            label2.Size = new Size(333, 32);
            label2.TabIndex = 12;
            label2.Text = "— Real Estate Inquiry Form —";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBoxMessage
            // 
            textBoxMessage.BackColor = Color.FromArgb(40, 40, 40);
            textBoxMessage.BorderStyle = BorderStyle.FixedSingle;
            textBoxMessage.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMessage.ForeColor = Color.White;
            textBoxMessage.Location = new Point(350, 428);
            textBoxMessage.Multiline = true;
            textBoxMessage.Name = "textBoxMessage";
            textBoxMessage.PlaceholderText = "Your Message";
            textBoxMessage.Size = new Size(479, 194);
            textBoxMessage.TabIndex = 13;
            // 
            // buttonSend
            // 
            buttonSend.BackColor = Color.FromArgb(40, 40, 40);
            buttonSend.Cursor = Cursors.Hand;
            buttonSend.FlatAppearance.BorderColor = Color.Gray;
            buttonSend.FlatStyle = FlatStyle.Flat;
            buttonSend.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSend.ForeColor = Color.White;
            buttonSend.Location = new Point(646, 638);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(183, 45);
            buttonSend.TabIndex = 14;
            buttonSend.Text = "Send";
            buttonSend.UseVisualStyleBackColor = false;
            buttonSend.Click += buttonSend_Click;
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
            // InquiryForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1178, 744);
            Controls.Add(backButton);
            Controls.Add(buttonSend);
            Controls.Add(textBoxMessage);
            Controls.Add(label2);
            Controls.Add(textBoxEmail);
            Controls.Add(textBoxName);
            Controls.Add(labelSignUp);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "InquiryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inquiry";
            Load += InquiryForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private TextBox textBoxEmail;
        private TextBox textBoxName;
        private Label labelSignUp;
        private Label label2;
        private TextBox textBoxMessage;
        private Button buttonSend;
        private Button backButton;
    }
}