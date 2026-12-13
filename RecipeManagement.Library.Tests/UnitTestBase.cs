using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.DependencyInjection;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Persistence;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services;
using RecipeManagement.Library.Services.Validation;

namespace RecipeManagement.Library.Tests;

public abstract class UnitTestBase
{
    private SqliteConnection _connection = null!;

    internal RecipeDbContext Context { get; private set; } = null!;
    internal IUserRepository UserRepository { get; private set; } = null!;
    internal ICategoryRepository CategoryRepository { get; private set; } = null!;
    internal IIngredientRepository IngredientRepository { get; private set; } = null!;
    internal IRecipeRepository RecipeRepository { get; private set; } = null!;
    protected IUserService Users { get; private set; } = null!;
    protected ICategoryService Categories { get; private set; } = null!;
    protected IIngredientService Ingredients { get; private set; } = null!;
    protected IRecipeService Recipes { get; private set; } = null!;
    protected UserDto User { get; private set; } = null!;
    protected CategoryDto Category { get; private set; } = null!;
    protected IngredientDto Ingredient { get; private set; } = null!;

    [SetUp]
    public async Task SetUpAsync()
    {
        _connection = new SqliteConnection($"Data Source={Guid.NewGuid():N};Mode=Memory;Cache=Shared");
        await _connection.OpenAsync();
        var options = new DbContextOptionsBuilder<RecipeDbContext>()
            .UseSqlite(_connection)
            .Options;
        Context = new RecipeDbContext(options);
        await Context.Database.MigrateAsync();

        UserRepository = new UserRepository(Context);
        CategoryRepository = new CategoryRepository(Context);
        IngredientRepository = new IngredientRepository(Context);
        RecipeRepository = new RecipeRepository(Context);
        Users = new UserService(UserRepository, new UsernameValidator());
        Categories = new CategoryService(CategoryRepository, UserRepository, new CategoryInputValidator());
        Ingredients = new IngredientService(IngredientRepository, UserRepository, new IngredientInputValidator());
        Recipes = new RecipeService(RecipeRepository, UserRepository, CategoryRepository, IngredientRepository,
            new RecipeInputValidator());
        await new DatabaseInitializer(Context).InitializeAsync();

        User = await Users.CreateAsync("unit-owner");
        Category = await Categories.CreateAsync(User.Id, new CreateCategoryDto { Name = "unit-category" });
        Ingredient = await Ingredients.CreateAsync(User.Id, new CreateIngredientDto { Name = "unit-ingredient" });
    }

    [TearDown]
    public async Task TearDownAsync()
    {
        await Context.DisposeAsync();
        await _connection.DisposeAsync();
    }

    protected async Task<RecipeDto> CreateRecipeAsync(Guid userId, string name, Guid categoryId, Guid ingredientId,
        string description = "Description") =>
        await Recipes.CreateAsync(userId, BuildRecipe(name, categoryId, ingredientId, description));

    protected static CreateRecipeDto BuildRecipe(string name, Guid categoryId, Guid ingredientId,
        string description = "Description", UnitDto unit = UnitDto.Gram) => new()
    {
        Name = name,
        Description = description,
        PreparationSteps = ["Prepare"],
        Categories = [categoryId],
        RecipeIngredients = [new CreateRecipeIngredientDto { Ingredient = ingredientId, Quantity = 1, Unit = unit }]
    };
}
