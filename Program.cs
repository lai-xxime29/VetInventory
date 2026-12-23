using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Spectre.Console;
using VetInventory;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var store = new Store();
Ui.Menu("VETERINARY INVENTORY SYSTEM (Back = exit)", ("Register", Register), ("Login", Login));

void Register()
{
    var name = Ui.Text("Username (name_staff or name_admin)");
    if (!Regex.IsMatch(name, "^[a-zA-Z]+_(staff|admin)$")) { Ui.Pause("Invalid format."); return; }
    if (store.Accounts.Any(a => a.Username == name)) { Ui.Pause("Username already exists."); return; }

    var password = AnsiConsole.Prompt(new TextPrompt<string>("Password:").Secret());
    var salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
    store.Accounts.Add(new Account(name, salt, Store.HashPassword(password, salt)));
    store.Save();
    Ui.Pause("Account registered.");
}

void Login()
{
    var name = Ui.Text("Username");
    var password = AnsiConsole.Prompt(new TextPrompt<string>("Password:").Secret());
    var account = store.Accounts.Find(a => a.Username == name);
    if (account is null || Store.HashPassword(password, account.Salt) != account.Hash)
    {
        Ui.Pause("Wrong username or password.");
        return;
    }
    User user = name.EndsWith("_admin") ? new Admin(name, store) : new Staff(name, store);
    user.ShowMenu();
}
