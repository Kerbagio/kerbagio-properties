using System.ComponentModel;
using Kerbagio.App.Controls;
using Kerbagio.App.Forms;
using Kerbagio.App.Theme;
using Kerbagio.Core;

namespace Kerbagio.App.Pages;

/// <summary>A page shown in the shell's content area. Pages are UserControls so they open in the designer.</summary>
public class PageBase : UserControl
{
    public PageBase()
    {
        BackColor = AppTheme.Current.Background;
        Font = Fonts.Body;
        AutoScaleMode = AutoScaleMode.Dpi;
        DoubleBuffered = true;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ShellForm? Shell { get; set; }

    protected static KerbagioServices Services => AppHost.Services;

    /// <summary>Called every time the page is shown. Reload data here.</summary>
    public virtual void RefreshData()
    {
    }

    protected void Toast(string message, ToastKind kind = ToastKind.Success) =>
        Shell?.ShowToast(message, kind);
}
