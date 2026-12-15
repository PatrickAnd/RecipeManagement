using RecipeManagement.Console.Formatting;
using RecipeManagement.Console.Interaction;
using RecipeManagement.Library;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Console.Menus;

internal sealed class RecipeMenu(
    IRecipeService recipes,
    ICategoryService categories,
    IIngredientService ingredients,
    IUserService users,
    ConsolePrompt prompt,
    RecipeFormatter formatter,
    Session session)
{
    public static IReadOnlyList<MenuAction<RecipeMenu>> Actions { get; } =
    [
        new("Rezept erstellen", "Rezept konnte nicht erstellt werden", menu => menu.CreateAsync()),
        new("Rezept anzeigen", "Rezept konnte nicht abgerufen werden", menu => menu.ShowAsync()),
        new("Rezept nach Namen anzeigen", "Rezept konnte nicht abgerufen werden", menu => menu.ShowByNameAsync()),
        new("Rezept bearbeiten", "Rezept konnte nicht aktualisiert werden", menu => menu.UpdateAsync()),
        new("Rezept löschen", "Rezept konnte nicht gelöscht werden", menu => menu.DeleteAsync()),
        new("Alle Rezepte eines Kontos anzeigen", "Rezepte konnten nicht abgerufen werden", menu => menu.ShowAllAsync()),
        new("Rezepte nach Kategorie anzeigen", "Rezepte konnten nicht abgerufen werden", menu => menu.ShowByCategoryAsync()),
        new("Rezepte nach Zutat anzeigen", "Rezepte konnten nicht abgerufen werden", menu => menu.ShowByIngredientAsync()),
        new("Favorit markieren", "Favorit konnte nicht markiert werden", menu => menu.MarkFavoriteAsync()),
        new("Favorit entfernen", "Favorit konnte nicht entfernt werden", menu => menu.UnmarkFavoriteAsync()),
        new("Favoriten anzeigen", "Favoriten konnten nicht abgerufen werden", menu => menu.ShowFavoritesAsync())
    ];

    private AuthenticatedUser CurrentUser => session.User;

    private async Task CreateAsync()
    {
        var recipe = await ReadDetailsAsync();
        if (recipe is null)
            return;

        var created = await recipes.CreateAsync(CurrentUser, recipe);
        prompt.WriteLine($"Rezept '{created.Name}' wurde erstellt.");
    }

    private async Task ShowAsync()
    {
        var recipe = await ChooseRecipeAsync(await ChooseOwnerAsync());
        if (recipe is null)
            return;

        prompt.WriteLine(formatter.Format(await recipes.GetByIdAsync(CurrentUser, recipe.Id)));
    }

    private async Task ShowByNameAsync()
    {
        var name = prompt.ReadText("Rezeptname: ");
        var recipe = await recipes.GetByNameAsync(CurrentUser, name);
        prompt.WriteLine(recipe is null ? $"Kein Rezept mit dem Namen '{name}' gefunden." : formatter.Format(recipe));
    }

    private async Task UpdateAsync()
    {
        var existing = await ChooseRecipeAsync(CurrentUser.Id);
        if (existing is null)
            return;

        var recipe = await ReadDetailsAsync();
        if (recipe is null)
            return;

        var updated = await recipes.UpdateAsync(CurrentUser, existing.Id, recipe);
        prompt.WriteLine($"Rezept '{updated.Name}' wurde aktualisiert.");
    }

    private async Task DeleteAsync()
    {
        var recipe = await ChooseRecipeAsync(CurrentUser.Id);
        if (recipe is null)
            return;

        await recipes.DeleteAsync(CurrentUser, recipe.Id);
        prompt.WriteLine($"Rezept '{recipe.Name}' wurde gelöscht.");
    }

    private async Task ShowAllAsync()
    {
        var ownerId = await ChooseOwnerAsync();
        if (ownerId is null)
            return;

        WriteRecipes(await recipes.GetAllAsync(CurrentUser, ownerId), "Für dieses Konto wurden keine Rezepte gefunden.");
    }

    private async Task ShowByCategoryAsync()
    {
        var category = prompt.Choose(await categories.GetAllAsync(CurrentUser), "Kategorie", c => c.Name);
        if (category is null)
            return;

        var ownerId = await ChooseOwnerAsync();
        if (ownerId is null)
            return;

        WriteRecipes(await recipes.GetByCategoryAsync(CurrentUser, category.Id, ownerId),
            "Für diese Kategorie wurden keine Rezepte gefunden.");
    }

    private async Task ShowByIngredientAsync()
    {
        var ingredient = prompt.Choose(await ingredients.GetAllAsync(CurrentUser), "Zutat", i => i.Name);
        if (ingredient is null)
            return;

        var ownerId = await ChooseOwnerAsync();
        if (ownerId is null)
            return;

        WriteRecipes(await recipes.GetByIngredientAsync(CurrentUser, ingredient.Id, ownerId),
            "Für diese Zutat wurden keine Rezepte gefunden.");
    }

    private async Task MarkFavoriteAsync()
    {
        var recipe = await ChooseRecipeAsync(await ChooseOwnerAsync());
        if (recipe is null)
            return;

        await recipes.MarkFavoriteAsync(CurrentUser, recipe.Id);
        prompt.WriteLine($"Rezept '{recipe.Name}' ist jetzt ein Favorit.");
    }

    private async Task UnmarkFavoriteAsync()
    {
        var recipe = prompt.Choose(await recipes.GetFavoriteRecipesAsync(CurrentUser), "Favorit", r => r.Name);
        if (recipe is null)
            return;

        await recipes.UnmarkFavoriteAsync(CurrentUser, recipe.Id);
        prompt.WriteLine($"Rezept '{recipe.Name}' ist kein Favorit mehr.");
    }

    private async Task ShowFavoritesAsync() =>
        WriteRecipes(await recipes.GetFavoriteRecipesAsync(CurrentUser), "Es wurden keine Favoriten gefunden.");

    private async Task<Guid?> ChooseOwnerAsync()
    {
        var all = await users.GetAllAsync(CurrentUser);
        var owner = prompt.Choose(all, "Konto", u => u.Id == CurrentUser.Id ? $"{u.Username} (eigenes Konto)" : u.Username);
        return owner?.Id;
    }

    private async Task<RecipeDto?> ChooseRecipeAsync(Guid? ownerId) =>
        ownerId is null ? null : prompt.Choose(await recipes.GetAllAsync(CurrentUser, ownerId), "Rezept", r => r.Name);

    /// <summary>
    /// Liest die Rezeptdaten; <see langword="null"/> bedeutet, dass die Eingabe wegen eines ungültigen Werts
    /// abgebrochen wurde. Pflichtangaben wie mindestens eine Zutat prüft die Bibliothek.
    /// </summary>
    private async Task<CreateRecipeDto?> ReadDetailsAsync()
    {
        var allCategories = await categories.GetAllAsync(CurrentUser);
        var allIngredients = await ingredients.GetAllAsync(CurrentUser);

        var name = prompt.ReadText("Rezeptname: ");
        var description = prompt.ReadText("Beschreibung: ");

        var chosenCategories = prompt.ChooseMany(allCategories, "Kategorien", c => c.Name);
        if (chosenCategories is null)
            return null;

        var recipeIngredients = ReadRecipeIngredients(allIngredients);
        if (recipeIngredients is null)
            return null;

        return new CreateRecipeDto
        {
            Name = name,
            Description = description,
            Categories = [.. chosenCategories.Select(c => c.Id)],
            RecipeIngredients = recipeIngredients,
            PreparationSteps = prompt.ReadLines("Zubereitungsschritt")
        };
    }

    /// <summary>
    /// Liest Zutaten bis zu einer leeren Eingabe. Eine ungültige Nummer, Menge oder Einheit bricht mit
    /// <see langword="null"/> ab.
    /// </summary>
    private List<CreateRecipeIngredientDto>? ReadRecipeIngredients(IReadOnlyList<IngredientDto> available)
    {
        var units = Enum.GetValues<UnitDto>();
        var recipeIngredients = new List<CreateRecipeIngredientDto>();

        prompt.WriteLine("Zutaten:");
        prompt.WriteNumbered(available, i => i.Name);
        while (true)
        {
            var input = prompt.ReadLine($"Zutat {recipeIngredients.Count + 1} (Nummer, leer lassen, um abzuschließen): ");
            if (string.IsNullOrWhiteSpace(input))
                return recipeIngredients;

            if (!prompt.TryParseIndex(input, available.Count, out var ingredientIndex))
            {
                prompt.WriteLine("Bitte eine angezeigte Nummer eingeben.");
                return null;
            }

            if (prompt.ReadDecimal("Menge: ") is not { } quantity)
            {
                prompt.WriteLine("Bitte eine Zahl als Menge eingeben.");
                return null;
            }

            prompt.WriteLine("Einheiten:");
            if (prompt.ChooseIndex(units, "Einheit", formatter.UnitName) is not { } unitIndex)
                return null;

            recipeIngredients.Add(new CreateRecipeIngredientDto
            {
                Ingredient = available[ingredientIndex].Id,
                Quantity = quantity,
                Unit = units[unitIndex]
            });
        }
    }

    private void WriteRecipes(IReadOnlyList<RecipeDto> list, string emptyMessage)
    {
        if (list.Count == 0)
        {
            prompt.WriteLine(emptyMessage);
            return;
        }

        foreach (var recipe in list)
        {
            prompt.WriteLine(formatter.Format(recipe));
            prompt.WriteLine();
        }
    }
}
