using System.Security.Cryptography;
using System.Text.Json;

namespace VetInventory;

public class Store
{
    private const string Folder = "Data";
    public List<Account> Accounts { get; } = Load<Account>("accounts");
    public List<Product> Products { get; } = Load<Product>("products");
    public List<Service> Services { get; } = Load<Service>("services");
    public List<Owner> Owners { get; } = Load<Owner>("owners");
    public List<Sale> Sales { get; } = Load<Sale>("sales");

    private static List<T> Load<T>(string name)
    {
        var path = Path.Combine(Folder, name + ".json");
        return File.Exists(path) ? JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path)) ?? [] : [];
    }

    private static void Write<T>(string name, List<T> items) =>
        File.WriteAllText(Path.Combine(Folder, name + ".json"),
            JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true }));

    public void Save()
    {
        Directory.CreateDirectory(Folder);
        Write("accounts", Accounts);
        Write("products", Products);
        Write("services", Services);
        Write("owners", Owners);
        Write("sales", Sales);
    }

    public void SaveReceipt(string text)
    {
        Directory.CreateDirectory(Folder);
        File.AppendAllText(Path.Combine(Folder, "receipts.txt"), text + Environment.NewLine);
    }

    public static string HashPassword(string password, string salt) =>
        Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(
            password, Convert.FromBase64String(salt), 100_000, HashAlgorithmName.SHA256, 32));
}
