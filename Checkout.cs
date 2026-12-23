using System.Text;
using Spectre.Console;

namespace VetInventory;

public class Checkout(Store store)
{
    private const decimal Vat = 0.12m;
    private readonly List<(IPriced Item, int Qty)> cart = [];
    private decimal Subtotal => cart.Sum(c => c.Item.Price * c.Qty);
    private decimal Total => Subtotal + Math.Round(Subtotal * Vat, 2);

    public void Run()
    {
        cart.Clear();
        while (true)
        {
            Ui.Header("CHECKOUT");
            Ui.Table(cart, ["Item", "Qty", "Price", "Subtotal"],
                c => [c.Item.Name, c.Qty, $"₱{c.Item.Price:F2}", $"₱{c.Item.Price * c.Qty:F2}"]);
            AnsiConsole.MarkupLine($"Subtotal ₱{Subtotal:F2} | [green]Total with VAT ₱{Total:F2}[/]");

            string[] options = ["Add product", "Add service", "Change quantity", "Remove item", "Pay"];
            switch (Ui.Pick("Choose an option (Back = cancel sale)", options, o => o))
            {
                case 0: Add(store.Products.Where(p => !p.IsExpired && p.Stock > 0).ToList<IPriced>()); break;
                case 1: Add(store.Services.ToList<IPriced>()); break;
                case 2:
                    var i = PickLine();
                    if (i >= 0) SetQty(cart[i].Item, Ui.Int("New quantity", 1));
                    break;
                case 3:
                    var j = PickLine();
                    if (j >= 0) cart.RemoveAt(j);
                    break;
                case 4:
                    if (cart.Count == 0) { Ui.Pause("Cart is empty."); break; }
                    Pay();
                    return;
                default: return;
            }
        }
    }

    private int PickLine() => Ui.Pick("Select item", cart, c => $"{c.Item.Name} x{c.Qty}");

    private void Add(List<IPriced> items)
    {
        var i = Ui.Pick("Select item", items, x => $"{x.Name} - ₱{x.Price:F2}");
        if (i < 0) return;
        var already = cart.Where(c => c.Item == items[i]).Sum(c => c.Qty);
        SetQty(items[i], already + Ui.Int("Quantity", 1));
    }

    private void SetQty(IPriced item, int qty)
    {
        if (item is Product p && qty > p.Stock) { Ui.Pause($"Only {p.Stock} in stock."); return; }
        var i = cart.FindIndex(c => c.Item == item);
        if (i < 0) cart.Add((item, qty));
        else cart[i] = (item, qty);
    }

    private void Pay()
    {
        var paid = Ui.Money($"Total is ₱{Total:F2}. Amount paid", Total);
        var now = DateTime.Now;
        var r = new StringBuilder($"VET CLINIC RECEIPT\nRCPT-{now:yyyyMMddHHmmss}\n{now:MMMM dd, yyyy hh:mm tt}\n\n");
        foreach (var (item, qty) in cart)
        {
            r.AppendLine($"{item.Name} x{qty} @ {item.Price:F2} = {item.Price * qty:F2}");
            if (item is Product p) p.Stock -= qty;
            store.Sales.Add(new Sale(now, item.Name, qty, item.Price * qty));
        }
        r.Append($"\nSubtotal: {Subtotal:F2}\nVAT (12%): {Total - Subtotal:F2}\nTOTAL: {Total:F2}\nPaid: {paid:F2}\nChange: {paid - Total:F2}");

        store.Save();
        store.SaveReceipt(r.ToString());
        AnsiConsole.Write(new Panel(new Text(r.ToString())));
        Ui.Pause("Thank you for visiting our clinic!");
    }
}
