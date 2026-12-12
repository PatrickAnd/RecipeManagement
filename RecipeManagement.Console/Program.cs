using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using RecipeManagement.Library;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.DependencyInjection;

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

Console.WriteLine("Recipe Management Console");
Console.Write($"{nameof(UserDto.Username)}: ");
var username = Console.ReadLine()?.Trim();
if (string.IsNullOrWhiteSpace(username))
{
    Console.WriteLine("A username is required to resume or create a user.");
    return;
}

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
    Console.WriteLine($"{OptionAddIngredient}. Add an ingredient");
    Console.WriteLine($"{OptionViewIngredientByName}. View an ingredient by name");
    Console.WriteLine($"{OptionAddCategory}. Add a category");
    Console.WriteLine($"{OptionViewCategoryById}. View a category by ID");
    Console.WriteLine($"{OptionViewCategoryByName}. View a category by name");
    Console.WriteLine($"{OptionDeleteCategory}. Delete a category by ID");
    Console.WriteLine($"{OptionUpdateCategory}. Update a category by ID");
    Console.WriteLine($"{OptionCreateRecipe}. Create a recipe");
    Console.WriteLine($"{OptionViewRecipeById}. View a recipe by ID");
    Console.WriteLine($"{OptionViewRecipeByName}. View a recipe by name");
    Console.WriteLine($"{OptionUpdateRecipe}. Update a recipe by ID");
    Console.WriteLine($"{OptionDeleteRecipe}. Delete a recipe by ID");
    Console.WriteLine($"{OptionExit}. Exit");
    Console.Write("Select an option: ");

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
        case OptionExit:
            return;
        default:
            Console.WriteLine($"Please choose an option from {OptionExit} to {OptionDeleteRecipe}.");
            break;
    }
}

static async Task CreateRecipeAsync(IRecipeService recipeService, ICategoryService categoryService, IIngredientService ingredientService, Guid userId)
{
    Console.Write($"Recipe {nameof(RecipeDto.Name)}: ");
    var name = Console.ReadLine() ?? string.Empty;
    Console.Write($"Recipe {nameof(RecipeDto.Description)}: ");
    var description = Console.ReadLine() ?? string.Empty;

    var categoryNames = new List<string>();
    while (true)
    {
        Console.Write($"{nameof(CategoryDto.Name)} {categoryNames.Count + 1} (leave blank when done): ");
        var categoryName = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(categoryName))
            break;

        categoryNames.Add(categoryName);
    }

    if (categoryNames.Count == 0)
    {
        Console.WriteLine("Please enter at least one category.");
        return;
    }

    var units = Enum.GetValues<UnitDto>();
    var ingredientEntries = new List<(string Name, decimal Quantity, UnitDto Unit)>();
    while (true)
    {
        Console.Write($"{nameof(IngredientDto.Name)} {ingredientEntries.Count + 1} (leave blank when done): ");
        var ingredientName = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(ingredientName))
            break;

        Console.Write($"{nameof(CreateRecipeIngredientDto.Quantity)}: ");
        if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.CurrentCulture, out var quantity))
        {
            Console.WriteLine("Please enter a valid quantity.");
            return;
        }

        Console.WriteLine("Units:");
        for (var index = 0; index < units.Length; index++)
            Console.WriteLine($"{index + 1}. {units[index]}");
        Console.Write($"{nameof(CreateRecipeIngredientDto.Unit)}: ");
        if (!int.TryParse(Console.ReadLine(), out var unitChoice) || unitChoice < 1 || unitChoice > units.Length)
        {
            Console.WriteLine("Please select a listed unit.");
            return;
        }

        ingredientEntries.Add((ingredientName, quantity, units[unitChoice - 1]));
    }

    if (ingredientEntries.Count == 0)
    {
        Console.WriteLine("Please enter at least one ingredient.");
        return;
    }

    var preparationSteps = new List<string>();
    while (true)
    {
        Console.Write($"{nameof(RecipeBaseDto.PreparationSteps)} {preparationSteps.Count + 1} (leave blank when done): ");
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
        var categories = new List<CategoryDto>();
        foreach (var categoryName in categoryNames)
            categories.Add(await GetOrCreateCategoryAsync(categoryService, userId, categoryName));

        var recipeIngredients = new List<CreateRecipeIngredientDto>();
        foreach (var (Name, Quantity, Unit) in ingredientEntries)
        {
            var ingredient = await GetOrCreateIngredientAsync(ingredientService, userId, Name);
            recipeIngredients.Add(new CreateRecipeIngredientDto
            {
                Ingredient = ingredient.Id,
                Quantity = Quantity,
                Unit = Unit
            });
        }

        var recipe = await recipeService.CreateAsync(userId, new CreateRecipeDto
        {
            Name = name,
            Description = description,
            PreparationSteps = preparationSteps,
            RecipeIngredients = recipeIngredients,
            Categories = categories.Select(category => category.Id).ToArray()
        });

        Console.WriteLine($"Recipe created. ID: {recipe.Id}");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not create recipe: {exception.Message}");
    }
}

static async Task<CategoryDto> GetOrCreateCategoryAsync(ICategoryService categoryService, Guid userId, string name)
{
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

static async Task<IngredientDto> GetOrCreateIngredientAsync(IIngredientService ingredientService, Guid userId, string name)
{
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

static async Task UpdateRecipeAsync(IRecipeService recipeService, ICategoryService categoryService, IIngredientService ingredientService, Guid userId)
{
    Console.Write($"Recipe {nameof(RecipeDto.Id)}: ");
    if (!Guid.TryParse(Console.ReadLine(), out var recipeId))
    {
        Console.WriteLine("Please enter a valid recipe ID.");
        return;
    }

    try
    {
        var existingRecipe = await recipeService.GetAsync(userId, recipeId);
        Console.WriteLine($"Updating '{existingRecipe.Name}'. Enter the new recipe details.");

        Console.Write($"Recipe {nameof(RecipeDto.Name)}: ");
        var name = Console.ReadLine() ?? string.Empty;
        Console.Write($"Recipe {nameof(RecipeDto.Description)}: ");
        var description = Console.ReadLine() ?? string.Empty;

        var categoryNames = new List<string>();
        while (true)
        {
            Console.Write($"{nameof(CategoryDto.Name)} {categoryNames.Count + 1} (leave blank when done): ");
            var categoryName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(categoryName))
                break;

            categoryNames.Add(categoryName);
        }

        if (categoryNames.Count == 0)
        {
            Console.WriteLine("Please enter at least one category.");
            return;
        }

        var units = Enum.GetValues<UnitDto>();
        var ingredientEntries = new List<(string Name, decimal Quantity, UnitDto Unit)>();
        while (true)
        {
            Console.Write($"{nameof(IngredientDto.Name)} {ingredientEntries.Count + 1} (leave blank when done): ");
            var ingredientName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ingredientName))
                break;

            Console.Write($"{nameof(CreateRecipeIngredientDto.Quantity)}: ");
            if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.CurrentCulture, out var quantity))
            {
                Console.WriteLine("Please enter a valid quantity.");
                return;
            }

            Console.WriteLine("Units:");
            for (var index = 0; index < units.Length; index++)
                Console.WriteLine($"{index + 1}. {units[index]}");
            Console.Write($"{nameof(CreateRecipeIngredientDto.Unit)}: ");
            if (!int.TryParse(Console.ReadLine(), out var unitChoice) || unitChoice < 1 || unitChoice > units.Length)
            {
                Console.WriteLine("Please select a listed unit.");
                return;
            }

            ingredientEntries.Add((ingredientName, quantity, units[unitChoice - 1]));
        }

        if (ingredientEntries.Count == 0)
        {
            Console.WriteLine("Please enter at least one ingredient.");
            return;
        }

        var preparationSteps = new List<string>();
        while (true)
        {
            Console.Write($"{nameof(RecipeBaseDto.PreparationSteps)} {preparationSteps.Count + 1} (leave blank when done): ");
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

        var updatedRecipe = await recipeService.UpdateAsync(userId, recipeId, new CreateRecipeDto
        {
            Name = name,
            Description = description,
            PreparationSteps = preparationSteps,
            RecipeIngredients = recipeIngredients,
            Categories = categories.Select(category => category.Id).ToArray()
        });

        Console.WriteLine($"Recipe updated. ID: {updatedRecipe.Id}");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not update recipe: {exception.Message}");
    }
}

static async Task ViewRecipeAsync(IRecipeService recipeService, Guid userId)
{
    Console.Write($"Recipe {nameof(RecipeDto.Id)}: ");
    if (!Guid.TryParse(Console.ReadLine(), out var recipeId))
    {
        Console.WriteLine("Please enter a valid recipe ID.");
        return;
    }

    try
    {
        var recipe = await recipeService.GetAsync(userId, recipeId);
        DisplayRecipe(recipe);
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not retrieve recipe: {exception.Message}");
    }
}

static async Task ViewRecipeByNameAsync(IRecipeService recipeService, Guid userId)
{
    Console.Write($"Recipe {nameof(RecipeDto.Name)}: ");
    var name = Console.ReadLine() ?? string.Empty;

    try
    {
        var recipe = await recipeService.GetByNameAsync(userId, name);
        if (recipe is null)
        {
            Console.WriteLine($"No recipe named '{name}' was found.");
            return;
        }

        DisplayRecipe(recipe);
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not retrieve recipe: {exception.Message}");
    }
}

static void DisplayRecipe(RecipeDto recipe)
{
    Console.WriteLine($"\n{recipe.Name}");
    Console.WriteLine("Categories:");
    foreach (var category in recipe.Categories)
        Console.WriteLine($"- {category.Name}");

    Console.WriteLine("Ingredients:");
    foreach (var ingredient in recipe.RecipeIngredients)
        Console.WriteLine($"- {ingredient.Ingredient.Name}: {ingredient.Quantity} {ingredient.Unit}");

    Console.WriteLine("Preparation:");
    foreach (var step in recipe.PreparationSteps)
        Console.WriteLine($"- {step}");
}

static async Task DeleteRecipeAsync(IRecipeService recipeService, Guid userId)
{
    Console.Write($"Recipe {nameof(RecipeDto.Id)}: ");
    if (!Guid.TryParse(Console.ReadLine(), out var recipeId))
    {
        Console.WriteLine("Please enter a valid recipe ID.");
        return;
    }

    try
    {
        await recipeService.DeleteAsync(userId, recipeId);
        Console.WriteLine("Recipe deleted.");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not delete recipe: {exception.Message}");
    }
}

static async Task CreateIngredientAsync(IIngredientService ingredientService, Guid userId)
{
    Console.Write($"{nameof(IngredientDto.Name)}: ");
    var name = Console.ReadLine() ?? string.Empty;
    Console.Write($"{nameof(IngredientDto.Description)}: ");
    var description = Console.ReadLine() ?? string.Empty;

    try
    {
        var ingredient = await ingredientService.CreateAsync(userId, new IngredientDto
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

static async Task ViewIngredientByNameAsync(IIngredientService ingredientService, Guid userId)
{
    Console.Write($"{nameof(IngredientDto.Name)}: ");
    var name = Console.ReadLine() ?? string.Empty;

    try
    {
        var ingredient = await ingredientService.GetByNameAsync(userId, name);
        if (ingredient is null)
        {
            Console.WriteLine($"No ingredient named '{name}' was found.");
            return;
        }

        Console.WriteLine($"\n{ingredient.Name}\n{ingredient.Description}\nID: {ingredient.Id}");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not retrieve ingredient: {exception.Message}");
    }
}

static async Task CreateCategoryAsync(ICategoryService categoryService, Guid userId)
{
    Console.Write($"{nameof(CategoryDto.Name)}: ");
    var name = Console.ReadLine() ?? string.Empty;
    Console.Write($"{nameof(CategoryDto.Description)}: ");
    var description = Console.ReadLine() ?? string.Empty;

    try
    {
        var category = await categoryService.CreateAsync(userId, new CategoryDto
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

static async Task ViewCategoryAsync(ICategoryService categoryService, Guid userId)
{
    Console.Write($"Category {nameof(CategoryDto.Id)}: ");
    if (!Guid.TryParse(Console.ReadLine(), out var categoryId))
    {
        Console.WriteLine("Please enter a valid category ID.");
        return;
    }

    try
    {
        var category = await categoryService.GetAsync(userId, categoryId);
        Console.WriteLine($"\n{category.Name}\n{category.Description}\nID: {category.Id}");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not retrieve category: {exception.Message}");
    }
}

static async Task ViewCategoryByNameAsync(ICategoryService categoryService, Guid userId)
{
    Console.Write($"{nameof(CategoryDto.Name)}: ");
    var name = Console.ReadLine() ?? string.Empty;

    try
    {
        var category = await categoryService.GetByNameAsync(userId, name);
        if (category is null)
        {
            Console.WriteLine($"No category named '{name}' was found.");
            return;
        }

        Console.WriteLine($"\n{category.Name}\n{category.Description}\nID: {category.Id}");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not retrieve category: {exception.Message}");
    }
}

static async Task UpdateCategoryAsync(ICategoryService categoryService, Guid userId)
{
    Console.Write($"Category {nameof(CategoryDto.Id)}: ");
    if (!Guid.TryParse(Console.ReadLine(), out var categoryId))
    {
        Console.WriteLine("Please enter a valid category ID.");
        return;
    }

    Console.Write($"{nameof(CategoryDto.Name)}: ");
    var name = Console.ReadLine() ?? string.Empty;
    Console.Write($"{nameof(CategoryDto.Description)}: ");
    var description = Console.ReadLine() ?? string.Empty;

    try
    {
        var category = await categoryService.UpdateAsync(userId, categoryId, new CategoryDto
        {
            Name = name,
            Description = description
        });
        Console.WriteLine($"Category updated. ID: {category.Id}");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not update category: {exception.Message}");
    }
}

static async Task DeleteCategoryAsync(ICategoryService categoryService, Guid userId)
{
    Console.Write($"Category {nameof(CategoryDto.Id)}: ");
    if (!Guid.TryParse(Console.ReadLine(), out var categoryId))
    {
        Console.WriteLine("Please enter a valid category ID.");
        return;
    }

    try
    {
        await categoryService.DeleteAsync(userId, categoryId);
        Console.WriteLine("Category deleted.");
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine($"Could not delete category: {exception.Message}");
    }
}
