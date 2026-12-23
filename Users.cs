namespace VetInventory;

public abstract class User(string username, Store store)
{
    public string Username { get; } = username;
    protected Store Store { get; } = store;
    public abstract void ShowMenu();
}

public class Staff(string username, Store store) : User(username, store)
{
    public override void ShowMenu()
    {
        var patients = new Patients(Store);
        var catalog = new Catalog(Store);
        Ui.Menu($"STAFF MENU - {Username}",
            ("Manage patients", patients.ShowMenu),
            ("Search products", catalog.SearchProducts),
            ("Search services", catalog.SearchServices),
            ("Checkout", new Checkout(Store).Run));
    }
}

public class Admin(string username, Store store) : User(username, store)
{
    public override void ShowMenu()
    {
        var catalog = new Catalog(Store);
        Ui.Menu($"ADMIN MENU - {Username}",
            ("Manage products", catalog.ManageProducts),
            ("Manage services", catalog.ManageServices),
            ("Sales report", new Reports(Store).Show));
    }
}
