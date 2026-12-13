using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using RecipeManagement.Library;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.DependencyInjection;
using RecipeManagement.Library.Exceptions;

const string OptionAddIngredient = "1";
const string OptionViewIngredientByName = "2";
const string OptionAddCategory = "3";
const string OptionViewCategoryById = "4";
const string OptionViewCategoryByName = "5";
const string OptionDeleteCategory = "6";
const string OptionUpdateCategory = "7";
const string OptionCreateRecipe = "8";
const string OptionViewRecipeById = "9";
const string OptionViewRecipeByName = "10";
const string OptionUpdateRecipe = "11";
const string OptionDeleteRecipe = "12";
const string OptionViewAllRecipes = "13";
const string OptionExit = "0";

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
var userService = provider.GetRequiredService<IUserService>();
var ingredientService = provider.GetRequiredService<IIngredientService>();
var categoryService = provider.GetRequiredService<ICategoryService>();
var recipeService = provider.GetRequiredService<IRecipeService>();
await databaseInitializer.InitializeAsync();

Console.WriteLine("Rezeptverwaltung – Konsole");
Console.Write("Benutzername: ");
var username = Console.ReadLine()?.Trim();
if (string.IsNullOrWhiteSpace(username))
{
    Console.WriteLine("Zum Fortsetzen oder Anlegen eines Benutzers ist ein Benutzername erforderlich.");
    return;
}

UserDto user;
try
{
    user = await userService.GetByUsernameAsync(username);
    Console.WriteLine($"Vorhandener Benutzer '{user.Username}' wird fortgesetzt.");
}
catch (KeyNotFoundException)
{
    try
    {
        user = await userService.CreateAsync(username);
        Console.WriteLine($"Neuer Benutzer '{user.Username}' wurde angelegt.");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Benutzer konnte nicht angelegt werden: {exception.Message}");
        return;
    }
}

Console.WriteLine($"Angemeldet als {user.Username} ({user.Id})");

while (true)
{
    Console.WriteLine();
    Console.WriteLine($"{OptionAddIngredient}. Zutat hinzufügen");
    Console.WriteLine($"{OptionViewIngredientByName}. Zutat nach Namen anzeigen");
    Console.WriteLine($"{OptionAddCategory}. Kategorie hinzufügen");
    Console.WriteLine($"{OptionViewCategoryById}. Kategorie nach ID anzeigen");
    Console.WriteLine($"{OptionViewCategoryByName}. Kategorie nach Namen anzeigen");
    Console.WriteLine($"{OptionDeleteCategory}. Kategorie anhand der ID löschen");
    Console.WriteLine($"{OptionUpdateCategory}. Kategorie anhand der ID bearbeiten");
    Console.WriteLine($"{OptionCreateRecipe}. Rezept erstellen");
    Console.WriteLine($"{OptionViewRecipeById}. Rezept nach ID anzeigen");
    Console.WriteLine($"{OptionViewRecipeByName}. Rezept nach Namen anzeigen");
    Console.WriteLine($"{OptionUpdateRecipe}. Rezept anhand der ID bearbeiten");
    Console.WriteLine($"{OptionDeleteRecipe}. Rezept anhand der ID löschen");
    Console.WriteLine($"{OptionViewAllRecipes}. Alle Rezepte eines Kontos anzeigen");
    Console.WriteLine($"{OptionExit}. Beenden");
    Console.Write("Auswahl: ");

    switch (Console.ReadLine())
    {
        case OptionAddIngredient:
            await CreateIngredientAsync(ingredientService, user.Id);
            break;
        case OptionViewIngredientByName:
            await ViewIngredientByNameAsync(ingredientService, user.Id);
            break;
        case OptionAddCategory:
            await CreateCategoryAsync(categoryService, user.Id);
            break;
        case OptionViewCategoryById:
            await ViewCategoryAsync(categoryService, user.Id);
            break;
        case OptionViewCategoryByName:
            await ViewCategoryByNameAsync(categoryService, user.Id);
            break;
        case OptionDeleteCategory:
            await DeleteCategoryAsync(categoryService, user.Id);
            break;
        case OptionUpdateCategory:
            await UpdateCategoryAsync(categoryService, user.Id);
            break;
        case OptionCreateRecipe:
            await CreateRecipeAsync(recipeService, categoryService, ingredientService, user.Id);
            break;
        case OptionViewRecipeById:
            await ViewRecipeAsync(recipeService, user.Id);
            break;
        case OptionViewRecipeByName:
            await ViewRecipeByNameAsync(recipeService, user.Id);
            break;
        case OptionUpdateRecipe:
            await UpdateRecipeAsync(recipeService, categoryService, ingredientService, user.Id);
            break;
        case OptionDeleteRecipe:
            await DeleteRecipeAsync(recipeService, user.Id);
            break;
        case OptionViewAllRecipes:
            await ViewAllRecipesAsync(recipeService, user.Id);
            break;
        case OptionExit:
            return;
        default:
            Console.WriteLine($"Bitte 0 oder eine Option von 1 bis {OptionViewAllRecipes} auswählen.");
            break;
    }
}

static async Task CreateRecipeAsync(
    IRecipeService recipeService,
    ICategoryService categoryService,
    IIngredientService ingredientService,
    Guid userId)
{
    try
    {
        var recipeDetails = await ReadRecipeDetailsAsync(categoryService, ingredientService, userId);
        if (recipeDetails is null)
            return;

        var recipe = await recipeService.CreateAsync(userId, recipeDetails);
        Console.WriteLine($"Rezept erstellt. ID: {recipe.Id}");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Rezept konnte nicht erstellt werden: {exception.Message}");
    }
}

static async Task<CreateRecipeDto?> ReadRecipeDetailsAsync(ICategoryService categoryService, IIngredientService ingredientService, Guid userId)
{
    Console.Write("Rezeptname: ");
    var name = Console.ReadLine() ?? string.Empty;
    Console.Write("Beschreibung: ");
    var description = Console.ReadLine() ?? string.Empty;

    var categoryNames = new List<string>();
    while (true)
    {
        Console.Write($"Kategorie {categoryNames.Count + 1} (leer lassen, um abzuschließen): ");
        var categoryName = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(categoryName))
            break;

        categoryNames.Add(categoryName);
    }

    if (categoryNames.Count == 0)
    {
        Console.WriteLine("Bitte mindestens eine Kategorie eingeben.");
        return null;
    }

    var units = Enum.GetValues<UnitDto>();
    var ingredientEntries = new List<(string Name, decimal Quantity, UnitDto Unit)>();
    while (true)
    {
        Console.Write($"Zutat {ingredientEntries.Count + 1} (leer lassen, um abzuschließen): ");
        var ingredientName = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(ingredientName))
            break;

        Console.Write("Menge: ");
        if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.CurrentCulture, out var quantity))
        {
            Console.WriteLine("Bitte eine gültige Menge eingeben.");
            return null;
        }

        Console.WriteLine("Einheiten:");
        for (var index = 0; index < units.Length; index++)
            Console.WriteLine($"{index + 1}. {UnitName(units[index])}");
        Console.Write("Einheit auswählen: ");
        if (!int.TryParse(Console.ReadLine(), out var unitChoice) || unitChoice < 1 || unitChoice > units.Length)
        {
            Console.WriteLine("Bitte eine angezeigte Einheit auswählen.");
            return null;
        }

        ingredientEntries.Add((ingredientName, quantity, units[unitChoice - 1]));
    }

    if (ingredientEntries.Count == 0)
    {
        Console.WriteLine("Bitte mindestens eine Zutat eingeben.");
        return null;
    }

    var preparationSteps = new List<string>();
    while (true)
    {
        Console.Write($"Zubereitungsschritt {preparationSteps.Count + 1} (leer lassen, um abzuschließen): ");
        var preparationStep = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(preparationStep))
            break;

        preparationSteps.Add(preparationStep);
    }

    if (preparationSteps.Count == 0)
    {
        Console.WriteLine("Bitte mindestens einen Zubereitungsschritt eingeben.");
        return null;
    }

    var categories = new List<CategoryDto>();
    foreach (var categoryName in categoryNames)
        categories.Add(await GetOrCreateCategoryAsync(categoryService, userId, categoryName));

    var recipeIngredients = new List<CreateRecipeIngredientDto>();
    foreach (var (ingredientName, quantity, unit) in ingredientEntries)
    {
        var ingredient = await GetOrCreateIngredientAsync(ingredientService, userId, ingredientName);
        recipeIngredients.Add(new CreateRecipeIngredientDto
        {
            Ingredient = ingredient.Id,
            Quantity = quantity,
            Unit = unit
        });
    }

    return new CreateRecipeDto
    {
        Name = name,
        Description = description,
        PreparationSteps = preparationSteps,
        RecipeIngredients = recipeIngredients,
        Categories = categories.Select(category => category.Id).ToArray()
    };
}

static async Task<CategoryDto> GetOrCreateCategoryAsync(ICategoryService categoryService, Guid userId, string name)
{
    var category = await categoryService.GetByNameAsync(userId, name);
    if (category is not null)
    {
        Console.WriteLine($"Kategorie '{category.Name}' ({category.Id}) wird wiederverwendet.");
        return category;
    }

    Console.Write("Kategoriebeschreibung: ");
    var description = Console.ReadLine() ?? string.Empty;
    category = await categoryService.CreateAsync(userId, new CreateCategoryDto
    {
        Name = name,
        Description = description
    });
    Console.WriteLine($"Kategorie '{category.Name}' ({category.Id}) wurde erstellt.");
    return category;
}

static async Task<IngredientDto> GetOrCreateIngredientAsync(IIngredientService ingredientService, Guid userId, string name)
{
    var ingredient = await ingredientService.GetByNameAsync(userId, name);
    if (ingredient is not null)
    {
        Console.WriteLine($"Zutat '{ingredient.Name}' ({ingredient.Id}) wird wiederverwendet.");
        return ingredient;
    }

    Console.Write("Zutatenbeschreibung: ");
    var description = Console.ReadLine() ?? string.Empty;
    ingredient = await ingredientService.CreateAsync(userId, new CreateIngredientDto
    {
        Name = name,
        Description = description
    });
    Console.WriteLine($"Zutat '{ingredient.Name}' ({ingredient.Id}) wurde erstellt.");
    return ingredient;
}

static async Task UpdateRecipeAsync(
    IRecipeService recipeService,
    ICategoryService categoryService,
    IIngredientService ingredientService,
    Guid userId)
{
    Console.Write("Rezept-ID: ");
    if (!Guid.TryParse(Console.ReadLine(), out var recipeId))
    {
        Console.WriteLine("Bitte eine gültige Rezept-ID eingeben.");
        return;
    }

    try
    {
        var existingRecipe = await recipeService.GetByIdAsync(userId, recipeId);
        Console.WriteLine($"'{existingRecipe.Name}' wird bearbeitet. Bitte die neuen Rezeptdaten eingeben.");

        var recipeDetails = await ReadRecipeDetailsAsync(categoryService, ingredientService, userId);
        if (recipeDetails is null)
            return;

        var updatedRecipe = await recipeService.UpdateAsync(userId, recipeId, recipeDetails);
        Console.WriteLine($"Rezept aktualisiert. ID: {updatedRecipe.Id}");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Rezept konnte nicht aktualisiert werden: {exception.Message}");
    }
}

static async Task ViewRecipeAsync(IRecipeService recipeService, Guid userId)
{
    Console.Write("Rezept-ID: ");
    if (!Guid.TryParse(Console.ReadLine(), out var recipeId))
    {
        Console.WriteLine("Bitte eine gültige Rezept-ID eingeben.");
        return;
    }

    var ownerUsername = ReadOptionalOwnerUsername();
    try
    {
        var recipe = await recipeService.GetByIdAsync(userId, recipeId, ownerUsername);
        DisplayRecipe(recipe);
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Rezept konnte nicht abgerufen werden: {exception.Message}");
    }
}

static async Task ViewAllRecipesAsync(IRecipeService recipeService, Guid userId)
{
    var ownerUsername = ReadOptionalOwnerUsername();
    try
    {
        var recipes = await recipeService.GetAllAsync(userId, ownerUsername);
        if (recipes.Count == 0)
        {
            Console.WriteLine("Für dieses Konto wurden keine Rezepte gefunden.");
            return;
        }

        foreach (var recipe in recipes)
        {
            DisplayRecipe(recipe);
            Console.WriteLine();
        }
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Rezepte konnten nicht abgerufen werden: {exception.Message}");
    }
}

static string? ReadOptionalOwnerUsername()
{
    Console.Write("Benutzername des Rezeptkontos (leer = eigenes Konto): ");
    var ownerUsername = Console.ReadLine()?.Trim();
    return string.IsNullOrEmpty(ownerUsername) ? null : ownerUsername;
}

static async Task ViewRecipeByNameAsync(IRecipeService recipeService, Guid userId)
{
    Console.Write("Rezeptname: ");
    var name = Console.ReadLine() ?? string.Empty;

    try
    {
        var recipe = await recipeService.GetByNameAsync(userId, name);
        if (recipe is null)
        {
            Console.WriteLine($"Kein Rezept mit dem Namen '{name}' gefunden.");
            return;
        }

        DisplayRecipe(recipe);
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Rezept konnte nicht abgerufen werden: {exception.Message}");
    }
}

static void DisplayRecipe(RecipeDto recipe)
{
    Console.WriteLine($"\n{recipe.Name}");
    Console.WriteLine("Kategorien:");
    foreach (var category in recipe.Categories)
        Console.WriteLine($"- {category.Name}");

    Console.WriteLine("Zutaten:");
    foreach (var ingredient in recipe.RecipeIngredients)
        Console.WriteLine($"- {ingredient.Ingredient.Name}: {ingredient.Quantity} {UnitName(ingredient.Unit)}");

    Console.WriteLine("Zubereitung:");
    foreach (var step in recipe.PreparationSteps)
        Console.WriteLine($"- {step}");
}

static async Task DeleteRecipeAsync(IRecipeService recipeService, Guid userId)
{
    Console.Write("Rezept-ID: ");
    if (!Guid.TryParse(Console.ReadLine(), out var recipeId))
    {
        Console.WriteLine("Bitte eine gültige Rezept-ID eingeben.");
        return;
    }

    try
    {
        await recipeService.DeleteAsync(userId, recipeId);
        Console.WriteLine("Rezept gelöscht.");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Rezept konnte nicht gelöscht werden: {exception.Message}");
    }
}

static async Task CreateIngredientAsync(IIngredientService ingredientService, Guid userId)
{
    Console.Write("Zutatenname: ");
    var name = Console.ReadLine() ?? string.Empty;
    Console.Write("Beschreibung: ");
    var description = Console.ReadLine() ?? string.Empty;

    try
    {
        var ingredient = await ingredientService.CreateAsync(userId, new CreateIngredientDto
        {
            Name = name,
            Description = description
        });
        Console.WriteLine($"Zutat erstellt. ID: {ingredient.Id}");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Zutat konnte nicht erstellt werden: {exception.Message}");
    }
}

static async Task ViewIngredientByNameAsync(IIngredientService ingredientService, Guid userId)
{
    Console.Write("Zutatenname: ");
    var name = Console.ReadLine() ?? string.Empty;

    try
    {
        var ingredient = await ingredientService.GetByNameAsync(userId, name);
        if (ingredient is null)
        {
            Console.WriteLine($"Keine Zutat mit dem Namen '{name}' gefunden.");
            return;
        }

        Console.WriteLine($"\n{ingredient.Name}\n{ingredient.Description}\nID: {ingredient.Id}");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Zutat konnte nicht abgerufen werden: {exception.Message}");
    }
}

static async Task CreateCategoryAsync(ICategoryService categoryService, Guid userId)
{
    Console.Write("Kategoriename: ");
    var name = Console.ReadLine() ?? string.Empty;
    Console.Write("Beschreibung: ");
    var description = Console.ReadLine() ?? string.Empty;

    try
    {
        var category = await categoryService.CreateAsync(userId, new CreateCategoryDto
        {
            Name = name,
            Description = description
        });
        Console.WriteLine($"Kategorie erstellt. ID: {category.Id}");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Kategorie konnte nicht erstellt werden: {exception.Message}");
    }
}

static async Task ViewCategoryAsync(ICategoryService categoryService, Guid userId)
{
    Console.Write("Kategorie-ID: ");
    if (!Guid.TryParse(Console.ReadLine(), out var categoryId))
    {
        Console.WriteLine("Bitte eine gültige Kategorie-ID eingeben.");
        return;
    }

    try
    {
        var category = await categoryService.GetAsync(userId, categoryId);
        Console.WriteLine($"\n{category.Name}\n{category.Description}\nID: {category.Id}");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Kategorie konnte nicht abgerufen werden: {exception.Message}");
    }
}

static async Task ViewCategoryByNameAsync(ICategoryService categoryService, Guid userId)
{
    Console.Write("Kategoriename: ");
    var name = Console.ReadLine() ?? string.Empty;

    try
    {
        var category = await categoryService.GetByNameAsync(userId, name);
        if (category is null)
        {
            Console.WriteLine($"Keine Kategorie mit dem Namen '{name}' gefunden.");
            return;
        }

        Console.WriteLine($"\n{category.Name}\n{category.Description}\nID: {category.Id}");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Kategorie konnte nicht abgerufen werden: {exception.Message}");
    }
}

static async Task UpdateCategoryAsync(ICategoryService categoryService, Guid userId)
{
    Console.Write("Kategorie-ID: ");
    if (!Guid.TryParse(Console.ReadLine(), out var categoryId))
    {
        Console.WriteLine("Bitte eine gültige Kategorie-ID eingeben.");
        return;
    }

    Console.Write("Kategoriename: ");
    var name = Console.ReadLine() ?? string.Empty;
    Console.Write("Beschreibung: ");
    var description = Console.ReadLine() ?? string.Empty;

    try
    {
        var category = await categoryService.UpdateAsync(userId, categoryId, new CreateCategoryDto
        {
            Name = name,
            Description = description
        });
        Console.WriteLine($"Kategorie aktualisiert. ID: {category.Id}");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Kategorie konnte nicht aktualisiert werden: {exception.Message}");
    }
}

static async Task DeleteCategoryAsync(ICategoryService categoryService, Guid userId)
{
    Console.Write("Kategorie-ID: ");
    if (!Guid.TryParse(Console.ReadLine(), out var categoryId))
    {
        Console.WriteLine("Bitte eine gültige Kategorie-ID eingeben.");
        return;
    }

    try
    {
        await categoryService.DeleteAsync(userId, categoryId);
        Console.WriteLine("Kategorie gelöscht.");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Kategorie konnte nicht gelöscht werden: {exception.Message}");
    }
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

static bool IsExpectedOperationException(Exception exception) =>
    exception is ArgumentException or NameConflictException or KeyNotFoundException or AccessDeniedException;
