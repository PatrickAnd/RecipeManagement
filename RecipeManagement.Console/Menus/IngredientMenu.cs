using RecipeManagement.Console.Formatting;
using RecipeManagement.Console.Interaction;
using RecipeManagement.Library;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Console.Menus;

internal sealed class IngredientMenu(IIngredientService ingredients, Session session)
{
    public static IReadOnlyList<MenuAction<IngredientMenu>> Actions { get; } =
    [
        new("Zutat hinzufügen", "Zutat konnte nicht erstellt werden", menu => menu.CreateAsync()),
        new("Alle Zutaten anzeigen", "Zutaten konnten nicht abgerufen werden", menu => menu.ShowAllAsync()),
        new("Zutat nach Namen anzeigen", "Zutat konnte nicht abgerufen werden", menu => menu.ShowByNameAsync())
    ];

    private async Task CreateAsync()
    {
        var name = ConsolePrompt.ReadText("Zutatenname: ");
        var description = ConsolePrompt.ReadText("Beschreibung: ");

        var ingredient = await ingredients.CreateAsync(session.User,
            new CreateIngredientDto { Name = name, Description = description });
        ConsolePrompt.WriteLine($"Zutat '{ingredient.Name}' wurde erstellt.");
    }

    private async Task ShowAllAsync()
    {
        var all = await ingredients.GetAllAsync(session.User);
        ConsolePrompt.WriteList(all, "Es sind noch keine Zutaten vorhanden.", i => RecipeFormatter.Describe(i.Name, i.Description));
    }

    private async Task ShowByNameAsync()
    {
        var name = ConsolePrompt.ReadText("Zutatenname: ");
        var ingredient = await ingredients.GetByNameAsync(session.User, name);
        ConsolePrompt.WriteLine(ingredient is null
            ? $"Keine Zutat mit dem Namen '{name}' gefunden."
            : RecipeFormatter.Describe(ingredient.Name, ingredient.Description));
    }
}
