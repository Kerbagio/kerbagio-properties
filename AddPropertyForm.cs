using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AnthonyKerbageProject
{
    public partial class AddPropertyForm : Form
    {
        private List<string> uploadedDocs = new List<string>();

        private const string CsvFile = "properties.csv";
        public AddPropertyForm()
        {
            InitializeComponent();

            comboBoxStatus.DataSource = Enum.GetValues(typeof(ListingStatus));
        }

        private void AddPropertyForm_Load(object sender, EventArgs e)
        {

        }

        private void buttonBrowse_Click(object sender, EventArgs e)
        {

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";
            ofd.Multiselect = true;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                textBoxImage.Text = string.Join(";", ofd.FileNames);
                pictureBoxPreview.Image = Image.FromFile(ofd.FileNames[0]);
            }

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out Property? p))
                return;
            if (p == null)
                return;
            File.AppendAllText(CsvFile, p.ToCSV() + Environment.NewLine);
            MessageBox.Show("Property saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
        private bool ValidateInput(out Property? property)
        {
            property = null;

            if (string.IsNullOrWhiteSpace(textBoxLocation.Text))
                return ShowInvalid("Location is required.", textBoxLocation);

            if (!decimal.TryParse(textBoxPrice.Text, out decimal price) || price <= 0)
                return ShowInvalid("Enter a valid price greater than 0.", textBoxPrice);

            if (!double.TryParse(textBoxSize.Text, out double size) || size <= 0)
                return ShowInvalid("Enter a valid size greater than 0.", textBoxSize);

            if (!int.TryParse(textBoxBedrooms.Text, out int beds) || beds < 0)
                return ShowInvalid("Enter a valid number of bedrooms.", textBoxBedrooms);

            if (!int.TryParse(textBoxBathrooms.Text, out int baths) || baths < 0)
                return ShowInvalid("Enter a valid number of bathrooms.", textBoxBathrooms);

            if (!int.TryParse(textBoxYearBuilt.Text, out int yearBuilt) || yearBuilt < 1800 || yearBuilt > DateTime.Now.Year)
                return ShowInvalid("Enter a valid year built.", textBoxYearBuilt);

            if (comboBoxStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select a listing status.");
                return false;
            }

            property = new Property
            {
                Id = Guid.NewGuid().ToString(),
                Location = textBoxLocation.Text,
                Price = price,
                SizeInSquareMeters = size,
                Bedrooms = beds,
                Bathrooms = baths,
                ImagePaths = textBoxImage.Text.Split(';').Where(File.Exists).ToList(),
                Status = (ListingStatus)comboBoxStatus.SelectedItem,
                YearBuilt = yearBuilt,
                OwnerId = Session.CurrentOwnerId,
                DocumentPaths = uploadedDocs
            };

            return true;
        }

        private bool ShowInvalid(string message, Control control)
        {
            MessageBox.Show(message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            return false;
        }



        private void comboBoxStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void buttonUploadDocs_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Select Legal Documents",
                Filter = "PDF, DOCX, or Images|*.pdf;*.docx;*.jpg;*.png",
                Multiselect = true
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                uploadedDocs = ofd.FileNames.ToList();
                MessageBox.Show($"{uploadedDocs.Count} document(s) selected.");
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBoxYearBuilt_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
