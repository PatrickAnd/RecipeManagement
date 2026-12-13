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
const string OptionFindIngredient = "2";

const string OptionCreateCategory = "1";
const string OptionViewCategoryById = "2";
const string OptionViewCategoryByName = "3";
const string OptionUpdateCategory = "4";
const string OptionDeleteCategory = "5";

const string OptionCreateRecipe = "1";
const string OptionViewRecipeById = "2";
const string OptionViewRecipeByName = "3";
const string OptionUpdateRecipe = "4";
const string OptionDeleteRecipe = "5";
const string OptionViewAllRecipes = "6";
const string OptionViewRecipesByCategory = "7";
const string OptionViewRecipesByIngredient = "8";
const string OptionFavoriteRecipe = "9";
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
var userService = provider.GetRequiredService<IUserService>();
var ingredientService = provider.GetRequiredService<IIngredientService>();
var categoryService = provider.GetRequiredService<ICategoryService>();
var recipeService = provider.GetRequiredService<IRecipeService>();
await databaseInitializer.InitializeAsync();

Console.WriteLine("Rezeptverwaltung – Konsole");
Console.Write("Benutzername: ");
var username = Console.ReadLine() ?? string.Empty;

UserDto user;
try
{
    user = await userService.GetByUsernameAsync(username);
}
catch (KeyNotFoundException)
{
    Console.WriteLine($"Benutzer '{username}' ist nicht registriert. Zugriff verweigert.");
    return;
}

Console.WriteLine($"Angemeldet als {user.Username} ({user.Id})");

while (true)
{
    Console.WriteLine();
    Console.WriteLine($"{OptionIngredients}. Zutaten");
    Console.WriteLine($"{OptionCategories}. Kategorien");
    Console.WriteLine($"{OptionRecipes}. Rezepte");
    Console.WriteLine($"{OptionAdmin}. Admin");
    Console.WriteLine($"{OptionBack}. Beenden");
    Console.Write("Bereich auswählen: ");

    switch (Console.ReadLine())
    {
        case OptionIngredients:
            await ShowIngredientMenuAsync(ingredientService, user.Id);
            break;
        case OptionCategories:
            await ShowCategoryMenuAsync(categoryService, user.Id);
            break;
        case OptionRecipes:
            await ShowRecipeMenuAsync(recipeService, user.Id);
            break;
        case OptionAdmin:
            if (await ShowAdminMenuAsync(userService, user.Id))
                return;
            break;
        case OptionBack:
            return;
        default:
            Console.WriteLine("Bitte eine angezeigte Option auswählen.");
            break;
    }
}

static async Task<bool> ShowAdminMenuAsync(IUserService userService, Guid currentUserId)
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine($"{OptionAdminCreateUser}. Benutzer hinzufügen");
        Console.WriteLine($"{OptionAdminDeleteUser}. Benutzer löschen");
        Console.WriteLine($"{OptionBack}. Zurück zum Hauptmenü");
        Console.Write("Adminoption auswählen: ");

        switch (Console.ReadLine())
        {
            case OptionAdminCreateUser:
                await CreateUserAsync(userService);
                break;
            case OptionAdminDeleteUser:
                if (await DeleteUserAsync(userService, currentUserId))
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

static async Task CreateUserAsync(IUserService userService)
{
    Console.Write("Neuer Benutzername: ");
    var username = Console.ReadLine() ?? string.Empty;

    try
    {
        var user = await userService.CreateAsync(username);
        Console.WriteLine($"Benutzer '{user.Username}' wurde angelegt. ID: {user.Id}");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Benutzer konnte nicht angelegt werden: {exception.Message}");
    }
}

static async Task<bool> DeleteUserAsync(IUserService userService, Guid currentUserId)
{
    Console.Write("Zu löschender Benutzername: ");
    var username = Console.ReadLine() ?? string.Empty;

    try
    {
        var userToDelete = await userService.GetByUsernameAsync(username);
        await userService.DeleteAsync(currentUserId, username);
        Console.WriteLine($"Benutzer '{userToDelete.Username}' wurde gelöscht.");

        if (userToDelete.Id == currentUserId)
        {
            Console.WriteLine("Das eigene Benutzerkonto wurde gelöscht. Die Anwendung wird beendet.");
            return true;
        }
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Benutzer konnte nicht gelöscht werden: {exception.Message}");
    }

    return false;
}

static async Task ShowIngredientMenuAsync(IIngredientService ingredientService, Guid userId)
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine($"{OptionCreateIngredient}. Zutat hinzufügen");
        Console.WriteLine($"{OptionFindIngredient}. Zutat nach Namen anzeigen");
        Console.WriteLine($"{OptionBack}. Zurück zum Hauptmenü");
        Console.Write("Zutatenoption auswählen: ");

        switch (Console.ReadLine())
        {
            case OptionCreateIngredient:
                await CreateIngredientAsync(ingredientService, userId);
                break;
            case OptionFindIngredient:
                await ViewIngredientByNameAsync(ingredientService, userId);
                break;
            case OptionBack:
                return;
            default:
                Console.WriteLine("Bitte eine angezeigte Option auswählen.");
                break;
        }
    }
}

static async Task ShowCategoryMenuAsync(ICategoryService categoryService, Guid userId)
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine($"{OptionCreateCategory}. Kategorie hinzufügen");
        Console.WriteLine($"{OptionViewCategoryById}. Kategorie nach ID anzeigen");
        Console.WriteLine($"{OptionViewCategoryByName}. Kategorie nach Namen anzeigen");
        Console.WriteLine($"{OptionUpdateCategory}. Kategorie bearbeiten");
        Console.WriteLine($"{OptionDeleteCategory}. Kategorie löschen");
        Console.WriteLine($"{OptionBack}. Zurück zum Hauptmenü");
        Console.Write("Kategorienoption auswählen: ");

        switch (Console.ReadLine())
        {
            case OptionCreateCategory:
                await CreateCategoryAsync(categoryService, userId);
                break;
            case OptionViewCategoryById:
                await ViewCategoryAsync(categoryService, userId);
                break;
            case OptionViewCategoryByName:
                await ViewCategoryByNameAsync(categoryService, userId);
                break;
            case OptionUpdateCategory:
                await UpdateCategoryAsync(categoryService, userId);
                break;
            case OptionDeleteCategory:
                await DeleteCategoryAsync(categoryService, userId);
                break;
            case OptionBack:
                return;
            default:
                Console.WriteLine("Bitte eine angezeigte Option auswählen.");
                break;
        }
    }
}

static async Task ShowRecipeMenuAsync(IRecipeService recipeService, Guid userId)
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine($"{OptionCreateRecipe}. Rezept erstellen");
        Console.WriteLine($"{OptionViewRecipeById}. Rezept nach ID anzeigen");
        Console.WriteLine($"{OptionViewRecipeByName}. Rezept nach Namen anzeigen");
        Console.WriteLine($"{OptionUpdateRecipe}. Rezept bearbeiten");
        Console.WriteLine($"{OptionDeleteRecipe}. Rezept löschen");
        Console.WriteLine($"{OptionViewAllRecipes}. Alle Rezepte eines Kontos anzeigen");
        Console.WriteLine($"{OptionViewRecipesByCategory}. Rezepte nach Kategorie anzeigen");
        Console.WriteLine($"{OptionViewRecipesByIngredient}. Rezepte nach Zutat anzeigen");
        Console.WriteLine($"{OptionFavoriteRecipe}. Favoritenstatus eines Rezepts umschalten");
        Console.WriteLine($"{OptionViewFavoriteRecipes}. Favoriten anzeigen");
        Console.WriteLine($"{OptionBack}. Zurück zum Hauptmenü");
        Console.Write("Rezeptoption auswählen: ");

        switch (Console.ReadLine())
        {
            case OptionCreateRecipe:
                await CreateRecipeAsync(recipeService, userId);
                break;
            case OptionViewRecipeById:
                await ViewRecipeAsync(recipeService, userId);
                break;
            case OptionViewRecipeByName:
                await ViewRecipeByNameAsync(recipeService, userId);
                break;
            case OptionUpdateRecipe:
                await UpdateRecipeAsync(recipeService, userId);
                break;
            case OptionDeleteRecipe:
                await DeleteRecipeAsync(recipeService, userId);
                break;
            case OptionViewAllRecipes:
                await ViewAllRecipesAsync(recipeService, userId);
                break;
            case OptionViewRecipesByCategory:
                await ViewRecipesByCategoryAsync(recipeService, userId);
                break;
            case OptionViewRecipesByIngredient:
                await ViewRecipesByIngredientAsync(recipeService, userId);
                break;
            case OptionFavoriteRecipe:
                await FavoriteRecipeAsync(recipeService, userId);
                break;
            case OptionViewFavoriteRecipes:
                await ViewFavoriteRecipesAsync(recipeService, userId);
                break;
            case OptionBack:
                return;
            default:
                Console.WriteLine("Bitte eine angezeigte Option auswählen.");
                break;
        }
    }
}

static async Task CreateRecipeAsync(IRecipeService recipeService, Guid userId)
{
    var recipeDetails = ReadRecipeDetails();
    if (recipeDetails is null)
        return;

    try
    {
        var recipe = await recipeService.CreateAsync(userId, recipeDetails);
        Console.WriteLine($"Rezept erstellt. ID: {recipe.Id}");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Rezept konnte nicht erstellt werden: {exception.Message}");
    }
}

static CreateRecipeDto? ReadRecipeDetails()
{
    Console.Write("Rezeptname: ");
    var name = Console.ReadLine() ?? string.Empty;
    Console.Write("Beschreibung: ");
    var description = Console.ReadLine() ?? string.Empty;

    var categoryIds = ReadIds("Kategorie-ID");
    if (categoryIds is null)
        return null;

    var recipeIngredients = ReadRecipeIngredients();
    if (recipeIngredients is null)
        return null;

    var preparationSteps = ReadLines("Zubereitungsschritt");

    return new CreateRecipeDto
    {
        Name = name,
        Description = description,
        Categories = categoryIds,
        RecipeIngredients = recipeIngredients,
        PreparationSteps = preparationSteps
    };
}

static List<CreateRecipeIngredientDto>? ReadRecipeIngredients()
{
    var units = Enum.GetValues<UnitDto>();
    var recipeIngredients = new List<CreateRecipeIngredientDto>();
    while (true)
    {
        Console.Write($"Zutat-ID {recipeIngredients.Count + 1} (leer lassen, um abzuschließen): ");
        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
            return recipeIngredients;

        if (!Guid.TryParse(input, out var ingredientId))
        {
            Console.WriteLine($"'{input}' ist keine gültige ID.");
            return null;
        }

        Console.Write("Menge: ");
        if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.CurrentCulture, out var quantity))
        {
            Console.WriteLine("Bitte eine Zahl als Menge eingeben.");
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

        recipeIngredients.Add(new CreateRecipeIngredientDto
        {
            Ingredient = ingredientId,
            Quantity = quantity,
            Unit = units[unitChoice - 1]
        });
    }
}

static List<Guid>? ReadIds(string label)
{
    var ids = new List<Guid>();
    while (true)
    {
        Console.Write($"{label} {ids.Count + 1} (leer lassen, um abzuschließen): ");
        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
            return ids;

        if (!Guid.TryParse(input, out var id))
        {
            Console.WriteLine($"'{input}' ist keine gültige ID.");
            return null;
        }

        ids.Add(id);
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

static async Task UpdateRecipeAsync(IRecipeService recipeService, Guid userId)
{
    Console.Write("Rezept-ID: ");
    if (!Guid.TryParse(Console.ReadLine(), out var recipeId))
    {
        Console.WriteLine("Bitte eine gültige Rezept-ID eingeben.");
        return;
    }

    var recipeDetails = ReadRecipeDetails();
    if (recipeDetails is null)
        return;

    try
    {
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
        DisplayRecipes(recipes, "Für dieses Konto wurden keine Rezepte gefunden.");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Rezepte konnten nicht abgerufen werden: {exception.Message}");
    }
}

static string? ReadOptionalOwnerUsername()
{
    Console.Write("Benutzername des Rezeptkontos (leer = eigenes Konto): ");
    var ownerUsername = Console.ReadLine();
    return string.IsNullOrWhiteSpace(ownerUsername) ? null : ownerUsername;
}

static async Task ViewRecipesByCategoryAsync(IRecipeService recipeService, Guid userId)
{
    Console.Write("Kategoriename: ");
    var categoryName = Console.ReadLine() ?? string.Empty;
    var ownerUsername = ReadOptionalOwnerUsername();

    try
    {
        var recipes = await recipeService.GetByCategoryAsync(userId, categoryName, ownerUsername);
        DisplayRecipes(recipes, "Für diese Kategorie wurden keine Rezepte gefunden.");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Rezepte konnten nicht abgerufen werden: {exception.Message}");
    }
}

static async Task ViewRecipesByIngredientAsync(IRecipeService recipeService, Guid userId)
{
    Console.Write("Zutatenname: ");
    var ingredientName = Console.ReadLine() ?? string.Empty;
    var ownerUsername = ReadOptionalOwnerUsername();

    try
    {
        var recipes = await recipeService.GetByIngredientAsync(userId, ingredientName, ownerUsername);
        DisplayRecipes(recipes, "Für diese Zutat wurden keine Rezepte gefunden.");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Rezepte konnten nicht abgerufen werden: {exception.Message}");
    }
}

static async Task FavoriteRecipeAsync(IRecipeService recipeService, Guid userId)
{
    Console.Write("Rezeptname: ");
    var recipeName = Console.ReadLine() ?? string.Empty;

    try
    {
        await recipeService.FavoriteRecipeAsync(userId, recipeName);
        Console.WriteLine($"Favoritenstatus für Rezept '{recipeName}' wurde umgeschaltet.");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Favoritenstatus konnte nicht geändert werden: {exception.Message}");
    }
}

static async Task ViewFavoriteRecipesAsync(IRecipeService recipeService, Guid userId)
{
    try
    {
        var recipes = await recipeService.GetFavoriteRecipesAsync(userId);
        DisplayRecipes(recipes, "Es wurden keine Favoriten gefunden.");
    }
    catch (Exception exception) when (IsExpectedOperationException(exception))
    {
        Console.WriteLine($"Favoriten konnten nicht abgerufen werden: {exception.Message}");
    }
}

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
    Console.WriteLine($"\n{recipe.Name} (ID: {recipe.Id})");
    Console.WriteLine("Kategorien:");
    foreach (var category in recipe.Categories)
        Console.WriteLine($"- {category.Name} (ID: {category.Id})");

    Console.WriteLine("Zutaten:");
    foreach (var ingredient in recipe.RecipeIngredients)
        Console.WriteLine($"- {ingredient.Ingredient.Name}: {ingredient.Quantity} {UnitName(ingredient.Unit)} (ID: {ingredient.Ingredient.Id})");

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
    exception is ArgumentException or NameConflictException or KeyNotFoundException or AccessDeniedException or InvalidOperationException;
