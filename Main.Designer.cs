namespace AnthonyKerbageProject
{
    partial class Main
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            label1 = new Label();
            label2 = new Label();
            SignInButton = new Button();
            SignUpButton = new Button();
            QuitButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Black", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(350, 157);
            label1.Name = "label1";
            label1.Size = new Size(479, 192);
            label1.TabIndex = 0;
            label1.Text = " KERBAGIO \r\nPROPERTIES";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.WhiteSmoke;
            label2.Location = new Point(272, 356);
            label2.Name = "label2";
            label2.Size = new Size(635, 32);
            label2.TabIndex = 1;
            label2.Text = "Powered by Anthony Kerbage — Real Estate You Can Trust";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SignInButton
            // 
            SignInButton.BackColor = Color.FromArgb(40, 40, 40);
            SignInButton.Cursor = Cursors.Hand;
            SignInButton.FlatAppearance.BorderColor = Color.Gray;
            SignInButton.FlatStyle = FlatStyle.Flat;
            SignInButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SignInButton.ForeColor = Color.White;
            SignInButton.Location = new Point(529, 491);
            SignInButton.Name = "SignInButton";
            SignInButton.Size = new Size(120, 45);
            SignInButton.TabIndex = 2;
            SignInButton.Text = "Sign In";
            SignInButton.UseVisualStyleBackColor = false;
            SignInButton.Click += SignInButton_Click;
            // 
            // SignUpButton
            // 
            SignUpButton.BackColor = Color.FromArgb(40, 40, 40);
            SignUpButton.Cursor = Cursors.Hand;
            SignUpButton.FlatAppearance.BorderColor = Color.Gray;
            SignUpButton.FlatStyle = FlatStyle.Flat;
            SignUpButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SignUpButton.ForeColor = Color.White;
            SignUpButton.Location = new Point(529, 425);
            SignUpButton.Name = "SignUpButton";
            SignUpButton.Size = new Size(120, 45);
            SignUpButton.TabIndex = 3;
            SignUpButton.Text = "Sign Up";
            SignUpButton.UseVisualStyleBackColor = false;
            SignUpButton.Click += SignUpButton_Click;
            // 
            // QuitButton
            // 
            QuitButton.BackColor = Color.FromArgb(40, 40, 40);
            QuitButton.Cursor = Cursors.Hand;
            QuitButton.FlatAppearance.BorderColor = Color.Gray;
            QuitButton.FlatStyle = FlatStyle.Flat;
            QuitButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            QuitButton.ForeColor = Color.White;
            QuitButton.Location = new Point(529, 557);
            QuitButton.Name = "QuitButton";
            QuitButton.Size = new Size(120, 45);
            QuitButton.TabIndex = 4;
            QuitButton.Text = "Quit";
            QuitButton.UseVisualStyleBackColor = false;
            QuitButton.Click += QuitButton_Click;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1178, 744);
            Controls.Add(QuitButton);
            Controls.Add(SignUpButton);
            Controls.Add(SignInButton);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KERBAGIO PROPERTIES";
            Load += Main_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button SignInButton;
        private Button SignUpButton;
        private Button QuitButton;
    }
}
