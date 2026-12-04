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
    public partial class MortgageCalculatorForm : Form
    {
        private double monthlyPayment;

        public MortgageCalculatorForm()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            bool mortgageCalculated = false;

            if (double.TryParse(textBoxLoanAmount.Text, out double loan) &&
                double.TryParse(textBoxInterestRate.Text, out double annualRate) &&
                int.TryParse(textBoxLoanTerm.Text, out int years))
            {
                double monthlyRate = annualRate / 100 / 12;
                int months = years * 12;

                if (monthlyRate == 0)
                {
                    monthlyPayment = loan / months;
                }
                else
                {
                    double factor = Math.Pow(1 + monthlyRate, months);
                    monthlyPayment = loan * (monthlyRate * factor) / (factor - 1);
                }

                labelResult.Text = $"Monthly Payment: {monthlyPayment:C}";
                mortgageCalculated = true;
            }
            else
            {
                MessageBox.Show("Please enter valid numeric values for loan, rate, and term.");
            }

            if (mortgageCalculated && double.TryParse(textBoxExpectedRent.Text, out double expectedRent))
            {
                double diff = monthlyPayment - expectedRent;

                if (diff > 0)
                    labelComparison.Text = $"Rent is cheaper by {diff:C}/month — but buying builds equity.";
                else if (diff < 0)
                    labelComparison.Text = $"Buying is cheaper by {Math.Abs(diff):C}/month — smart move!";
                else
                    labelComparison.Text = "Rent and mortgage are equal. Consider equity, taxes, and flexibility.";
            }
            else if (!mortgageCalculated)
            {
                labelComparison.Text = "";
            }
            else
            {
                labelComparison.Text = "Enter valid rent to compare.";
            }
        }

        private void labelResult_Click(object sender, EventArgs e)
        {

        }

        private void labelComparison_Click(object sender, EventArgs e)
        {

        }

        private void MortgageCalculatorForm_Load(object sender, EventArgs e)
        {

        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
