using Spectre.Console;

namespace VetInventory;

public static class Ui
{
    public static void Header(string title)
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(new Rule($"[bold yellow]{Markup.Escape(title)}[/]"));
    }

    public static void Pause(string message = "")
    {
        if (message != "") AnsiConsole.WriteLine(message);
        AnsiConsole.MarkupLine("[grey]Press any key to continue...[/]");
        Console.ReadKey(true);
    }

    // Arrow-key menu that repeats until Back is chosen
    public static void Menu(string title, params (string Label, Action Run)[] options)
    {
        while (true)
        {
            Header(title);
            var i = Pick("Choose an option", options, o => o.Label);
            if (i < 0) return;
            options[i].Run();
        }
    }

    // Returns the chosen index, or -1 for Back
    public static int Pick<T>(string title, IReadOnlyList<T> items, Func<T, string> label) =>
        AnsiConsole.Prompt(new SelectionPrompt<int>()
            .Title(title).PageSize(12)
            .UseConverter(i => i < 0 ? "Back" : Markup.Escape(label(items[i])))
            .AddChoices(Enumerable.Range(0, items.Count).Append(-1)));

    public static string Text(string prompt)
    {
        return AnsiConsole.Prompt(new TextPrompt<string>(prompt + ":")
            .Validate(s => !string.IsNullOrWhiteSpace(s))).Trim();
    }

    public static int Int(string prompt, int min = 0) =>
        AnsiConsole.Prompt(new TextPrompt<int>(prompt + ":").Validate(n => n >= min));

    public static decimal Money(string prompt, decimal min = 0) =>
        AnsiConsole.Prompt(new TextPrompt<decimal>(prompt + " (₱):").Validate(n => n >= min));

    public static DateOnly? Expiry()
    {
        while (true)
        {
            var s = AnsiConsole.Prompt(new TextPrompt<string>("Expiry date YYYY-MM-DD (blank if none):").AllowEmpty());
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (DateOnly.TryParseExact(s.Trim(), "yyyy-MM-dd", out var d)) return d;
            AnsiConsole.MarkupLine("[red]Invalid date.[/]");
        }
    }

    public static void Table<T>(IEnumerable<T> rows, string[] columns, Func<T, object[]> cells)
    {
        var table = new Table().Expand().RoundedBorder().AddColumns(columns);
        foreach (var row in rows)
            table.AddRow(cells(row).Select(c => Markup.Escape(c.ToString() ?? "")).ToArray());
        AnsiConsole.Write(table);
    }

    public static void Products(IEnumerable<Product> list) =>
        Table(list, ["Product", "Category", "Stock", "Price", "Expiry"], p =>
            [p.Name, p.Category, p.Stock, $"₱{p.Price:F2}",
             p.Expiry is null ? "-" : $"{p.Expiry:yyyy-MM-dd}{(p.IsExpired ? " EXPIRED" : "")}"]);

    public static void Services(IEnumerable<Service> list) =>
        Table(list, ["Service", "Fee"], s => [s.Name, $"₱{s.Price:F2}"]);
}
