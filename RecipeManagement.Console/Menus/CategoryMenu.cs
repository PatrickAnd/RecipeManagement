using RecipeManagement.Console.Formatting;
using RecipeManagement.Console.Interaction;
using RecipeManagement.Library;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Console.Menus;

internal sealed class CategoryMenu(
    ICategoryService categories, Session session)
{
    public static IReadOnlyList<MenuAction<CategoryMenu>> Actions { get; } =
    [
        new("Kategorie hinzufügen", "Kategorie konnte nicht erstellt werden", menu => menu.CreateAsync()),
        new("Alle Kategorien anzeigen", "Kategorien konnten nicht abgerufen werden", menu => menu.ShowAllAsync()),
        new("Kategorie nach Namen anzeigen", "Kategorie konnte nicht abgerufen werden", menu => menu.ShowByNameAsync()),
        new("Kategorie bearbeiten", "Kategorie konnte nicht aktualisiert werden", menu => menu.UpdateAsync()),
        new("Kategorie löschen", "Kategorie konnte nicht gelöscht werden", menu => menu.DeleteAsync())
    ];

    private async Task CreateAsync()
    {
        var created = await categories.CreateAsync(session.User, ReadDetails());
        ConsolePrompt.WriteLine($"Kategorie '{created.Name}' wurde erstellt.");
    }

    private async Task ShowAllAsync()
    {
        var all = await categories.GetAllAsync(session.User);
        ConsolePrompt.WriteList(all, "Es sind noch keine Kategorien vorhanden.", RecipeFormatter.Describe);
    }

    private async Task ShowByNameAsync()
    {
        var name = ConsolePrompt.ReadText("Kategoriename: ");
        var category = await categories.GetByNameAsync(session.User, name);
        ConsolePrompt.WriteLine(category is null
            ? $"Keine Kategorie mit dem Namen '{name}' gefunden."
            : RecipeFormatter.Describe(category));
    }

    private async Task UpdateAsync()
    {
        var category = await ChooseAsync();
        if (category is null)
            return;

        var updated = await categories.UpdateAsync(session.User, category.Id, ReadDetails());
        ConsolePrompt.WriteLine($"Kategorie '{updated.Name}' wurde aktualisiert.");
    }

    private async Task DeleteAsync()
    {
        var category = await ChooseAsync();
        if (category is null)
            return;

        await categories.DeleteAsync(session.User, category.Id);
        ConsolePrompt.WriteLine($"Kategorie '{category.Name}' wurde gelöscht.");
    }

    private async Task<CategoryDto?> ChooseAsync() =>
        ConsolePrompt.Choose(await categories.GetAllAsync(session.User), "Kategorie", RecipeFormatter.Describe);

    private static CreateCategoryDto ReadDetails()
    {
        var name = ConsolePrompt.ReadText("Kategoriename: ");
        var description = ConsolePrompt.ReadText("Beschreibung: ");
        return new CreateCategoryDto { Name = name, Description = description };
    }
}
