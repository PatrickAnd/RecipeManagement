using RecipeManagement.Console.Formatting;
using RecipeManagement.Console.Interaction;
using RecipeManagement.Library;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Console.Menus;

/// <summary>Menü der globalen Zutatenliste.</summary>
internal sealed class IngredientMenu(
    IIngredientService ingredients, ConsolePrompt prompt, RecipeFormatter formatter, Session session)
{
    public static IReadOnlyList<MenuAction<IngredientMenu>> Actions { get; } =
    [
        new("Zutat hinzufügen", "Zutat konnte nicht erstellt werden", menu => menu.CreateAsync()),
        new("Alle Zutaten anzeigen", "Zutaten konnten nicht abgerufen werden", menu => menu.ShowAllAsync()),
        new("Zutat nach Namen anzeigen", "Zutat konnte nicht abgerufen werden", menu => menu.ShowByNameAsync())
    ];

    private async Task CreateAsync()
    {
        var name = prompt.ReadText("Zutatenname: ");
        var description = prompt.ReadText("Beschreibung: ");

        var ingredient = await ingredients.CreateAsync(session.UserId,
            new CreateIngredientDto { Name = name, Description = description });
        prompt.WriteLine($"Zutat '{ingredient.Name}' wurde erstellt.");
    }

    private async Task ShowAllAsync()
    {
        var all = await ingredients.GetAllAsync(session.UserId);
        prompt.WriteList(all, "Es sind noch keine Zutaten vorhanden.", i => formatter.Describe(i.Name, i.Description));
    }

    private async Task ShowByNameAsync()
    {
        var name = prompt.ReadText("Zutatenname: ");
        var ingredient = await ingredients.GetByNameAsync(session.UserId, name);
        prompt.WriteLine(ingredient is null
            ? $"Keine Zutat mit dem Namen '{name}' gefunden."
            : formatter.Describe(ingredient.Name, ingredient.Description));
    }
}
