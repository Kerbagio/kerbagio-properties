#nullable disable

namespace Kerbagio.App.Forms;

partial class StartForm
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
        hero = new HeroPanel();
        brand = new Kerbagio.App.Controls.BrandMark();
        authPanel = new Panel();
        signUpView = new SignUpView();
        signInView = new SignInView();
        hero.SuspendLayout();
        authPanel.SuspendLayout();
        SuspendLayout();
        //
        // hero
        //
        hero.Controls.Add(brand);
        hero.Dock = DockStyle.Fill;
        hero.Location = new Point(0, 0);
        hero.Name = "hero";
        hero.Size = new Size(700, 760);
        hero.TabIndex = 1;
        //
        // brand
        //
        brand.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        brand.Large = true;
        brand.Location = new Point(56, 560);
        brand.Name = "brand";
        brand.Size = new Size(420, 150);
        brand.TabIndex = 0;
        //
        // authPanel
        //
        authPanel.Controls.Add(signUpView);
        authPanel.Controls.Add(signInView);
        authPanel.Dock = DockStyle.Right;
        authPanel.Location = new Point(700, 0);
        authPanel.Name = "authPanel";
        authPanel.Size = new Size(480, 760);
        authPanel.TabIndex = 0;
        //
        // signUpView
        //
        signUpView.Location = new Point(58, 94);
        signUpView.Name = "signUpView";
        signUpView.Size = new Size(364, 572);
        signUpView.TabIndex = 1;
        signUpView.Visible = false;
        //
        // signInView
        //
        signInView.Location = new Point(58, 134);
        signInView.Name = "signInView";
        signInView.Size = new Size(364, 492);
        signInView.TabIndex = 0;
        //
        // StartForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1180, 760);
        Controls.Add(hero);
        Controls.Add(authPanel);
        MinimumSize = new Size(980, 720);
        Name = "StartForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kerbagio Properties";
        hero.ResumeLayout(false);
        authPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    private HeroPanel hero;
    private Kerbagio.App.Controls.BrandMark brand;
    private Panel authPanel;
    private SignUpView signUpView;
    private SignInView signInView;
}
