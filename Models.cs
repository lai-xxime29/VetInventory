namespace VetInventory;

public interface IPriced { string Name { get; } decimal Price { get; } }

public class Product : IPriced
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public int Stock { get; set; }
    public decimal Price { get; set; }
    public DateOnly? Expiry { get; set; }
    public bool IsExpired => Expiry < DateOnly.FromDateTime(DateTime.Today);
}

public class Service : IPriced
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
}

public class Pet
{
    public string Name { get; set; } = "";
    public string Species { get; set; } = "";
    public int Age { get; set; }
}

public class Owner
{
    public string Name { get; set; } = "";
    public string Contact { get; set; } = "";
    public List<Pet> Pets { get; set; } = [];
}

public record Account(string Username, string Salt, string Hash);
public record Sale(DateTime Date, string Item, int Quantity, decimal Total);
