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
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();


        }

        private void buttonAddProperty_Click(object sender, EventArgs e)
        {
            AddPropertyForm addForm = new AddPropertyForm();
            addForm.ShowDialog();

        }

        private void buttonViewProperties_Click(object sender, EventArgs e)
        {
            PropertyListForm listForm = new PropertyListForm();
            listForm.ShowDialog();

        }



        private void buttonGenerateReport_Click(object sender, EventArgs e)
        {
            string path = ReportGenerator.GenerateCsvReport();
            MessageBox.Show("Report saved to:\n" + path, "CSV Report Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonManageListings_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox(
        "Enter admin password to access listings:", "Admin Login");

            if (input == AdminAuth.AdminPassword)
            {
                new ManageListingsForm().ShowDialog();
            }
            else
            {
                MessageBox.Show("Incorrect password. Access denied.");
            }
        }

        private void btnMortgageCalculator_Click(object sender, EventArgs e)
        {
            MortgageCalculatorForm calculator = new MortgageCalculatorForm();
            calculator.ShowDialog();
        }

        private void buttonSetupFaceId_Click(object sender, EventArgs e)
        {
            string userId = Session.CurrentOwnerId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                MessageBox.Show("You must be logged in first.");
                return;
            }

            string? savedPath = FaceIdManager.CaptureAndSaveFace(userId);
            if (savedPath != null)
            {
                pictureBoxPreview.Image = Image.FromFile(savedPath);
                MessageBox.Show("Face ID setup completed.");
            }
        }

        private void buttonDeleteFaceId_Click(object sender, EventArgs e)
        {
            string userId = Session.CurrentOwnerId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                MessageBox.Show("You must be logged in.");
                return;
            }

            string filePath = Path.Combine("FaceData", userId + ".jpg");

            if (!File.Exists(filePath))
            {
                MessageBox.Show("No Face ID data found.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete your Face ID?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                File.Delete(filePath);
                pictureBoxPreview.Image = null;
                MessageBox.Show("Face ID deleted.");
            }
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {

        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonQuit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
