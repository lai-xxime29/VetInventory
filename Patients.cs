namespace VetInventory;

public class Patients(Store store)
{
    public void ShowMenu() => Ui.Menu("PATIENT MANAGEMENT",
        ("Register owner / add pet", Register),
        ("View all patients", ViewAll),
        ("Edit information", Edit));

    private void Register()
    {
        var name = Ui.Text("Owner name");
        var owner = store.Owners.Find(o => o.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        var isNew = owner is null;
        owner ??= new Owner { Name = name, Contact = Ui.Text("Contact number") };
        owner.Pets.Add(new Pet { Name = Ui.Text("Pet name"), Species = Ui.Text("Species"), Age = Ui.Int("Age") });
        if (isNew) store.Owners.Add(owner);
        store.Save();
        Ui.Pause("Saved.");
    }

    private void ViewAll()
    {
        var rows = store.Owners.SelectMany(o => o.Pets.Select(p => (Owner: o, Pet: p)));
        Ui.Table(rows, ["Owner", "Contact", "Pet", "Species", "Age"],
            r => [r.Owner.Name, r.Owner.Contact, r.Pet.Name, r.Pet.Species, r.Pet.Age]);
        Ui.Pause();
    }

    private void Edit()
    {
        var i = Ui.Pick("Select owner", store.Owners, o => o.Name);
        if (i < 0) return;
        var owner = store.Owners[i];
        Ui.Menu($"EDIT {owner.Name}",
            ("Contact number", () => { owner.Contact = Ui.Text("New contact number"); store.Save(); }),
            ("Pet name or age", () => EditPet(owner)));
    }

    private void EditPet(Owner owner)
    {
        var i = Ui.Pick("Select pet", owner.Pets, p => $"{p.Name} ({p.Species}, {p.Age})");
        if (i < 0) return;
        var pet = owner.Pets[i];
        pet.Name = Ui.Text("Pet name");
        pet.Age = Ui.Int("Age");
        store.Save();
    }
}
