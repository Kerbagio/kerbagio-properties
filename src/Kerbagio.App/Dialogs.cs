using Kerbagio.App.Controls;
using Kerbagio.App.Theme;

namespace Kerbagio.App;

/// <summary>Small themed message and confirmation dialogs (the system MessageBox ignores dark mode).</summary>
public static class Dialogs
{
    public static void Info(IWin32Window? owner, string title, string message) =>
        Show(owner, title, message, Glyphs.Success, AppTheme.Current.Success, "OK", null, ButtonVariant.Primary);

    public static void Error(IWin32Window? owner, string title, string message) =>
        Show(owner, title, message, Glyphs.Error, AppTheme.Current.Danger, "OK", null, ButtonVariant.Primary);

    /// <summary>Asks before something that can't be undone. The confirm button names the action.</summary>
    public static bool Confirm(IWin32Window? owner, string title, string message, string confirmText, bool destructive = true) =>
        Show(owner, title, message, destructive ? Glyphs.Warning : Glyphs.Info,
            destructive ? AppTheme.Current.Danger : AppTheme.Current.Accent, confirmText, "Cancel",
            destructive ? ButtonVariant.Danger : ButtonVariant.Primary) == DialogResult.OK;

    private static DialogResult Show(IWin32Window? owner, string title, string message, string glyph, Color glyphColor,
        string okText, string? cancelText, ButtonVariant okVariant)
    {
        var p = AppTheme.Current;
        using var form = new Form
        {
            Text = title,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = owner is null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = owner is null,
            BackColor = p.Surface,
            ForeColor = p.Text,
            Font = Fonts.Body,
            AutoScaleMode = AutoScaleMode.None, // laid out below in device pixels
            Icon = Images.AppIcon,
        };
        int S(int logical) => form.LogicalToDeviceUnits(logical);

        var textLeft = S(72);
        var textWidth = S(364);
        var icon = new Label
        {
            Text = glyph,
            Font = Fonts.Icon(20f),
            ForeColor = glyphColor,
            Location = new Point(S(24), S(26)),
            Size = new Size(S(36), S(36)),
        };
        var heading = new KLabel { TextStyle = TextStyle.Subtitle, Text = title, Location = new Point(textLeft, S(24)), AutoSize = true };
        var size = KText.Measure(message, Fonts.Body, new Size(textWidth, 0), TextFormatFlags.WordBreak);
        var body = new KLabel
        {
            TextStyle = TextStyle.Muted,
            Text = message,
            Location = new Point(textLeft, S(24) + Fonts.Subtitle.Height + S(10)),
            AutoSize = false,
            Size = new Size(textWidth, Math.Max(S(24), size.Height + S(4))),
        };
        var buttonsTop = body.Bottom + S(24);
        var right = textLeft + textWidth;

        var ok = new KButton { Text = okText, Variant = okVariant, AutoSize = true, DialogResult = DialogResult.OK };
        ok.Location = new Point(right - ok.Width, buttonsTop);
        form.Controls.AddRange([icon, heading, body, ok]);
        form.AcceptButton = ok;
        if (cancelText is not null)
        {
            var cancel = new KButton { Text = cancelText, Variant = ButtonVariant.Secondary, AutoSize = true, DialogResult = DialogResult.Cancel };
            cancel.Location = new Point(ok.Left - S(12) - cancel.Width, buttonsTop);
            form.Controls.Add(cancel);
            form.CancelButton = cancel;
            form.Shown += (_, _) => cancel.Focus(); // the safe choice has focus
        }
        else
        {
            form.CancelButton = ok;
        }

        form.ClientSize = new Size(right + S(24), buttonsTop + ok.Height + S(24));
        form.HandleCreated += (_, _) => AppTheme.ApplyTitleBar(form);
        return form.ShowDialog(owner);
    }
}
