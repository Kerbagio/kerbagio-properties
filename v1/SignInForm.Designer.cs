namespace AnthonyKerbageProject
{
    partial class SignInForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SignInForm));
            labelSignIn = new Label();
            textBoxUsername = new TextBox();
            textBoxPassword = new TextBox();
            SignInButton2 = new Button();
            HomeButton = new Button();
            checkBox = new CheckBox();
            buttonFaceLogin = new Button();
            SuspendLayout();
            // 
            // labelSignIn
            // 
            labelSignIn.AutoSize = true;
            labelSignIn.BackColor = Color.Transparent;
            labelSignIn.Font = new Font("Segoe UI Black", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSignIn.ForeColor = Color.White;
            labelSignIn.Location = new Point(350, 157);
            labelSignIn.Name = "labelSignIn";
            labelSignIn.Size = new Size(479, 192);
            labelSignIn.TabIndex = 2;
            labelSignIn.Text = " KERBAGIO \r\nPROPERTIES";
            labelSignIn.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBoxUsername
            // 
            textBoxUsername.BackColor = Color.FromArgb(40, 40, 40);
            textBoxUsername.BorderStyle = BorderStyle.FixedSingle;
            textBoxUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxUsername.ForeColor = Color.White;
            textBoxUsername.Location = new Point(373, 379);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.PlaceholderText = "Username";
            textBoxUsername.Size = new Size(432, 39);
            textBoxUsername.TabIndex = 3;
            textBoxUsername.TextChanged += textBoxUsername_TextChanged;
            // 
            // textBoxPassword
            // 
            textBoxPassword.BackColor = Color.FromArgb(40, 40, 40);
            textBoxPassword.BorderStyle = BorderStyle.FixedSingle;
            textBoxPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPassword.ForeColor = Color.White;
            textBoxPassword.Location = new Point(373, 434);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PlaceholderText = "Password";
            textBoxPassword.Size = new Size(432, 39);
            textBoxPassword.TabIndex = 4;
            textBoxPassword.UseSystemPasswordChar = true;
            // 
            // SignInButton2
            // 
            SignInButton2.BackColor = Color.FromArgb(40, 40, 40);
            SignInButton2.Cursor = Cursors.Hand;
            SignInButton2.FlatAppearance.BorderColor = Color.Gray;
            SignInButton2.FlatStyle = FlatStyle.Flat;
            SignInButton2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SignInButton2.ForeColor = Color.White;
            SignInButton2.Location = new Point(618, 495);
            SignInButton2.Name = "SignInButton2";
            SignInButton2.Size = new Size(187, 45);
            SignInButton2.TabIndex = 6;
            SignInButton2.Text = "Sign In";
            SignInButton2.UseVisualStyleBackColor = false;
            SignInButton2.Click += SignInButton2_Click;
            // 
            // HomeButton
            // 
            HomeButton.BackColor = Color.FromArgb(40, 40, 40);
            HomeButton.Cursor = Cursors.Hand;
            HomeButton.FlatAppearance.BorderColor = Color.Gray;
            HomeButton.FlatStyle = FlatStyle.Flat;
            HomeButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            HomeButton.ForeColor = Color.White;
            HomeButton.Location = new Point(373, 495);
            HomeButton.Name = "HomeButton";
            HomeButton.Size = new Size(185, 45);
            HomeButton.TabIndex = 7;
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
            checkBox.Location = new Point(812, 445);
            checkBox.Name = "checkBox";
            checkBox.Size = new Size(17, 21);
            checkBox.TabIndex = 8;
            checkBox.UseVisualStyleBackColor = false;
            checkBox.CheckedChanged += checkBox_CheckedChanged;
            // 
            // buttonFaceLogin
            // 
            buttonFaceLogin.BackColor = Color.FromArgb(40, 40, 40);
            buttonFaceLogin.Cursor = Cursors.Hand;
            buttonFaceLogin.FlatAppearance.BorderColor = Color.Gray;
            buttonFaceLogin.FlatStyle = FlatStyle.Flat;
            buttonFaceLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonFaceLogin.ForeColor = Color.White;
            buttonFaceLogin.Location = new Point(618, 568);
            buttonFaceLogin.Name = "buttonFaceLogin";
            buttonFaceLogin.Size = new Size(187, 82);
            buttonFaceLogin.TabIndex = 9;
            buttonFaceLogin.Text = "Sign In with Face ID";
            buttonFaceLogin.UseVisualStyleBackColor = false;
            buttonFaceLogin.Click += buttonFaceLogin_Click;
            // 
            // SignInForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1178, 744);
            Controls.Add(buttonFaceLogin);
            Controls.Add(checkBox);
            Controls.Add(HomeButton);
            Controls.Add(SignInButton2);
            Controls.Add(textBoxPassword);
            Controls.Add(textBoxUsername);
            Controls.Add(labelSignIn);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "SignInForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sign In";
            Load += SignInForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelSignIn;
        private TextBox textBoxUsername;
        private TextBox textBoxPassword;
        private Button SignInButton2;
        private Button HomeButton;
        private CheckBox checkBox;
        private Button buttonFaceLogin;
    }
}