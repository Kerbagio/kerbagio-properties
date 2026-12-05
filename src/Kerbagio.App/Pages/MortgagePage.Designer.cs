#nullable disable

namespace Kerbagio.App.Pages;

partial class MortgagePage
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        header = new Panel();
        lblSubtitle = new Kerbagio.App.Controls.KLabel();
        lblTitle = new Kerbagio.App.Controls.KLabel();
        split = new TableLayoutPanel();
        inputCard = new Kerbagio.App.Controls.KCard();
        lblInputs = new Kerbagio.App.Controls.KLabel();
        fldPrice = new Kerbagio.App.Controls.KTextField();
        fldDown = new Kerbagio.App.Controls.KTextField();
        lblDownShare = new Kerbagio.App.Controls.KLabel();
        fldRate = new Kerbagio.App.Controls.KTextField();
        selYears = new Kerbagio.App.Controls.KSelect();
        fldRent = new Kerbagio.App.Controls.KTextField();
        resultCard = new Kerbagio.App.Controls.KCard();
        lblMonthlyCaption = new Kerbagio.App.Controls.KLabel();
        lblMonthly = new Kerbagio.App.Controls.KLabel();
        lblMonthlyHint = new Kerbagio.App.Controls.KLabel();
        splitBar = new Kerbagio.App.Controls.KSplitBar();
        facts = new TableLayoutPanel();
        lblLoanCaption = new Kerbagio.App.Controls.KLabel();
        lblLoan = new Kerbagio.App.Controls.KLabel();
        lblInterestCaption = new Kerbagio.App.Controls.KLabel();
        lblInterest = new Kerbagio.App.Controls.KLabel();
        lblTotalCaption = new Kerbagio.App.Controls.KLabel();
        lblTotal = new Kerbagio.App.Controls.KLabel();
        rentPanel = new Kerbagio.App.Controls.KCard();
        lblRentVerdict = new Kerbagio.App.Controls.KLabel();
        lblRentDetail = new Kerbagio.App.Controls.KLabel();
        header.SuspendLayout();
        split.SuspendLayout();
        inputCard.SuspendLayout();
        resultCard.SuspendLayout();
        facts.SuspendLayout();
        rentPanel.SuspendLayout();
        SuspendLayout();
        //
        // header
        //
        header.Controls.Add(lblSubtitle);
        header.Controls.Add(lblTitle);
        header.Dock = DockStyle.Top;
        header.Location = new Point(32, 28);
        header.Name = "header";
        header.Size = new Size(968, 84);
        header.TabIndex = 0;
        //
        // lblSubtitle
        //
        lblSubtitle.Location = new Point(0, 44);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Estimate a fixed-rate loan and compare it with renting.";
        lblSubtitle.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // lblTitle
        //
        lblTitle.Location = new Point(0, 4);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Mortgage calculator";
        lblTitle.TextStyle = Kerbagio.App.Controls.TextStyle.Title;
        //
        // split
        //
        split.ColumnCount = 2;
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380F));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        split.Controls.Add(inputCard, 0, 0);
        split.Controls.Add(resultCard, 1, 0);
        split.Dock = DockStyle.Fill;
        split.Location = new Point(32, 112);
        split.Name = "split";
        split.RowCount = 1;
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        split.Size = new Size(968, 660);
        split.TabIndex = 1;
        //
        // inputCard
        //
        inputCard.Controls.Add(lblInputs);
        inputCard.Controls.Add(fldPrice);
        inputCard.Controls.Add(fldDown);
        inputCard.Controls.Add(lblDownShare);
        inputCard.Controls.Add(fldRate);
        inputCard.Controls.Add(selYears);
        inputCard.Controls.Add(fldRent);
        inputCard.Dock = DockStyle.Fill;
        inputCard.Margin = new Padding(0, 0, 16, 0);
        inputCard.Name = "inputCard";
        inputCard.Size = new Size(364, 660);
        inputCard.Padding = new Padding(24);
        inputCard.TabIndex = 0;
        //
        // lblInputs
        //
        lblInputs.Location = new Point(24, 22);
        lblInputs.Name = "lblInputs";
        lblInputs.TabIndex = 0;
        lblInputs.Text = "Your loan";
        lblInputs.TextStyle = Kerbagio.App.Controls.TextStyle.Subtitle;
        //
        // fldPrice
        //
        fldPrice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        fldPrice.LabelText = "Property price ($)";
        fldPrice.Location = new Point(24, 60);
        fldPrice.Name = "fldPrice";
        fldPrice.Size = new Size(316, 82);
        fldPrice.TabIndex = 1;
        fldPrice.Text = "250,000";
        //
        // fldDown
        //
        fldDown.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        fldDown.LabelText = "Down payment ($)";
        fldDown.Location = new Point(24, 144);
        fldDown.Name = "fldDown";
        fldDown.Size = new Size(316, 82);
        fldDown.TabIndex = 2;
        fldDown.Text = "50,000";
        //
        // lblDownShare
        //
        lblDownShare.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblDownShare.Location = new Point(276, 146);
        lblDownShare.Name = "lblDownShare";
        lblDownShare.TabIndex = 7;
        lblDownShare.Text = "20%";
        lblDownShare.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // fldRate
        //
        fldRate.LabelText = "Rate (% a year)";
        fldRate.Location = new Point(24, 228);
        fldRate.Name = "fldRate";
        fldRate.Size = new Size(152, 82);
        fldRate.TabIndex = 3;
        fldRate.Text = "6.5";
        //
        // selYears
        //
        selYears.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        selYears.LabelText = "Term";
        selYears.Location = new Point(188, 228);
        selYears.Name = "selYears";
        selYears.Size = new Size(152, 82);
        selYears.TabIndex = 4;
        //
        // fldRent
        //
        fldRent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        fldRent.LabelText = "Monthly rent for a similar place ($)";
        fldRent.Location = new Point(24, 324);
        fldRent.Name = "fldRent";
        fldRent.Placeholder = "Optional";
        fldRent.Size = new Size(316, 82);
        fldRent.TabIndex = 5;
        //
        // resultCard
        //
        resultCard.Controls.Add(lblMonthlyCaption);
        resultCard.Controls.Add(lblMonthly);
        resultCard.Controls.Add(lblMonthlyHint);
        resultCard.Controls.Add(splitBar);
        resultCard.Controls.Add(facts);
        resultCard.Controls.Add(rentPanel);
        resultCard.Dock = DockStyle.Fill;
        resultCard.Margin = new Padding(0);
        resultCard.Name = "resultCard";
        resultCard.Size = new Size(588, 660);
        resultCard.Padding = new Padding(28);
        resultCard.TabIndex = 1;
        //
        // lblMonthlyCaption
        //
        lblMonthlyCaption.Location = new Point(28, 24);
        lblMonthlyCaption.Name = "lblMonthlyCaption";
        lblMonthlyCaption.TabIndex = 0;
        lblMonthlyCaption.Text = "Estimated monthly payment";
        lblMonthlyCaption.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // lblMonthly
        //
        lblMonthly.Font = new Font("Segoe UI Semibold", 34F);
        lblMonthly.Location = new Point(22, 48);
        lblMonthly.Name = "lblMonthly";
        lblMonthly.TabIndex = 1;
        lblMonthly.Text = "$0";
        lblMonthly.TextStyle = Kerbagio.App.Controls.TextStyle.Display;
        //
        // lblMonthlyHint
        //
        lblMonthlyHint.Location = new Point(28, 116);
        lblMonthlyHint.Name = "lblMonthlyHint";
        lblMonthlyHint.TabIndex = 2;
        lblMonthlyHint.Text = "Principal and interest, for 360 months";
        lblMonthlyHint.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // splitBar
        //
        splitBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        splitBar.Location = new Point(28, 160);
        splitBar.Name = "splitBar";
        splitBar.Size = new Size(532, 60);
        splitBar.TabIndex = 3;
        //
        // facts
        //
        facts.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        facts.ColumnCount = 3;
        facts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
        facts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
        facts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.4F));
        facts.Controls.Add(lblLoanCaption, 0, 0);
        facts.Controls.Add(lblLoan, 0, 1);
        facts.Controls.Add(lblInterestCaption, 1, 0);
        facts.Controls.Add(lblInterest, 1, 1);
        facts.Controls.Add(lblTotalCaption, 2, 0);
        facts.Controls.Add(lblTotal, 2, 1);
        facts.Location = new Point(28, 240);
        facts.Name = "facts";
        facts.RowCount = 2;
        facts.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        facts.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        facts.Size = new Size(532, 64);
        facts.TabIndex = 4;
        //
        // lblLoanCaption
        //
        lblLoanCaption.Name = "lblLoanCaption";
        lblLoanCaption.Text = "Loan amount";
        lblLoanCaption.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // lblLoan
        //
        lblLoan.Name = "lblLoan";
        lblLoan.Text = "$0";
        lblLoan.TextStyle = Kerbagio.App.Controls.TextStyle.Price;
        //
        // lblInterestCaption
        //
        lblInterestCaption.Name = "lblInterestCaption";
        lblInterestCaption.Text = "Total interest";
        lblInterestCaption.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // lblInterest
        //
        lblInterest.Name = "lblInterest";
        lblInterest.Text = "$0";
        lblInterest.TextStyle = Kerbagio.App.Controls.TextStyle.Price;
        //
        // lblTotalCaption
        //
        lblTotalCaption.Name = "lblTotalCaption";
        lblTotalCaption.Text = "Total paid";
        lblTotalCaption.TextStyle = Kerbagio.App.Controls.TextStyle.Caption;
        //
        // lblTotal
        //
        lblTotal.Name = "lblTotal";
        lblTotal.Text = "$0";
        lblTotal.TextStyle = Kerbagio.App.Controls.TextStyle.Price;
        //
        // rentPanel
        //
        rentPanel.Alternate = true;
        rentPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        rentPanel.Controls.Add(lblRentVerdict);
        rentPanel.Controls.Add(lblRentDetail);
        rentPanel.Location = new Point(28, 328);
        rentPanel.Name = "rentPanel";
        rentPanel.Padding = new Padding(20, 16, 20, 16);
        rentPanel.Size = new Size(532, 96);
        rentPanel.TabIndex = 5;
        //
        // lblRentVerdict
        //
        lblRentVerdict.Location = new Point(20, 16);
        lblRentVerdict.Name = "lblRentVerdict";
        lblRentVerdict.TabIndex = 0;
        lblRentVerdict.Text = "Buy or rent?";
        lblRentVerdict.TextStyle = Kerbagio.App.Controls.TextStyle.BodyStrong;
        //
        // lblRentDetail
        //
        lblRentDetail.AutoSize = false;
        lblRentDetail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblRentDetail.Location = new Point(20, 42);
        lblRentDetail.Name = "lblRentDetail";
        lblRentDetail.Size = new Size(492, 44);
        lblRentDetail.TabIndex = 1;
        lblRentDetail.Text = "Enter a monthly rent to compare.";
        lblRentDetail.TextStyle = Kerbagio.App.Controls.TextStyle.Muted;
        //
        // MortgagePage
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        Controls.Add(split);
        Controls.Add(header);
        Name = "MortgagePage";
        Padding = new Padding(32, 28, 32, 28);
        Size = new Size(1032, 800);
        header.ResumeLayout(false);
        header.PerformLayout();
        split.ResumeLayout(false);
        inputCard.ResumeLayout(false);
        inputCard.PerformLayout();
        resultCard.ResumeLayout(false);
        resultCard.PerformLayout();
        facts.ResumeLayout(false);
        facts.PerformLayout();
        rentPanel.ResumeLayout(false);
        rentPanel.PerformLayout();
        ResumeLayout(false);
    }

    private Panel header;
    private Kerbagio.App.Controls.KLabel lblSubtitle;
    private Kerbagio.App.Controls.KLabel lblTitle;
    private TableLayoutPanel split;
    private Kerbagio.App.Controls.KCard inputCard;
    private Kerbagio.App.Controls.KLabel lblInputs;
    private Kerbagio.App.Controls.KTextField fldPrice;
    private Kerbagio.App.Controls.KTextField fldDown;
    private Kerbagio.App.Controls.KLabel lblDownShare;
    private Kerbagio.App.Controls.KTextField fldRate;
    private Kerbagio.App.Controls.KSelect selYears;
    private Kerbagio.App.Controls.KTextField fldRent;
    private Kerbagio.App.Controls.KCard resultCard;
    private Kerbagio.App.Controls.KLabel lblMonthlyCaption;
    private Kerbagio.App.Controls.KLabel lblMonthly;
    private Kerbagio.App.Controls.KLabel lblMonthlyHint;
    private Kerbagio.App.Controls.KSplitBar splitBar;
    private TableLayoutPanel facts;
    private Kerbagio.App.Controls.KLabel lblLoanCaption;
    private Kerbagio.App.Controls.KLabel lblLoan;
    private Kerbagio.App.Controls.KLabel lblInterestCaption;
    private Kerbagio.App.Controls.KLabel lblInterest;
    private Kerbagio.App.Controls.KLabel lblTotalCaption;
    private Kerbagio.App.Controls.KLabel lblTotal;
    private Kerbagio.App.Controls.KCard rentPanel;
    private Kerbagio.App.Controls.KLabel lblRentVerdict;
    private Kerbagio.App.Controls.KLabel lblRentDetail;
}
