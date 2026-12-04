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
    public partial class ComparePropertiesForm : Form
    {
        public ComparePropertiesForm(List<Property> properties)
        {
            InitializeComponent();
            GenerateComparison(properties);
        }

        private void ComparePropertiesForm_Load(object sender, EventArgs e)
        {

        }
        private void GenerateComparison(List<Property> properties)
        {
            var fields = new string[] { "Location", "Price", "Size (m²)", "Bedrooms", "Bathrooms", "Year Built", "Status" };

            tableLayoutPanel1.ColumnCount = properties.Count + 1;
            tableLayoutPanel1.RowCount = fields.Length;

            tableLayoutPanel1.Controls.Clear();
            tableLayoutPanel1.ColumnStyles.Clear();
            tableLayoutPanel1.RowStyles.Clear();

            for (int i = 0; i <= properties.Count; i++)
                tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / (properties.Count + 1)));

            for (int r = 0; r < fields.Length; r++)
            {
                tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tableLayoutPanel1.Controls.Add(new Label() { Text = fields[r], AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) }, 0, r);

                for (int c = 0; c < properties.Count; c++)
                {
                    string? value = fields[r] switch
                    {
                        "Location" => properties[c].Location,
                        "Price" => properties[c].Price.ToString("C"),
                        "Size (m²)" => properties[c].SizeInSquareMeters.ToString(),
                        "Bedrooms" => properties[c].Bedrooms.ToString(),
                        "Bathrooms" => properties[c].Bathrooms.ToString(),
                        "Year Built" => properties[c].YearBuilt.ToString(),
                        "Status" => properties[c].Status.ToString(),
                        _ => ""
                    };

                    tableLayoutPanel1.Controls.Add(new Label() { Text = value, AutoSize = true }, c + 1, r);
                }
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
