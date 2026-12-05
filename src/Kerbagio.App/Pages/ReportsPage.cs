using Kerbagio.App.Controls;
using Kerbagio.App.Theme;

namespace Kerbagio.App.Pages;

public partial class ReportsPage : PageBase
{
    public ReportsPage()
    {
        InitializeComponent();
        header.BackColor = AppTheme.Current.Background;
        AppTheme.StyleGrid(grid);
        grid.Columns.Add("Date", "Date");
        grid.Columns.Add("Property", "Property");
        grid.Columns.Add("Buyer", "Buyer");
        grid.Columns.Add("Asking", "Asking price");
        grid.Columns.Add("Amount", "Sold for");
        grid.Columns["Property"]!.FillWeight = 170;
        grid.Columns["Asking"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        grid.Columns["Amount"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        btnExport.Click += (_, _) => Export();
        btnFolder.Click += (_, _) =>
        {
            Directory.CreateDirectory(Services.Paths.ReportsFolder);
            AppHost.OpenExternal(Services.Paths.ReportsFolder);
        };
    }

    public override void RefreshData()
    {
        var sales = Services.Listings.Sales();
        var volume = sales.Sum(s => s.Amount);
        var asking = sales.Sum(s => s.AskingPrice);
        tileSales.Value = sales.Count.ToString("#,0", Fmt.Us);
        tileSales.Caption = sales.Count == 0 ? "None yet" : "Latest " + Fmt.Date(sales.Max(s => s.SoldOn));
        tileVolume.Value = Fmt.Money(volume);
        tileVolume.Caption = "Total of all sale amounts";
        tileRatio.Value = asking > 0 ? (volume / asking).ToString("P1", Fmt.Us) : "—";
        tileRatio.Caption = "Sale amount ÷ asking price";

        grid.Rows.Clear();
        foreach (var s in sales)
        {
            grid.Rows.Add(Fmt.Date(s.SoldOn), s.PropertyTitle, s.BuyerName, Fmt.Money(s.AskingPrice), Fmt.Money(s.Amount));
        }
    }

    private void Export()
    {
        try
        {
            var file = Services.Reports.SaveCsv();
            Shell?.ShowToast($"Report saved as {Path.GetFileName(file)}", ToastKind.Success, "Open",
                () => AppHost.OpenExternal(file));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Dialogs.Error(FindForm(), "The report couldn't be saved", ex.Message);
        }
    }
}
