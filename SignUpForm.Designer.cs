namespace AnthonyKerbageProject
{
    partial class SignUpForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SignUpForm));
            labelSignUp = new Label();
            textBoxUsername = new TextBox();
            textBoxPassword = new TextBox();
            textBoxEmail = new TextBox();
            SignUpButton2 = new Button();
            HomeButton = new Button();
            checkBox = new CheckBox();
            SuspendLayout();
            // 
            // labelSignUp
            // 
            labelSignUp.AutoSize = true;
            labelSignUp.BackColor = Color.Transparent;
            labelSignUp.Font = new Font("Segoe UI Black", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSignUp.ForeColor = Color.White;
            labelSignUp.Location = new Point(350, 157);
            labelSignUp.Name = "labelSignUp";
            labelSignUp.Size = new Size(479, 192);
            labelSignUp.TabIndex = 1;
            labelSignUp.Text = " KERBAGIO \r\nPROPERTIES";
            labelSignUp.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBoxUsername
            // 
            textBoxUsername.BackColor = Color.FromArgb(40, 40, 40);
            textBoxUsername.BorderStyle = BorderStyle.FixedSingle;
            textBoxUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxUsername.ForeColor = Color.White;
            textBoxUsername.Location = new Point(373, 350);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.PlaceholderText = "Username";
            textBoxUsername.Size = new Size(432, 39);
            textBoxUsername.TabIndex = 2;
            textBoxUsername.TextChanged += textBoxUsername_TextChanged;
            // 
            // textBoxPassword
            // 
            textBoxPassword.BackColor = Color.FromArgb(40, 40, 40);
            textBoxPassword.BorderStyle = BorderStyle.FixedSingle;
            textBoxPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPassword.ForeColor = Color.White;
            textBoxPassword.Location = new Point(373, 408);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PlaceholderText = "Password";
            textBoxPassword.Size = new Size(432, 39);
            textBoxPassword.TabIndex = 3;
            textBoxPassword.UseSystemPasswordChar = true;
            // 
            // textBoxEmail
            // 
            textBoxEmail.BackColor = Color.FromArgb(40, 40, 40);
            textBoxEmail.BorderStyle = BorderStyle.FixedSingle;
            textBoxEmail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxEmail.ForeColor = Color.White;
            textBoxEmail.Location = new Point(373, 466);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.PlaceholderText = "Email Address";
            textBoxEmail.Size = new Size(432, 39);
            textBoxEmail.TabIndex = 4;
            // 
            // SignUpButton2
            // 
            SignUpButton2.BackColor = Color.FromArgb(40, 40, 40);
            SignUpButton2.Cursor = Cursors.Hand;
            SignUpButton2.FlatAppearance.BorderColor = Color.Gray;
            SignUpButton2.FlatStyle = FlatStyle.Flat;
            SignUpButton2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SignUpButton2.ForeColor = Color.White;
            SignUpButton2.Location = new Point(618, 541);
            SignUpButton2.Name = "SignUpButton2";
            SignUpButton2.Size = new Size(187, 45);
            SignUpButton2.TabIndex = 5;
            SignUpButton2.Text = "Sign Up";
            SignUpButton2.UseVisualStyleBackColor = false;
            SignUpButton2.Click += SignUpButton2_Click;
            // 
            // HomeButton
            // 
            HomeButton.BackColor = Color.FromArgb(40, 40, 40);
            HomeButton.Cursor = Cursors.Hand;
            HomeButton.FlatAppearance.BorderColor = Color.Gray;
            HomeButton.FlatStyle = FlatStyle.Flat;
            HomeButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            HomeButton.ForeColor = Color.White;
            HomeButton.Location = new Point(373, 541);
            HomeButton.Name = "HomeButton";
            HomeButton.Size = new Size(185, 45);
            HomeButton.TabIndex = 6;
            HomeButton.Text = "Home";
            HomeButton.UseVisualStyleBackColor = false;
            HomeButton.Click += HomeButton_Click;
            // 
            // checkBox
            // 
            checkBox.BackColor = Color.FromArgb(40, 40, 40);
            checkBox.Cursor = Cursors.Hand;
            checkBox.FlatStyle = FlatStyle.Popup;
            checkBox.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBox.ForeColor = Color.Gray;
            checkBox.Location = new Point(812, 419);
            checkBox.Name = "checkBox";
            checkBox.Size = new Size(17, 21);
            checkBox.TabIndex = 7;
            checkBox.UseVisualStyleBackColor = false;
            checkBox.CheckedChanged += checkBox_CheckedChanged;
            // 
            // SignUpForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1178, 744);
            Controls.Add(checkBox);
            Controls.Add(HomeButton);
            Controls.Add(SignUpButton2);
            Controls.Add(textBoxEmail);
            Controls.Add(textBoxPassword);
            Controls.Add(textBoxUsername);
            Controls.Add(labelSignUp);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "SignUpForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sign Up";
            Load += SignUpForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelSignUp;
        private TextBox textBoxUsername;
        private TextBox textBoxPassword;
        private TextBox textBoxEmail;
        private Button SignUpButton2;
        private Button HomeButton;
        private CheckBox checkBox;
    }
}