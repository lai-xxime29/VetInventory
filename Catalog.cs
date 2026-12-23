using Spectre.Console;

namespace VetInventory;

public class Catalog(Store store)
{
    public void ManageProducts()
    {
        var expired = store.Products.Where(p => p.IsExpired).ToList();
        if (expired.Count > 0)
        {
            Ui.Header("WARNING: EXPIRED PRODUCTS");
            Ui.Products(expired);
            Ui.Pause("Remove these from the list and check the storage room.");
        }
        Ui.Menu("PRODUCT MANAGEMENT",
            ("Add product", AddProduct),
            ("Edit product", EditProduct),
            ("Display inventory", () => { Ui.Products(store.Products); Ui.Pause(); }),
            ("Delete product", () => Delete(store.Products)),
            ("Search product", SearchProducts));
    }

    public void ManageServices() => Ui.Menu("MANAGE SERVICES",
        ("Add service", AddService),
        ("Edit fee", EditFee),
        ("View services", () => { Ui.Services(store.Services); Ui.Pause(); }),
        ("Search service", SearchServices),
        ("Delete service", () => Delete(store.Services)));

    public void SearchProducts() => Ui.Menu("SEARCH PRODUCTS",
        ("By name", () => Find("Product name", (p, q) => p.Name.Contains(q, StringComparison.OrdinalIgnoreCase))),
        ("By category", () => Find("Category", (p, q) => p.Category.Equals(q, StringComparison.OrdinalIgnoreCase))));

    public void SearchServices() => Ui.Menu("SEARCH SERVICES",
        ("By name", () =>
        {
            var q = Ui.Text("Service name");
            Ui.Services(store.Services.Where(s => s.Name.Contains(q, StringComparison.OrdinalIgnoreCase)));
            Ui.Pause();
        }),
        ("By price range", () =>
        {
            var min = Ui.Money("Minimum");
            var max = Ui.Money("Maximum", min);
            Ui.Services(store.Services.Where(s => s.Price >= min && s.Price <= max));
            Ui.Pause();
        }));

    private void Find(string prompt, Func<Product, string, bool> match)
    {
        var q = Ui.Text(prompt);
        Ui.Products(store.Products.Where(p => match(p, q)));
        Ui.Pause();
    }

    private static bool Taken(IEnumerable<IPriced> items, string name) =>
        items.Any(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    private void AddProduct()
    {
        var name = Ui.Text("Product name");
        if (Taken(store.Products, name)) { Ui.Pause("That product already exists."); return; }
        store.Products.Add(new Product
        {
            Name = name, Category = Ui.Text("Category"), Stock = Ui.Int("Stock"),
            Price = Ui.Money("Price"), Expiry = Ui.Expiry()
        });
        store.Save();
        Ui.Pause("Product added.");
    }

    private void EditProduct()
    {
        var i = Ui.Pick("Select product", store.Products, p => p.Name);
        if (i < 0) return;
        var p = store.Products[i];
        Ui.Menu($"EDIT {p.Name}",
            ("Name", () =>
            {
                var name = Ui.Text("New name");
                if (Taken(store.Products.Where(x => x != p), name)) Ui.Pause("Name already used.");
                else { p.Name = name; store.Save(); }
            }),
            ("Category", () => { p.Category = Ui.Text("New category"); store.Save(); }),
            ("Stock", () => { p.Stock = Ui.Int("New stock"); store.Save(); }),
            ("Price", () => { p.Price = Ui.Money("New price"); store.Save(); }),
            ("Expiry date", () => { p.Expiry = Ui.Expiry(); store.Save(); }));
    }

    private void AddService()
    {
        var name = Ui.Text("Service name");
        if (Taken(store.Services, name)) { Ui.Pause("That service already exists."); return; }
        store.Services.Add(new Service { Name = name, Price = Ui.Money("Fee") });
        store.Save();
        Ui.Pause("Service added.");
    }

    private void EditFee()
    {
        var i = Ui.Pick("Select service", store.Services, s => $"{s.Name} - ₱{s.Price:F2}");
        if (i < 0) return;
        store.Services[i].Price = Ui.Money("New fee");
        store.Save();
    }

    private void Delete<T>(List<T> items) where T : IPriced
    {
        var i = Ui.Pick("Select item to delete", items, x => x.Name);
        if (i < 0 || !AnsiConsole.Confirm($"Delete {Markup.Escape(items[i].Name)}?", false)) return;
        items.RemoveAt(i);
        store.Save();
    }
}
