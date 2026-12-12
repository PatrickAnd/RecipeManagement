using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using RecipeManagement.Library;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.DependencyInjection;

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
await provider.GetRequiredService<IDatabaseInitializer>().InitializeAsync();

Console.WriteLine("Recipe Management Console");
Console.Write("Username: ");
var username = Console.ReadLine()?.Trim();
if (string.IsNullOrWhiteSpace(username))
{
    Console.WriteLine("A username is required to resume or create a user.");
    return;
}

var userService = provider.GetRequiredService<IUserService>();
UserDto user;
try
{
    user = await userService.GetByUsernameAsync(username);
    Console.WriteLine($"Resuming existing user '{user.Username}'.");
}
catch (InvalidOperationException)
{
    try
    {
        user = await userService.CreateAsync(username);
        Console.WriteLine($"Created new user '{user.Username}'.");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not create user: {exception.Message}");
        return;
    }
}

Console.WriteLine($"Signed in as {user.Username} ({user.Id})");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Create a recipe");
    Console.WriteLine("2. View a recipe by ID");
    Console.WriteLine("3. Delete a recipe by ID");
    Console.WriteLine("4. Add an ingredient");
    Console.WriteLine("5. Add a category");
    Console.WriteLine("6. View a category by ID");
    Console.WriteLine("7. Delete a category by ID");
    Console.WriteLine("0. Exit");
    Console.Write("Select an option: ");

    switch (Console.ReadLine())
    {
        case "1":
            await CreateRecipeAsync(provider, user.Id);
            break;
        case "2":
            await ViewRecipeAsync(provider, user.Id);
            break;
        case "3":
            await DeleteRecipeAsync(provider, user.Id);
            break;
        case "4":
            await CreateIngredientAsync(provider, user.Id);
            break;
        case "5":
            await CreateCategoryAsync(provider, user.Id);
            break;
        case "6":
            await ViewCategoryAsync(provider, user.Id);
            break;
        case "7":
            await DeleteCategoryAsync(provider, user.Id);
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Please choose an option from 0 to 7.");
            break;
    }
}

static async Task CreateRecipeAsync(IServiceProvider provider, Guid userId)
{
    Console.Write("Recipe name: ");
    var name = Console.ReadLine() ?? string.Empty;
    Console.Write("Description: ");
    var description = Console.ReadLine() ?? string.Empty;

    Console.Write("Category name: ");
    var categoryName = Console.ReadLine() ?? string.Empty;

    Console.Write("Ingredient name: ");
    var ingredientName = Console.ReadLine() ?? string.Empty;
    Console.Write("Ingredient quantity: ");
    if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.CurrentCulture, out var quantity))
    {
        Console.WriteLine("Please enter a valid quantity.");
        return;
    }

    var units = Enum.GetValues<UnitDto>();
    Console.WriteLine("Units:");
    for (var index = 0; index < units.Length; index++)
        Console.WriteLine($"{index + 1}. {units[index]}");
    Console.Write("Select a unit: ");
    if (!int.TryParse(Console.ReadLine(), out var unitChoice) || unitChoice < 1 || unitChoice > units.Length)
    {
        Console.WriteLine("Please select a listed unit.");
        return;
    }

    var preparationSteps = new List<string>();
    while (true)
    {
        Console.Write($"Preparation step {preparationSteps.Count + 1} (leave blank when done): ");
        var preparationStep = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(preparationStep))
            break;

        preparationSteps.Add(preparationStep);
    }

    if (preparationSteps.Count == 0)
    {
        Console.WriteLine("Please enter at least one preparation step.");
        return;
    }

    try
    {
        var category = await GetOrCreateCategoryAsync(provider, userId, categoryName);
        var ingredient = await GetOrCreateIngredientAsync(provider, userId, ingredientName);
        var recipe = await provider.GetRequiredService<IRecipeService>().CreateAsync(userId, new CreateRecipeDto
        {
            Name = name,
            Description = description,
            PreparationSteps = preparationSteps,
            RecipeIngredients = [new RecipeIngredientDto
            {
                Ingredient = ingredient.Id,
                Quantity = quantity,
                Unit = units[unitChoice - 1]
            }],
            Categories = [category.Id]
        });

        Console.WriteLine($"Recipe created. ID: {recipe.Id}");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not create recipe: {exception.Message}");
    }
}

static async Task<CategoryDto> GetOrCreateCategoryAsync(IServiceProvider provider, Guid userId, string name)
{
    var categoryService = provider.GetRequiredService<ICategoryService>();
    var category = await categoryService.GetByNameAsync(userId, name);
    if (category is not null)
    {
        Console.WriteLine($"Reusing category '{category.Name}' ({category.Id}).");
        return category;
    }

    Console.Write("Category description: ");
    var description = Console.ReadLine() ?? string.Empty;
    category = await categoryService.CreateAsync(userId, new CategoryDto
    {
        Name = name,
        Description = description
    });
    Console.WriteLine($"Created category '{category.Name}' ({category.Id}).");
    return category;
}

static async Task<IngredientDto> GetOrCreateIngredientAsync(IServiceProvider provider, Guid userId, string name)
{
    var ingredientService = provider.GetRequiredService<IIngredientService>();
    var ingredient = await ingredientService.GetByNameAsync(userId, name);
    if (ingredient is not null)
    {
        Console.WriteLine($"Reusing ingredient '{ingredient.Name}' ({ingredient.Id}).");
        return ingredient;
    }

    Console.Write("Ingredient description: ");
    var description = Console.ReadLine() ?? string.Empty;
    ingredient = await ingredientService.CreateAsync(userId, new IngredientDto
    {
        Name = name,
        Description = description
    });
    Console.WriteLine($"Created ingredient '{ingredient.Name}' ({ingredient.Id}).");
    return ingredient;
}

static async Task ViewRecipeAsync(IServiceProvider provider, Guid userId)
{
    Console.Write("Recipe ID: ");
    if (!Guid.TryParse(Console.ReadLine(), out var recipeId))
    {
        Console.WriteLine("Please enter a valid recipe ID.");
        return;
    }

    try
    {
        var recipe = await provider.GetRequiredService<IRecipeService>().GetAsync(userId, recipeId);
        Console.WriteLine($"\n{recipe.Name}\n{recipe.Description}");
        Console.WriteLine("Preparation:");
        foreach (var step in recipe.PreparationSteps)
            Console.WriteLine($"- {step}");
        Console.WriteLine("Ingredients:");
        foreach (var ingredient in recipe.RecipeIngredients)
            Console.WriteLine($"- {ingredient.Quantity} {ingredient.Unit} (ingredient ID: {ingredient.Ingredient})");
        Console.WriteLine($"Category IDs: {string.Join(", ", recipe.Categories)}");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not retrieve recipe: {exception.Message}");
    }
}

static async Task DeleteRecipeAsync(IServiceProvider provider, Guid userId)
{
    Console.Write("Recipe ID: ");
    if (!Guid.TryParse(Console.ReadLine(), out var recipeId))
    {
        Console.WriteLine("Please enter a valid recipe ID.");
        return;
    }

    try
    {
        await provider.GetRequiredService<IRecipeService>().DeleteAsync(userId, recipeId);
        Console.WriteLine("Recipe deleted.");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not delete recipe: {exception.Message}");
    }
}

static async Task CreateIngredientAsync(IServiceProvider provider, Guid userId)
{
    Console.Write("Ingredient name: ");
    var name = Console.ReadLine() ?? string.Empty;
    Console.Write("Description: ");
    var description = Console.ReadLine() ?? string.Empty;

    try
    {
        var ingredient = await provider.GetRequiredService<IIngredientService>().CreateAsync(userId, new IngredientDto
        {
            Name = name,
            Description = description
        });
        Console.WriteLine($"Ingredient created. ID: {ingredient.Id}");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not create ingredient: {exception.Message}");
    }
}

static async Task CreateCategoryAsync(IServiceProvider provider, Guid userId)
{
    Console.Write("Category name: ");
    var name = Console.ReadLine() ?? string.Empty;
    Console.Write("Description: ");
    var description = Console.ReadLine() ?? string.Empty;

    try
    {
        var category = await provider.GetRequiredService<ICategoryService>().CreateAsync(userId, new CategoryDto
        {
            Name = name,
            Description = description
        });
        Console.WriteLine($"Category created. ID: {category.Id}");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not create category: {exception.Message}");
    }
}

static async Task ViewCategoryAsync(IServiceProvider provider, Guid userId)
{
    Console.Write("Category ID: ");
    if (!Guid.TryParse(Console.ReadLine(), out var categoryId))
    {
        Console.WriteLine("Please enter a valid category ID.");
        return;
    }

    try
    {
        var category = await provider.GetRequiredService<ICategoryService>().GetAsync(userId, categoryId);
        Console.WriteLine($"\n{category.Name}\n{category.Description}\nID: {category.Id}");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not retrieve category: {exception.Message}");
    }
}

static async Task DeleteCategoryAsync(IServiceProvider provider, Guid userId)
{
    Console.Write("Category ID: ");
    if (!Guid.TryParse(Console.ReadLine(), out var categoryId))
    {
        Console.WriteLine("Please enter a valid category ID.");
        return;
    }

    try
    {
        await provider.GetRequiredService<ICategoryService>().DeleteAsync(userId, categoryId);
        Console.WriteLine("Category deleted.");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not delete category: {exception.Message}");
    }
}
