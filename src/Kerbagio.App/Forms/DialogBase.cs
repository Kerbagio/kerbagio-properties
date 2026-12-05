using Kerbagio.App.Theme;

namespace Kerbagio.App.Forms;

/// <summary>
/// Base for the small fixed-size dialogs: themed, centered, Esc closes. DPI scaling is set in each
/// dialog's InitializeComponent (inside SuspendLayout) so the designer-added controls scale with it.
/// </summary>
public class DialogBase : Form
{
    public DialogBase()
    {
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = AppTheme.Current.Surface;
        Font = Fonts.Body;
        Padding = new Padding(28);
        Icon = Images.AppIcon;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        AppTheme.ApplyTitleBar(this);
    }
}
