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
    public partial class PropertyListForm : Form
    {
        private List<Property> comparisonList = new List<Property>();
        private const string CsvFile = "properties.csv";
        private List<string> currentImages = new List<string>();
        private int currentImageIndex = 0;
        private bool isSwitchingImage = false;
        public PropertyListForm()
        {
            InitializeComponent();
            chkFavoritesOnly.CheckedChanged += (s, e) => LoadProperties();
            
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            comboBoxStatus.Items.Clear();
            comboBoxStatus.Items.AddRange(Enum.GetNames(typeof(ListingStatus)));
            comboBoxStatus.SelectedIndex = -1;


            listView1.Columns.Add("Location", 120);
            listView1.Columns.Add("Price", 120);
            listView1.Columns.Add("Size (m²)", 110);
            listView1.Columns.Add("Bedrooms", 100);
            listView1.Columns.Add("Bathrooms", 100);
            listView1.Columns.Add("Year Built", 100);
            listView1.Columns.Add("Status", 130);

            LoadProperties();
        }
        private void LoadProperties()
        {
            listView1.Items.Clear();



            if (!File.Exists(CsvFile)) return;

            var favoriteIds = FavoritesManager.LoadFavorites();

            foreach (var line in File.ReadAllLines(CsvFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var p = Property.FromCSV(line);

                if (chkFavoritesOnly.Checked && !favoriteIds.Contains(p.Id))
                    continue;


                if (!string.IsNullOrWhiteSpace(textBoxLocation.Text) && !p.Location.ToLower().Contains(textBoxLocation.Text.ToLower()))
                    continue;

                if (decimal.TryParse(textBoxMinPrice.Text, out var minPrice) && p.Price < minPrice)
                    continue;
                if (decimal.TryParse(textBoxMaxPrice.Text, out var maxPrice) && p.Price > maxPrice)
                    continue;

                if (int.TryParse(textBoxMinBeds.Text, out var minBeds) && p.Bedrooms < minBeds)
                    continue;
                if (int.TryParse(textBoxMaxBeds.Text, out var maxBeds) && p.Bedrooms > maxBeds)
                    continue;

                if (int.TryParse(textBoxMinBaths.Text, out var minBaths) && p.Bathrooms < minBaths)
                    continue;
                if (int.TryParse(textBoxMaxBaths.Text, out var maxBaths) && p.Bathrooms > maxBaths)
                    continue;

                if (int.TryParse(textBoxMinYear.Text, out var minYear) && p.YearBuilt < minYear)
                    continue;
                if (int.TryParse(textBoxMaxYear.Text, out var maxYear) && p.YearBuilt > maxYear)
                    continue;

                if (comboBoxStatus.SelectedIndex != -1 &&
                    p.Status.ToString() != comboBoxStatus.SelectedItem.ToString())
                    continue;


                string displayLocation = p.Location;
                if (FavoritesManager.IsFavorite(p.Id))
                {
                    displayLocation = "❤️" + displayLocation;
                }

                var item = new ListViewItem(displayLocation);


                item.SubItems.Add(p.Price.ToString("C"));
                item.SubItems.Add(p.SizeInSquareMeters.ToString());
                item.SubItems.Add(p.Bedrooms.ToString());
                item.SubItems.Add(p.Bathrooms.ToString());
                item.SubItems.Add(p.YearBuilt.ToString());
                item.SubItems.Add(p.Status.ToString());





                item.Tag = p.Id;
                item.SubItems.Add(string.Join(";", p.ImagePaths));


                listView1.Items.Add(item);
            }
        }
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {


            if (isSwitchingImage) return;

            if (listView1.SelectedItems.Count == 0)
            {
                pictureBoxPreview.Image = null;
                currentImages.Clear();
                return;
            }

            var selectedItem = listView1.SelectedItems[0];

            string? id = selectedItem.Tag.ToString();
            var line = File.ReadAllLines(CsvFile).FirstOrDefault(l => l.StartsWith(id + ","));
            if (!string.IsNullOrEmpty(line))
            {
                var p = Property.FromCSV(line);
                currentImages = p.ImagePaths.Where(File.Exists).ToList();
            }
            else
            {
                currentImages.Clear();
            }

            currentImageIndex = 0;
            ShowCurrentImage();

        }
        private void ShowCurrentImage()
        {
            if (currentImages.Count == 0)
            {
                pictureBoxPreview.Image = null;
                return;
            }

            string path = currentImages[currentImageIndex];
            if (File.Exists(path))
            {
                pictureBoxPreview.Image = Image.FromFile(path);
            }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PropertyListForm_Load(object sender, EventArgs e)
        {

        }

        private void buttonNextImage_Click(object sender, EventArgs e)
        {
            if (currentImages.Count == 0) return;


            isSwitchingImage = true;
            currentImageIndex = (currentImageIndex + 1) % currentImages.Count;
            ShowCurrentImage();
            isSwitchingImage = false;
        }

        private void buttonPrevImage_Click(object sender, EventArgs e)
        {
            if (currentImages.Count == 0) return;

            isSwitchingImage = true;
            currentImageIndex = (currentImageIndex - 1 + currentImages.Count) % currentImages.Count;
            ShowCurrentImage();
            isSwitchingImage = false;
        }

        private void pictureBoxPreview_Click(object sender, EventArgs e)
        {

        }



        private void buttonSearch_Click(object sender, EventArgs e)
        {
            LoadProperties();
        }

        private void buttonClearFilters_Click(object sender, EventArgs e)
        {
            textBoxLocation.Clear();
            textBoxMinPrice.Clear();
            textBoxMaxPrice.Clear();
            textBoxMinBeds.Clear();
            textBoxMaxBeds.Clear();
            textBoxMinBaths.Clear();
            textBoxMaxBaths.Clear();
            textBoxMinYear.Clear();
            textBoxMaxYear.Clear();
            comboBoxStatus.SelectedIndex = -1;
            LoadProperties();
        }

        private void buttonContactOwner_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a property to contact the owner.");
                return;
            }

            string? propertyId = listView1.SelectedItems[0].Tag.ToString();
            if (string.IsNullOrEmpty(propertyId))
            {
                MessageBox.Show("Invalid property data.");
                return;
            }

            InquiryForm inquiryForm = new InquiryForm(propertyId);
            inquiryForm.ShowDialog();
        }

        private void buttonFavorite_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a property.");
                return;
            }
            var selectedItem = listView1.SelectedItems[0];
            if (!selectedItem.Text.StartsWith("❤️"))
            {
                selectedItem.Text = "❤️" + selectedItem.Text;
            }
            string propertyId = listView1.SelectedItems[0].Tag.ToString();
            FavoritesManager.AddFavorite(propertyId);
            MessageBox.Show("Added to favorites.");
        }

        private void buttonRemoveFavorite_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a property to remove from favorites.");
                return;
            }

            string propertyId = listView1.SelectedItems[0].Tag.ToString();

            FavoritesManager.RemoveFavorite(propertyId);
            MessageBox.Show("Property removed from favorites.");

            LoadProperties();
        }

        private void buttonAddToCompare_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a property to add.");
                return;
            }

            if (comparisonList.Count >= 3)
            {
                MessageBox.Show("You can compare up to 3 properties only.");
                return;
            }

            string selectedId = listView1.SelectedItems[0].Tag.ToString();
            var line = File.ReadAllLines("properties.csv").FirstOrDefault(l => l.StartsWith(selectedId + ","));
            if (line == null) return;

            var property = Property.FromCSV(line);

            if (!comparisonList.Any(p => p.Id == property.Id))
            {
                comparisonList.Add(property);
                MessageBox.Show("Property added to comparison.");
            }
            else
            {
                MessageBox.Show("Property already in comparison.");
            }
        }

        private void buttonShowComparison_Click(object sender, EventArgs e)
        {
            if (comparisonList.Count < 2)
            {
                MessageBox.Show("Add at least two properties to compare.");
                return;
            }

            ComparePropertiesForm compareForm = new ComparePropertiesForm(comparisonList);
            compareForm.ShowDialog();
        }

        private void buttonClearCompare_Click(object sender, EventArgs e)
        {
            comparisonList.Clear();
            MessageBox.Show("Comparison list cleared.");
        }

        private void buttonRemoveCompare_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a property to remove.");
                return;
            }

            string selectedId = listView1.SelectedItems[0].Tag?.ToString();
            if (string.IsNullOrEmpty(selectedId)) return;

            var toRemove = comparisonList.FirstOrDefault(p => p.Id == selectedId);
            if (toRemove != null)
            {
                comparisonList.Remove(toRemove);
                MessageBox.Show("Property removed from comparison.");
            }
            else
            {
                MessageBox.Show("Property is not in the comparison list.");
            }
        }

        private void textBoxMinYear_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
