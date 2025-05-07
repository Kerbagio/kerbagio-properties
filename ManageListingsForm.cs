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
    public partial class ManageListingsForm : Form
    {
        private const string PropertyFile = "properties.csv";
        public ManageListingsForm()
        {
            InitializeComponent();


            this.Load += ManageListingsForm_Load;
        }

        private void labelSignIn_Click(object sender, EventArgs e)
        {

        }

        private void ManageListingsForm_Load(object sender, EventArgs e)
        {
            listView1.Columns.Clear();
            listView1.View = View.Details;
            listView1.FullRowSelect = true;

            listView1.Columns.Add("Location", 120);
            listView1.Columns.Add("Price", 120);
            listView1.Columns.Add("Size (m²)", 110);
            listView1.Columns.Add("Bedrooms", 100);
            listView1.Columns.Add("Bathrooms", 100);
            listView1.Columns.Add("Year Built", 100);
            listView1.Columns.Add("Status", 130);

            LoadListings();
        }
        private void LoadListings()
        {
            listView1.Items.Clear();
            if (!File.Exists(PropertyFile)) return;

            foreach (var line in File.ReadAllLines(PropertyFile))
            {
                var parts = line.Split(',');
                if (parts.Length >= 10)
                {
                    var item = new ListViewItem(parts[1]);

                    if (decimal.TryParse(parts[2], out decimal price))
                        item.SubItems.Add(price.ToString("C"));
                    else
                        item.SubItems.Add(parts[2]);

                    item.SubItems.Add(parts[3]);
                    item.SubItems.Add(parts[4]);
                    item.SubItems.Add(parts[5]);
                    item.SubItems.Add(parts[8]);
                    item.SubItems.Add(parts[7]);

                    item.Tag = parts[0];
                    listView1.Items.Add(item);
                }
            }
        }

        private void buttonApprove_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a listing.");
                return;
            }

            object? tag = listView1.SelectedItems[0].Tag;
            if (tag == null)
            {
                MessageBox.Show("Selected listing has no valid ID.");
                return;
            }

            string? selectedId = tag.ToString();

            var lines = File.ReadAllLines(PropertyFile);
            for (int i = 0; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');
                if (parts[0] == selectedId)
                {
                    parts[7] = "Available";
                    lines[i] = string.Join(",", parts);
                    break;
                }
            }

            File.WriteAllLines(PropertyFile, lines);
            LoadListings();
            MessageBox.Show("Listing approved.");
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a listing.");
                return;
            }

            object? tag = listView1.SelectedItems[0].Tag;
            if (tag == null)
            {
                MessageBox.Show("Selected item has no ID.");
                return;
            }

            string? selectedId = tag.ToString();

            if (!File.Exists(PropertyFile))
            {
                MessageBox.Show("Property file not found.");
                return;
            }

            string? lineToEdit = File.ReadAllLines(PropertyFile)
                .FirstOrDefault(line => line.StartsWith(selectedId + ","));

            if (lineToEdit == null)
            {
                MessageBox.Show("Listing not found.");
                return;
            }

            var parts = lineToEdit.Split(',');


            string location = Microsoft.VisualBasic.Interaction.InputBox("New Location:", "Edit", parts[1]);


            string price;
            bool isValidPrice;
            do
            {
                price = Microsoft.VisualBasic.Interaction.InputBox("New Price:", "Edit", parts[2]);
                isValidPrice = decimal.TryParse(price, out _);

                if (!isValidPrice)
                    MessageBox.Show("Please enter a valid decimal value for price.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            } while (!isValidPrice);


            string size;
            bool isValidSize;
            do
            {
                size = Microsoft.VisualBasic.Interaction.InputBox("New Size (m²):", "Edit", parts[3]);
                isValidSize = int.TryParse(size, out _);

                if (!isValidSize)
                    MessageBox.Show("Please enter a valid number for size.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            } while (!isValidSize);


            string bedrooms;
            bool isValidBedrooms;
            do
            {
                bedrooms = Microsoft.VisualBasic.Interaction.InputBox("New Bedrooms:", "Edit", parts[4]);
                isValidBedrooms = int.TryParse(bedrooms, out _);

                if (!isValidBedrooms)
                    MessageBox.Show("Please enter a valid number for bedrooms.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            } while (!isValidBedrooms);


            string bathrooms;
            bool isValidBathrooms;
            do
            {
                bathrooms = Microsoft.VisualBasic.Interaction.InputBox("New Bathrooms:", "Edit", parts[5]);
                isValidBathrooms = int.TryParse(bathrooms, out _);

                if (!isValidBathrooms)
                    MessageBox.Show("Please enter a valid number for bathrooms.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            } while (!isValidBathrooms);


            string yearBuilt;
            bool isValidYear;
            do
            {
                yearBuilt = Microsoft.VisualBasic.Interaction.InputBox("New Year Built:", "Edit", parts[8]);
                isValidYear = int.TryParse(yearBuilt, out _);

                if (!isValidYear)
                    MessageBox.Show("Please enter a valid number for year built.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            } while (!isValidYear);


            string[] validStatuses = { "ComingSoon", "New", "PriceReduced", "Available", "Sold" };
            string status;
            bool isValidStatus;
            do
            {
                status = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter new Status:\n(ComingSoon, New, PriceReduced, Available, Sold)",
                    "Edit Status", parts[7]);

                if (string.IsNullOrWhiteSpace(status))
                    return;

                status = status.Trim();
                isValidStatus = validStatuses.Contains(status, StringComparer.OrdinalIgnoreCase);

                if (!isValidStatus)
                    MessageBox.Show("Invalid status. Please enter one of the allowed values.",
                                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            } while (!isValidStatus);
            status = validStatuses.First(s => s.Equals(status, StringComparison.OrdinalIgnoreCase));


            parts[1] = location;
            parts[2] = price;
            parts[3] = size;
            parts[4] = bedrooms;
            parts[5] = bathrooms;
            parts[8] = yearBuilt;
            parts[7] = status;

            var lines = File.ReadAllLines(PropertyFile);
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].StartsWith(selectedId + ","))
                {
                    lines[i] = string.Join(",", parts);
                    break;
                }
            }

            File.WriteAllLines(PropertyFile, lines);
            LoadListings();
            MessageBox.Show("Listing updated.");
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a listing to delete.");
                return;
            }

            object? tag = listView1.SelectedItems[0].Tag;
            if (tag == null)
            {
                MessageBox.Show("Selected item has no valid ID.");
                return;
            }

            string? selectedId = tag.ToString();

            if (!File.Exists(PropertyFile))
            {
                MessageBox.Show("Property file not found.");
                return;
            }

            var lines = File.ReadAllLines(PropertyFile)
                .Where(line => !line.StartsWith(selectedId + ","))
                .ToList();

            File.WriteAllLines(PropertyFile, lines);
            LoadListings();
            MessageBox.Show("Listing deleted.");
        }

        private void buttonMarkAsSold_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select a property to mark as sold.");
                return;
            }

            string location = listView1.SelectedItems[0].SubItems[0].Text;
            var lines = File.ReadAllLines("properties.csv").ToList();

            for (int i = 0; i < lines.Count; i++)
            {
                var p = Property.FromCSV(lines[i]);

                if (p.Location == location)
                {
                    string buyer = Microsoft.VisualBasic.Interaction.InputBox("Enter buyer name:");
                    string amountStr = Microsoft.VisualBasic.Interaction.InputBox("Enter sale amount ($):");

                    if (!decimal.TryParse(amountStr, out decimal amount) || string.IsNullOrWhiteSpace(buyer))
                    {
                        MessageBox.Show("Invalid input.");
                        return;
                    }
                    if (amount < p.Price)
                    {
                        MessageBox.Show($"Sale amount must be at least the property price (${p.Price}).", "Invalid Sale", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    Transaction tx = new Transaction
                    {
                        PropertyId = p.Id,
                        BuyerName = buyer,
                        Amount = amount,
                        Date = DateTime.Now
                    };


                    File.AppendAllText("transactions.csv", tx.ToCSV() + Environment.NewLine);


                    p.Status = ListingStatus.Sold;
                    lines[i] = p.ToCSV();
                    File.WriteAllLines("properties.csv", lines);

                    MessageBox.Show("Transaction saved and property marked as sold.");
                    LoadListings();
                    return;
                }
            }
        }

        private void buttonViewDocs_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select a property first.");
                return;
            }

            string? selectedId = listView1.SelectedItems[0].Tag?.ToString();
            if (string.IsNullOrWhiteSpace(selectedId))
            {
                MessageBox.Show("Selected property ID is missing.");
                return;
            }

            var line = File.ReadAllLines("properties.csv").FirstOrDefault(l => l.StartsWith(selectedId + ","));
            if (line == null)
            {
                MessageBox.Show("Property not found.");
                return;
            }

            var property = Property.FromCSV(line);
            if (property == null)
            {
                MessageBox.Show("Failed to parse property.");
                return;
            }

            var validDocs = property.DocumentPaths
                .Where(doc => !string.IsNullOrWhiteSpace(doc) && File.Exists(doc))
                .ToList();

            if (validDocs.Count == 0)
            {
                MessageBox.Show("No valid documents found to open.");
                return;
            }

            foreach (var doc in validDocs)
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = doc,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to open: {doc}\n{ex.Message}");
                }
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
