namespace VetInventory;

public class Reports(Store store)
{
    public void Show()
    {
        var today = DateTime.Today;
        Ui.Menu("SALES REPORT",
            ("Today", () => Print(s => s.Date.Date == today)),
            ("Last 7 days", () => Print(s => s.Date.Date > today.AddDays(-7))),
            ("This month", () => Print(s => s.Date.ToString("yyyy-MM") == today.ToString("yyyy-MM"))),
            ("This year", () => Print(s => s.Date.Year == today.Year)),
            ("Specific date, month or year", () =>
            {
                var q = Ui.Text("Enter YYYY-MM-DD, YYYY-MM or YYYY");
                Print(s => s.Date.ToString("yyyy-MM-dd").StartsWith(q));
            }));
    }

    private void Print(Func<Sale, bool> filter)
    {
        var sales = store.Sales.Where(filter).ToList();
        Ui.Table(sales, ["Date", "Item", "Qty", "Total"],
            s => [s.Date.ToString("yyyy-MM-dd HH:mm"), s.Item, s.Quantity, $"₱{s.Total:F2}"]);
        Ui.Pause($"Total sales (before VAT): ₱{sales.Sum(s => s.Total):F2}");
    }
}
