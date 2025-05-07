namespace AnthonyKerbageProject
{
    partial class MortgageCalculatorForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MortgageCalculatorForm));
            labelSignUp = new Label();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            textBoxLoanAmount = new TextBox();
            textBoxLoanTerm = new TextBox();
            textBoxInterestRate = new TextBox();
            buttonCalculate = new Button();
            labelResult = new Label();
            label4 = new Label();
            textBoxExpectedRent = new TextBox();
            labelComparison = new Label();
            backButton = new Button();
            label5 = new Label();
            SuspendLayout();
            // 
            // labelSignUp
            // 
            labelSignUp.AutoSize = true;
            labelSignUp.BackColor = Color.Transparent;
            labelSignUp.Font = new Font("Segoe UI Black", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSignUp.ForeColor = Color.White;
            labelSignUp.Location = new Point(391, 53);
            labelSignUp.Name = "labelSignUp";
            labelSignUp.Size = new Size(397, 192);
            labelSignUp.TabIndex = 3;
            labelSignUp.Text = "Property \r\nCalculator";
            labelSignUp.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.WhiteSmoke;
            label2.Location = new Point(180, 402);
            label2.Name = "label2";
            label2.Size = new Size(205, 32);
            label2.TabIndex = 4;
            label2.Text = "Loan Term (Years):";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(191, 334);
            label1.Name = "label1";
            label1.Size = new Size(194, 32);
            label1.TabIndex = 5;
            label1.Text = "Interest Rate (%):";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.WhiteSmoke;
            label3.Location = new Point(222, 268);
            label3.Name = "label3";
            label3.Size = new Size(163, 32);
            label3.TabIndex = 6;
            label3.Text = "Loan Amount:\r\n";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            label3.Click += label3_Click;
            // 
            // textBoxLoanAmount
            // 
            textBoxLoanAmount.BackColor = Color.FromArgb(40, 40, 40);
            textBoxLoanAmount.BorderStyle = BorderStyle.FixedSingle;
            textBoxLoanAmount.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxLoanAmount.ForeColor = Color.White;
            textBoxLoanAmount.Location = new Point(391, 268);
            textBoxLoanAmount.Name = "textBoxLoanAmount";
            textBoxLoanAmount.Size = new Size(397, 39);
            textBoxLoanAmount.TabIndex = 12;
            // 
            // textBoxLoanTerm
            // 
            textBoxLoanTerm.BackColor = Color.FromArgb(40, 40, 40);
            textBoxLoanTerm.BorderStyle = BorderStyle.FixedSingle;
            textBoxLoanTerm.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxLoanTerm.ForeColor = Color.White;
            textBoxLoanTerm.Location = new Point(391, 400);
            textBoxLoanTerm.Name = "textBoxLoanTerm";
            textBoxLoanTerm.Size = new Size(397, 39);
            textBoxLoanTerm.TabIndex = 13;
            // 
            // textBoxInterestRate
            // 
            textBoxInterestRate.BackColor = Color.FromArgb(40, 40, 40);
            textBoxInterestRate.BorderStyle = BorderStyle.FixedSingle;
            textBoxInterestRate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxInterestRate.ForeColor = Color.White;
            textBoxInterestRate.Location = new Point(391, 334);
            textBoxInterestRate.Name = "textBoxInterestRate";
            textBoxInterestRate.Size = new Size(397, 39);
            textBoxInterestRate.TabIndex = 14;
            // 
            // buttonCalculate
            // 
            buttonCalculate.BackColor = Color.FromArgb(40, 40, 40);
            buttonCalculate.Cursor = Cursors.Hand;
            buttonCalculate.FlatAppearance.BorderColor = Color.Gray;
            buttonCalculate.FlatStyle = FlatStyle.Flat;
            buttonCalculate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCalculate.ForeColor = Color.White;
            buttonCalculate.Location = new Point(815, 334);
            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Size = new Size(143, 105);
            buttonCalculate.TabIndex = 38;
            buttonCalculate.Text = "Calculate";
            buttonCalculate.UseVisualStyleBackColor = false;
            buttonCalculate.Click += buttonCalculate_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.BackColor = Color.Transparent;
            labelResult.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelResult.ForeColor = Color.WhiteSmoke;
            labelResult.Location = new Point(199, 574);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(186, 28);
            labelResult.TabIndex = 39;
            labelResult.Text = "Monthly Payment:";
            labelResult.TextAlign = ContentAlignment.MiddleCenter;
            labelResult.Click += labelResult_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.WhiteSmoke;
            label4.Location = new Point(208, 466);
            label4.Name = "label4";
            label4.Size = new Size(177, 32);
            label4.TabIndex = 40;
            label4.Text = "Expected Rent :";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBoxExpectedRent
            // 
            textBoxExpectedRent.BackColor = Color.FromArgb(40, 40, 40);
            textBoxExpectedRent.BorderStyle = BorderStyle.FixedSingle;
            textBoxExpectedRent.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxExpectedRent.ForeColor = Color.White;
            textBoxExpectedRent.Location = new Point(391, 466);
            textBoxExpectedRent.Name = "textBoxExpectedRent";
            textBoxExpectedRent.Size = new Size(397, 39);
            textBoxExpectedRent.TabIndex = 41;
            // 
            // labelComparison
            // 
            labelComparison.AutoSize = true;
            labelComparison.BackColor = Color.Transparent;
            labelComparison.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            labelComparison.ForeColor = Color.WhiteSmoke;
            labelComparison.Location = new Point(328, 627);
            labelComparison.Name = "labelComparison";
            labelComparison.Size = new Size(57, 25);
            labelComparison.TabIndex = 42;
            labelComparison.Text = "Value";
            labelComparison.TextAlign = ContentAlignment.MiddleCenter;
            labelComparison.Click += labelComparison_Click;
            // 
            // backButton
            // 
            backButton.BackColor = Color.FromArgb(40, 40, 40);
            backButton.Cursor = Cursors.Hand;
            backButton.FlatAppearance.BorderColor = Color.Gray;
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            backButton.ForeColor = Color.White;
            backButton.Location = new Point(12, 667);
            backButton.Name = "backButton";
            backButton.Size = new Size(135, 65);
            backButton.TabIndex = 43;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = false;
            backButton.Click += backButton_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(12, 258);
            label5.Name = "label5";
            label5.Size = new Size(208, 42);
            label5.TabIndex = 44;
            label5.Text = "Use format: 1234.56 \r\n(dot as decimal, no commas)";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MortgageCalculatorForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1178, 744);
            Controls.Add(label5);
            Controls.Add(backButton);
            Controls.Add(labelComparison);
            Controls.Add(textBoxExpectedRent);
            Controls.Add(label4);
            Controls.Add(labelResult);
            Controls.Add(buttonCalculate);
            Controls.Add(textBoxInterestRate);
            Controls.Add(textBoxLoanTerm);
            Controls.Add(textBoxLoanAmount);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(labelSignUp);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MortgageCalculatorForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mortgage Calculator";
            Load += MortgageCalculatorForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelSignUp;
        private Label label2;
        private Label label1;
        private Label label3;
        private TextBox textBoxLoanAmount;
        private TextBox textBoxLoanTerm;
        private TextBox textBoxInterestRate;
        private Button buttonCalculate;
        private Label labelResult;
        private Label label4;
        private TextBox textBoxExpectedRent;
        private Label labelComparison;
        private Button backButton;
        private Label label5;
    }
}