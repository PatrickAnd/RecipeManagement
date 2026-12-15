using RecipeManagement.Console.Formatting;
using RecipeManagement.Console.Interaction;
using RecipeManagement.Library;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Console.Menus;

internal sealed class CategoryMenu(
    ICategoryService categories, ConsolePrompt prompt, RecipeFormatter formatter, Session session)
{
    public static IReadOnlyList<MenuAction<CategoryMenu>> Actions { get; } =
    [
        new("Kategorie hinzufügen", "Kategorie konnte nicht erstellt werden", menu => menu.CreateAsync()),
        new("Alle Kategorien anzeigen", "Kategorien konnten nicht abgerufen werden", menu => menu.ShowAllAsync()),
        new("Kategorie nach Namen anzeigen", "Kategorie konnte nicht abgerufen werden", menu => menu.ShowByNameAsync()),
        new("Selbst angelegte Kategorie bearbeiten", "Kategorie konnte nicht aktualisiert werden", menu => menu.UpdateAsync()),
        new("Selbst angelegte Kategorie löschen", "Kategorie konnte nicht gelöscht werden", menu => menu.DeleteAsync())
    ];

    private async Task CreateAsync()
    {
        var created = await categories.CreateAsync(session.User, ReadDetails());
        prompt.WriteLine($"Kategorie '{created.Name}' wurde erstellt.");
    }

    private async Task ShowAllAsync()
    {
        var all = await categories.GetAllAsync(session.User);
        prompt.WriteList(all, "Es sind noch keine Kategorien vorhanden.", formatter.Describe);
    }

    private async Task ShowByNameAsync()
    {
        var name = prompt.ReadText("Kategoriename: ");
        var category = await categories.GetByNameAsync(session.User, name);
        prompt.WriteLine(category is null
            ? $"Keine Kategorie mit dem Namen '{name}' gefunden."
            : formatter.Describe(category));
    }

    private async Task UpdateAsync()
    {
        var category = await ChooseAsync();
        if (category is null)
            return;

        var updated = await categories.UpdateAsync(session.User, category.Id, ReadDetails());
        prompt.WriteLine($"Kategorie '{updated.Name}' wurde aktualisiert.");
    }

    private async Task DeleteAsync()
    {
        var category = await ChooseAsync();
        if (category is null)
            return;

        await categories.DeleteAsync(session.User, category.Id);
        prompt.WriteLine($"Kategorie '{category.Name}' wurde gelöscht.");
    }

    private async Task<CategoryDto?> ChooseAsync()
    {
        var all = await categories.GetAllAsync(session.User);
        var own = all.Where(c => c.Owner.Id == session.User.Id).ToList();
        return prompt.Choose(own, "Selbst angelegte Kategorie", c => c.Name);
    }

    private CreateCategoryDto ReadDetails()
    {
        var name = prompt.ReadText("Kategoriename: ");
        var description = prompt.ReadText("Beschreibung: ");
        return new CreateCategoryDto { Name = name, Description = description };
    }
}
