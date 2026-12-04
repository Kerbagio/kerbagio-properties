using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;

namespace AnthonyKerbageProject
{
    public partial class SignInForm : Form
    {
        public SignInForm()
        {
            InitializeComponent();
            

        }

        private void SignInForm_Load(object sender, EventArgs e)
        {

        }

        private void textBoxUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void SignInButton2_Click(object sender, EventArgs e)
        {
            string username = textBoxUsername.Text;
            string password = textBoxPassword.Text;

            int result = User.SignIn(username, password);
            if (result != -1)
            {
                Session.CurrentOwnerId = username;
                MessageBox.Show("Login successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HomeForm home = new HomeForm();
                home.Show();

            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HomeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkBox_CheckedChanged(object sender, EventArgs e)
        {
            textBoxPassword.UseSystemPasswordChar = !checkBox.Checked;
        }

        private void buttonFaceLogin_Click(object sender, EventArgs e)
        {
            string? userId = FaceIdManager.TryLoginWithFace();
            if (userId != null)
            {
                Session.CurrentOwnerId = userId;
                MessageBox.Show("Face ID login successful!");
                new HomeForm().Show();
            }
            else
            {
                MessageBox.Show("Face not recognized.");
            }
        }
    }
}
