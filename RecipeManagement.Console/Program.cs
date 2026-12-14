using Microsoft.Extensions.DependencyInjection;
using RecipeManagement.Library;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.DependencyInjection;
using RecipeManagement.Library.Exceptions;
using System.Globalization;

const string OptionIngredients = "1";
const string OptionCategories = "2";
const string OptionRecipes = "3";
const string OptionAdmin = "4";
const string OptionBack = "0";

const string OptionAdminCreateUser = "1";
const string OptionAdminDeleteUser = "2";

const string OptionCreateIngredient = "1";
const string OptionViewIngredients = "2";
const string OptionFindIngredient = "3";

const string OptionCreateCategory = "1";
const string OptionViewCategories = "2";
const string OptionViewCategoryByName = "3";
const string OptionUpdateCategory = "4";
const string OptionDeleteCategory = "5";

const string OptionCreateRecipe = "1";
const string OptionViewRecipe = "2";
const string OptionViewRecipeByName = "3";
const string OptionUpdateRecipe = "4";
const string OptionDeleteRecipe = "5";
const string OptionViewAllRecipes = "6";
const string OptionViewRecipesByCategory = "7";
const string OptionViewRecipesByIngredient = "8";
const string OptionToggleFavorite = "9";
const string OptionViewFavoriteRecipes = "10";

var databasePath = args.Length > 0
    ? Path.GetFullPath(args[0])
    : Path.Combine(Environment.CurrentDirectory, "recipes.db");
var databaseDirectory = Path.GetDirectoryName(databasePath);
if (!string.IsNullOrEmpty(databaseDirectory))
    Directory.CreateDirectory(databaseDirectory);
var connectionString = $"Data Source={databasePath}";

var services = new ServiceCollection();
services.AddRecipeManagement(o => o.ConnectionString = connectionString);
using var serviceProvider = services.BuildServiceProvider();
await using var scope = serviceProvider.CreateAsyncScope();

var provider = scope.ServiceProvider;
var databaseInitializer = provider.GetRequiredService<IDatabaseInitializer>();
var api = new LibraryApi(
    provider.GetRequiredService<IUserService>(),
    provider.GetRequiredService<IIngredientService>(),
    provider.GetRequiredService<ICategoryService>(),
    provider.GetRequiredService<IRecipeService>());
await databaseInitializer.InitializeAsync();

Console.WriteLine("Rezeptverwaltung – Konsole");
Console.Write("Benutzername: ");
var username = Console.ReadLine() ?? string.Empty;

UserDto user;
try
{
    user = await api.Users.GetByUsernameAsync(username);
}
catch (NotFoundException)
{
    Console.WriteLine($"Benutzer '{username}' ist nicht registriert. Zugriff verweigert.");
    return;
}

Console.WriteLine($"Angemeldet als {user.Username}");

while (true)
{
    Console.WriteLine();
    Console.WriteLine($"{OptionIngredients}. Zutaten");
    Console.WriteLine($"{OptionCategories}. Kategorien");
    Console.WriteLine($"{OptionRecipes}. Rezepte");
    Console.WriteLine($"{OptionAdmin}. Admin");
    Console.WriteLine($"{OptionBack}. Beenden");
    Console.Write("Bereich auswählen: ");

    switch (Console.ReadLine() ?? OptionBack)
    {
        case OptionIngredients:
            await ShowIngredientMenuAsync(api, user.Id);
            break;
        case OptionCategories:
            await ShowCategoryMenuAsync(api, user.Id);
            break;
        case OptionRecipes:
            await ShowRecipeMenuAsync(api, user.Id);
            break;
        case OptionAdmin:
            if (await ShowAdminMenuAsync(api, user.Id))
                return;
            break;
        case OptionBack:
            return;
        default:
            Console.WriteLine("Bitte eine angezeigte Option auswählen.");
            break;
    }
}

// ---------------------------------------------------------------- Admin

static async Task<bool> ShowAdminMenuAsync(LibraryApi api, Guid currentUserId)
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine($"{OptionAdminCreateUser}. Benutzer hinzufügen");
        Console.WriteLine($"{OptionAdminDeleteUser}. Benutzer löschen");
        Console.WriteLine($"{OptionBack}. Zurück zum Hauptmenü");
        Console.Write("Adminoption auswählen: ");

        switch (Console.ReadLine() ?? OptionBack)
        {
            case OptionAdminCreateUser:
                await CreateUserAsync(api);
                break;
            case OptionAdminDeleteUser:
                if (await DeleteUserAsync(api, currentUserId))
                    return true;
                break;
            case OptionBack:
                return false;
            default:
                Console.WriteLine("Bitte eine angezeigte Option auswählen.");
                break;
        }
    }
}

static async Task CreateUserAsync(LibraryApi api)
{
    Console.Write("Neuer Benutzername: ");
    var username = Console.ReadLine() ?? string.Empty;

    await RunAsync("Benutzer konnte nicht angelegt werden", async () =>
    {
        var user = await api.Users.CreateAsync(username);
        Console.WriteLine($"Benutzer '{user.Username}' wurde angelegt.");
    });
}

static async Task<bool> DeleteUserAsync(LibraryApi api, Guid currentUserId)
{
    var ownAccountDeleted = false;
    await RunAsync("Benutzer konnte nicht gelöscht werden", async () =>
    {
        var users = await api.Users.GetAllAsync(currentUserId);
        var target = Choose(users, "Zu löschenden Benutzer", u => u.Username);
        if (target is null)
            return;

        await api.Users.DeleteAsync(currentUserId, target.Id);
        Console.WriteLine($"Benutzer '{target.Username}' wurde gelöscht.");

        if (target.Id == currentUserId)
        {
            Console.WriteLine("Das eigene Benutzerkonto wurde gelöscht. Die Anwendung wird beendet.");
            ownAccountDeleted = true;
        }
    });

    return ownAccountDeleted;
}

// ---------------------------------------------------------------- Zutaten

static async Task ShowIngredientMenuAsync(LibraryApi api, Guid userId)
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine($"{OptionCreateIngredient}. Zutat hinzufügen");
        Console.WriteLine($"{OptionViewIngredients}. Alle Zutaten anzeigen");
        Console.WriteLine($"{OptionFindIngredient}. Zutat nach Namen anzeigen");
        Console.WriteLine($"{OptionBack}. Zurück zum Hauptmenü");
        Console.Write("Zutatenoption auswählen: ");

        switch (Console.ReadLine() ?? OptionBack)
        {
            case OptionCreateIngredient:
                await CreateIngredientAsync(api, userId);
                break;
            case OptionViewIngredients:
                await ViewIngredientsAsync(api, userId);
                break;
            case OptionFindIngredient:
                await ViewIngredientByNameAsync(api, userId);
                break;
            case OptionBack:
                return;
            default:
                Console.WriteLine("Bitte eine angezeigte Option auswählen.");
                break;
        }
    }
}

static async Task CreateIngredientAsync(LibraryApi api, Guid userId)
{
    Console.Write("Zutatenname: ");
    var name = Console.ReadLine() ?? string.Empty;
    Console.Write("Beschreibung: ");
    var description = Console.ReadLine() ?? string.Empty;

    await RunAsync("Zutat konnte nicht erstellt werden", async () =>
    {
        var ingredient = await api.Ingredients.CreateAsync(userId, new CreateIngredientDto
        {
            Name = name,
            Description = description
        });
        Console.WriteLine($"Zutat '{ingredient.Name}' wurde erstellt.");
    });
}

static async Task ViewIngredientsAsync(LibraryApi api, Guid userId) =>
    await RunAsync("Zutaten konnten nicht abgerufen werden", async () =>
    {
        var ingredients = await api.Ingredients.GetAllAsync(userId);
        DisplayList(ingredients, "Es sind noch keine Zutaten vorhanden.", i => Describe(i.Name, i.Description));
    });

static async Task ViewIngredientByNameAsync(LibraryApi api, Guid userId)
{
    Console.Write("Zutatenname: ");
    var name = Console.ReadLine() ?? string.Empty;

    await RunAsync("Zutat konnte nicht abgerufen werden", async () =>
    {
        var ingredient = await api.Ingredients.GetByNameAsync(userId, name);
        Console.WriteLine(ingredient is null
            ? $"Keine Zutat mit dem Namen '{name}' gefunden."
            : Describe(ingredient.Name, ingredient.Description));
    });
}

// ---------------------------------------------------------------- Kategorien

static async Task ShowCategoryMenuAsync(LibraryApi api, Guid userId)
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine($"{OptionCreateCategory}. Kategorie hinzufügen");
        Console.WriteLine($"{OptionViewCategories}. Eigene Kategorien anzeigen");
        Console.WriteLine($"{OptionViewCategoryByName}. Kategorie nach Namen anzeigen");
        Console.WriteLine($"{OptionUpdateCategory}. Kategorie bearbeiten");
        Console.WriteLine($"{OptionDeleteCategory}. Kategorie löschen");
        Console.WriteLine($"{OptionBack}. Zurück zum Hauptmenü");
        Console.Write("Kategorienoption auswählen: ");

        switch (Console.ReadLine() ?? OptionBack)
        {
            case OptionCreateCategory:
                await CreateCategoryAsync(api, userId);
                break;
            case OptionViewCategories:
                await ViewCategoriesAsync(api, userId);
                break;
            case OptionViewCategoryByName:
                await ViewCategoryByNameAsync(api, userId);
                break;
            case OptionUpdateCategory:
                await UpdateCategoryAsync(api, userId);
                break;
            case OptionDeleteCategory:
                await DeleteCategoryAsync(api, userId);
                break;
            case OptionBack:
                return;
            default:
                Console.WriteLine("Bitte eine angezeigte Option auswählen.");
                break;
        }
    }
}

static async Task CreateCategoryAsync(LibraryApi api, Guid userId)
{
    var category = ReadCategoryDetails();

    await RunAsync("Kategorie konnte nicht erstellt werden", async () =>
    {
        var created = await api.Categories.CreateAsync(userId, category);
        Console.WriteLine($"Kategorie '{created.Name}' wurde erstellt.");
    });
}

static async Task ViewCategoriesAsync(LibraryApi api, Guid userId) =>
    await RunAsync("Kategorien konnten nicht abgerufen werden", async () =>
    {
        var categories = await api.Categories.GetAllAsync(userId);
        DisplayList(categories, "Es sind noch keine eigenen Kategorien vorhanden.", c => Describe(c.Name, c.Description));
    });

static async Task ViewCategoryByNameAsync(LibraryApi api, Guid userId)
{
    Console.Write("Kategoriename: ");
    var name = Console.ReadLine() ?? string.Empty;

    await RunAsync("Kategorie konnte nicht abgerufen werden", async () =>
    {
        var category = await api.Categories.GetByNameAsync(userId, name);
        Console.WriteLine(category is null
            ? $"Keine Kategorie mit dem Namen '{name}' gefunden."
            : Describe(category.Name, category.Description));
    });
}

static async Task UpdateCategoryAsync(LibraryApi api, Guid userId) =>
    await RunAsync("Kategorie konnte nicht aktualisiert werden", async () =>
    {
        var categories = await api.Categories.GetAllAsync(userId);
        var category = Choose(categories, "Kategorie", c => c.Name);
        if (category is null)
            return;

        var updated = await api.Categories.UpdateAsync(userId, category.Id, ReadCategoryDetails());
        Console.WriteLine($"Kategorie '{updated.Name}' wurde aktualisiert.");
    });

static async Task DeleteCategoryAsync(LibraryApi api, Guid userId) =>
    await RunAsync("Kategorie konnte nicht gelöscht werden", async () =>
    {
        var categories = await api.Categories.GetAllAsync(userId);
        var category = Choose(categories, "Kategorie", c => c.Name);
        if (category is null)
            return;

        await api.Categories.DeleteAsync(userId, category.Id);
        Console.WriteLine($"Kategorie '{category.Name}' wurde gelöscht.");
    });

static CreateCategoryDto ReadCategoryDetails()
{
    Console.Write("Kategoriename: ");
    var name = Console.ReadLine() ?? string.Empty;
    Console.Write("Beschreibung: ");
    var description = Console.ReadLine() ?? string.Empty;

    return new CreateCategoryDto { Name = name, Description = description };
}

// ---------------------------------------------------------------- Rezepte

static async Task ShowRecipeMenuAsync(LibraryApi api, Guid userId)
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine($"{OptionCreateRecipe}. Rezept erstellen");
        Console.WriteLine($"{OptionViewRecipe}. Rezept anzeigen");
        Console.WriteLine($"{OptionViewRecipeByName}. Rezept nach Namen anzeigen");
        Console.WriteLine($"{OptionUpdateRecipe}. Rezept bearbeiten");
        Console.WriteLine($"{OptionDeleteRecipe}. Rezept löschen");
        Console.WriteLine($"{OptionViewAllRecipes}. Alle Rezepte eines Kontos anzeigen");
        Console.WriteLine($"{OptionViewRecipesByCategory}. Rezepte nach Kategorie anzeigen");
        Console.WriteLine($"{OptionViewRecipesByIngredient}. Rezepte nach Zutat anzeigen");
        Console.WriteLine($"{OptionToggleFavorite}. Favorit markieren oder entfernen");
        Console.WriteLine($"{OptionViewFavoriteRecipes}. Favoriten anzeigen");
        Console.WriteLine($"{OptionBack}. Zurück zum Hauptmenü");
        Console.Write("Rezeptoption auswählen: ");

        switch (Console.ReadLine() ?? OptionBack)
        {
            case OptionCreateRecipe:
                await CreateRecipeAsync(api, userId);
                break;
            case OptionViewRecipe:
                await ViewRecipeAsync(api, userId);
                break;
            case OptionViewRecipeByName:
                await ViewRecipeByNameAsync(api, userId);
                break;
            case OptionUpdateRecipe:
                await UpdateRecipeAsync(api, userId);
                break;
            case OptionDeleteRecipe:
                await DeleteRecipeAsync(api, userId);
                break;
            case OptionViewAllRecipes:
                await ViewAllRecipesAsync(api, userId);
                break;
            case OptionViewRecipesByCategory:
                await ViewRecipesByCategoryAsync(api, userId);
                break;
            case OptionViewRecipesByIngredient:
                await ViewRecipesByIngredientAsync(api, userId);
                break;
            case OptionToggleFavorite:
                await ToggleFavoriteAsync(api, userId);
                break;
            case OptionViewFavoriteRecipes:
                await ViewFavoriteRecipesAsync(api, userId);
                break;
            case OptionBack:
                return;
            default:
                Console.WriteLine("Bitte eine angezeigte Option auswählen.");
                break;
        }
    }
}

static async Task CreateRecipeAsync(LibraryApi api, Guid userId) =>
    await RunAsync("Rezept konnte nicht erstellt werden", async () =>
    {
        var recipe = await ReadRecipeDetailsAsync(api, userId);
        if (recipe is null)
            return;

        var created = await api.Recipes.CreateAsync(userId, recipe);
        Console.WriteLine($"Rezept '{created.Name}' wurde erstellt.");
    });

static async Task ViewRecipeAsync(LibraryApi api, Guid userId) =>
    await RunAsync("Rezept konnte nicht abgerufen werden", async () =>
    {
        var recipe = await ChooseRecipeAsync(api, userId, await ChooseOwnerAsync(api, userId));
        if (recipe is null)
            return;

        DisplayRecipe(await api.Recipes.GetByIdAsync(userId, recipe.Id));
    });

static async Task ViewRecipeByNameAsync(LibraryApi api, Guid userId)
{
    Console.Write("Rezeptname: ");
    var name = Console.ReadLine() ?? string.Empty;

    await RunAsync("Rezept konnte nicht abgerufen werden", async () =>
    {
        var recipe = await api.Recipes.GetByNameAsync(userId, name);
        if (recipe is null)
            Console.WriteLine($"Kein Rezept mit dem Namen '{name}' gefunden.");
        else
            DisplayRecipe(recipe);
    });
}

static async Task UpdateRecipeAsync(LibraryApi api, Guid userId) =>
    await RunAsync("Rezept konnte nicht aktualisiert werden", async () =>
    {
        var existing = await ChooseRecipeAsync(api, userId, ownerId: userId);
        if (existing is null)
            return;

        var recipe = await ReadRecipeDetailsAsync(api, userId);
        if (recipe is null)
            return;

        var updated = await api.Recipes.UpdateAsync(userId, existing.Id, recipe);
        Console.WriteLine($"Rezept '{updated.Name}' wurde aktualisiert.");
    });

static async Task DeleteRecipeAsync(LibraryApi api, Guid userId) =>
    await RunAsync("Rezept konnte nicht gelöscht werden", async () =>
    {
        var recipe = await ChooseRecipeAsync(api, userId, ownerId: userId);
        if (recipe is null)
            return;

        await api.Recipes.DeleteAsync(userId, recipe.Id);
        Console.WriteLine($"Rezept '{recipe.Name}' wurde gelöscht.");
    });

static async Task ViewAllRecipesAsync(LibraryApi api, Guid userId) =>
    await RunAsync("Rezepte konnten nicht abgerufen werden", async () =>
    {
        var ownerId = await ChooseOwnerAsync(api, userId);
        if (ownerId is null)
            return;

        var recipes = await api.Recipes.GetAllAsync(userId, ownerId);
        DisplayRecipes(recipes, "Für dieses Konto wurden keine Rezepte gefunden.");
    });

static async Task ViewRecipesByCategoryAsync(LibraryApi api, Guid userId) =>
    await RunAsync("Rezepte konnten nicht abgerufen werden", async () =>
    {
        var ownerId = await ChooseOwnerAsync(api, userId);
        if (ownerId is null)
            return;

        var categories = await api.Categories.GetAllAsync(userId, ownerId);
        var category = Choose(categories, "Kategorie", c => c.Name);
        if (category is null)
            return;

        var recipes = await api.Recipes.GetByCategoryAsync(userId, category.Id);
        DisplayRecipes(recipes, "Für diese Kategorie wurden keine Rezepte gefunden.");
    });

static async Task ViewRecipesByIngredientAsync(LibraryApi api, Guid userId) =>
    await RunAsync("Rezepte konnten nicht abgerufen werden", async () =>
    {
        var ingredients = await api.Ingredients.GetAllAsync(userId);
        var ingredient = Choose(ingredients, "Zutat", i => i.Name);
        if (ingredient is null)
            return;

        var ownerId = await ChooseOwnerAsync(api, userId);
        if (ownerId is null)
            return;

        var recipes = await api.Recipes.GetByIngredientAsync(userId, ingredient.Id, ownerId);
        DisplayRecipes(recipes, "Für diese Zutat wurden keine Rezepte gefunden.");
    });

static async Task ToggleFavoriteAsync(LibraryApi api, Guid userId) =>
    await RunAsync("Favoritenstatus konnte nicht geändert werden", async () =>
    {
        var recipe = await ChooseRecipeAsync(api, userId, await ChooseOwnerAsync(api, userId));
        if (recipe is null)
            return;

        var isFavorite = await api.Recipes.ToggleFavoriteAsync(userId, recipe.Id);
        Console.WriteLine(isFavorite
            ? $"Rezept '{recipe.Name}' ist jetzt ein Favorit."
            : $"Rezept '{recipe.Name}' ist kein Favorit mehr.");
    });

static async Task ViewFavoriteRecipesAsync(LibraryApi api, Guid userId) =>
    await RunAsync("Favoriten konnten nicht abgerufen werden", async () =>
    {
        var recipes = await api.Recipes.GetFavoriteRecipesAsync(userId);
        DisplayRecipes(recipes, "Es wurden keine Favoriten gefunden.");
    });

static async Task<Guid?> ChooseOwnerAsync(LibraryApi api, Guid userId)
{
    var users = await api.Users.GetAllAsync(userId);
    var owner = Choose(users, "Konto", u => u.Id == userId ? $"{u.Username} (eigenes Konto)" : u.Username);
    return owner?.Id;
}

static async Task<RecipeDto?> ChooseRecipeAsync(LibraryApi api, Guid userId, Guid? ownerId)
{
    if (ownerId is null)
        return null;

    var recipes = await api.Recipes.GetAllAsync(userId, ownerId);
    return Choose(recipes, "Rezept", r => r.Name);
}

static async Task<CreateRecipeDto?> ReadRecipeDetailsAsync(LibraryApi api, Guid userId)
{
    var categories = await api.Categories.GetAllAsync(userId);
    var ingredients = await api.Ingredients.GetAllAsync(userId);

    Console.Write("Rezeptname: ");
    var name = Console.ReadLine() ?? string.Empty;
    Console.Write("Beschreibung: ");
    var description = Console.ReadLine() ?? string.Empty;

    var chosenCategories = ChooseMany(categories, "Kategorien", c => c.Name);
    if (chosenCategories is null)
        return null;

    var recipeIngredients = ReadRecipeIngredients(ingredients);
    if (recipeIngredients is null)
        return null;

    var preparationSteps = ReadLines("Zubereitungsschritt");

    return new CreateRecipeDto
    {
        Name = name,
        Description = description,
        Categories = [.. chosenCategories.Select(c => c.Id)],
        RecipeIngredients = recipeIngredients,
        PreparationSteps = preparationSteps
    };
}

static List<CreateRecipeIngredientDto>? ReadRecipeIngredients(IReadOnlyList<IngredientDto> ingredients)
{
    var units = Enum.GetValues<UnitDto>();
    var recipeIngredients = new List<CreateRecipeIngredientDto>();

    Console.WriteLine("Zutaten:");
    PrintNumbered(ingredients, i => i.Name);
    while (true)
    {
        Console.Write($"Zutat {recipeIngredients.Count + 1} (Nummer, leer lassen, um abzuschließen): ");
        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
            return recipeIngredients;

        if (!TryParseNumber(input, ingredients.Count, out var ingredientIndex))
        {
            Console.WriteLine("Bitte eine angezeigte Nummer eingeben.");
            return null;
        }

        Console.Write("Menge: ");
        if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.CurrentCulture, out var quantity))
        {
            Console.WriteLine("Bitte eine Zahl als Menge eingeben.");
            return null;
        }

        Console.WriteLine("Einheiten:");
        PrintNumbered(units, UnitName);
        Console.Write("Einheit auswählen: ");
        if (!TryParseNumber(Console.ReadLine(), units.Length, out var unitIndex))
        {
            Console.WriteLine("Bitte eine angezeigte Einheit auswählen.");
            return null;
        }

        recipeIngredients.Add(new CreateRecipeIngredientDto
        {
            Ingredient = ingredients[ingredientIndex].Id,
            Quantity = quantity,
            Unit = units[unitIndex]
        });
    }
}

static List<string> ReadLines(string label)
{
    var lines = new List<string>();
    while (true)
    {
        Console.Write($"{label} {lines.Count + 1} (leer lassen, um abzuschließen): ");
        var line = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(line))
            return lines;

        lines.Add(line);
    }
}

// ---------------------------------------------------------------- Auswahl und Anzeige

static T? Choose<T>(IReadOnlyList<T> items, string label, Func<T, string> describe) where T : class
{
    if (items.Count == 0)
    {
        Console.WriteLine($"Keine Auswahl möglich: Es ist kein Eintrag für '{label}' vorhanden.");
        return null;
    }

    PrintNumbered(items, describe);
    Console.Write($"{label} auswählen (Nummer): ");
    if (TryParseNumber(Console.ReadLine(), items.Count, out var index))
        return items[index];

    Console.WriteLine("Bitte eine angezeigte Nummer eingeben.");
    return null;
}

static List<T>? ChooseMany<T>(IReadOnlyList<T> items, string label, Func<T, string> describe)
{
    Console.WriteLine($"{label}:");
    PrintNumbered(items, describe);
    Console.Write($"{label} auswählen (Nummern durch Komma getrennt): ");
    var parts = (Console.ReadLine() ?? string.Empty)
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    var chosen = new List<T>();
    foreach (var part in parts)
    {
        if (!TryParseNumber(part, items.Count, out var index))
        {
            Console.WriteLine($"'{part}' ist keine angezeigte Nummer.");
            return null;
        }

        chosen.Add(items[index]);
    }

    return chosen;
}

static void PrintNumbered<T>(IReadOnlyList<T> items, Func<T, string> describe)
{
    for (var index = 0; index < items.Count; index++)
        Console.WriteLine($"  {index + 1}) {describe(items[index])}");
}

static bool TryParseNumber(string? input, int count, out int index)
{
    index = -1;
    if (!int.TryParse(input, out var number) || number < 1 || number > count)
        return false;

    index = number - 1;
    return true;
}

static void DisplayList<T>(IReadOnlyList<T> items, string emptyMessage, Func<T, string> describe)
{
    if (items.Count == 0)
        Console.WriteLine(emptyMessage);

    foreach (var item in items)
        Console.WriteLine($"- {describe(item)}");
}

static string Describe(string name, string description) =>
    string.IsNullOrEmpty(description) ? name : $"{name}: {description}";

static void DisplayRecipes(IReadOnlyList<RecipeDto> recipes, string emptyMessage)
{
    if (recipes.Count == 0)
    {
        Console.WriteLine(emptyMessage);
        return;
    }

    foreach (var recipe in recipes)
    {
        DisplayRecipe(recipe);
        Console.WriteLine();
    }
}

static void DisplayRecipe(RecipeDto recipe)
{
    Console.WriteLine($"\n{Describe(recipe.Name, recipe.Description)}");
    Console.WriteLine($"Kategorien: {string.Join(", ", recipe.Categories.Select(c => c.Name))}");

    Console.WriteLine("Zutaten:");
    foreach (var ingredient in recipe.RecipeIngredients)
        Console.WriteLine($"- {ingredient.Ingredient.Name}: {ingredient.Quantity} {UnitName(ingredient.Unit)}");

    Console.WriteLine("Zubereitung:");
    for (var index = 0; index < recipe.PreparationSteps.Count; index++)
        Console.WriteLine($"{index + 1}. {recipe.PreparationSteps[index]}");
}

static string UnitName(UnitDto unit) => unit switch
{
    UnitDto.Gram => "Gramm",
    UnitDto.Kilogram => "Kilogramm",
    UnitDto.Milliliter => "Milliliter",
    UnitDto.Liter => "Liter",
    UnitDto.Teaspoon => "Teelöffel",
    UnitDto.Tablespoon => "Esslöffel",
    UnitDto.Piece => "Stück",
    _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, "Unbekannte Einheit.")
};

// Expected library errors are shown to the user; anything else is a bug and ends the program.
static async Task RunAsync(string failureMessage, Func<Task> action)
{
    try
    {
        await action();
    }
    catch (Exception exception) when (exception is RecipeManagementException or ArgumentException)
    {
        Console.WriteLine($"{failureMessage}: {exception.Message}");
    }
}

/// <summary>Bündelt die öffentlichen Services der Bibliothek, die die Konsole verwendet.</summary>
internal sealed record LibraryApi(
    IUserService Users,
    IIngredientService Ingredients,
    ICategoryService Categories,
    IRecipeService Recipes);
