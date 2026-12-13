using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.DependencyInjection;

namespace RecipeManagement.Library.IntegrationTests;

public abstract class IntegrationTestBase
{
    private SqliteConnection _keepAliveConnection = null!;
    private ServiceProvider _serviceProvider = null!;
    private AsyncServiceScope _scope;

    protected IUserService Users { get; private set; } = null!;
    protected IIngredientService Ingredients { get; private set; } = null!;
    protected ICategoryService Categories { get; private set; } = null!;
    protected IRecipeService Recipes { get; private set; } = null!;

    [SetUp]
    public async Task SetUpAsync()
    {
        var connectionString = $"Data Source={Guid.NewGuid():N};Mode=Memory;Cache=Shared";
        _keepAliveConnection = new SqliteConnection(connectionString);
        await _keepAliveConnection.OpenAsync();

        var services = new ServiceCollection();
        services.AddRecipeManagement(options => options.ConnectionString = connectionString);
        _serviceProvider = services.BuildServiceProvider();
        _scope = _serviceProvider.CreateAsyncScope();

        var scopedServices = _scope.ServiceProvider;
        await scopedServices.GetRequiredService<IDatabaseInitializer>().InitializeAsync();
        Users = scopedServices.GetRequiredService<IUserService>();
        Ingredients = scopedServices.GetRequiredService<IIngredientService>();
        Categories = scopedServices.GetRequiredService<ICategoryService>();
        Recipes = scopedServices.GetRequiredService<IRecipeService>();
    }

    [TearDown]
    public async Task TearDownAsync()
    {
        await _scope.DisposeAsync();
        await _serviceProvider.DisposeAsync();
        await _keepAliveConnection.DisposeAsync();
    }

    protected async Task<RecipeSetup> CreateRecipeAsync(string username, string recipeName)
    {
        var user = await Users.CreateAsync(username);
        var category = await Categories.CreateAsync(user.Id,
            new CreateCategoryDto { Name = $"{recipeName}-category" });
        var ingredient = await Ingredients.CreateAsync(user.Id,
            new CreateIngredientDto { Name = $"{recipeName}-ingredient" });
        var recipe = await Recipes.CreateAsync(user.Id, BuildRecipeInput(recipeName, category.Id, ingredient.Id));
        return new RecipeSetup(user, category, ingredient, recipe);
    }

    protected static CreateRecipeDto BuildRecipeInput(string name, Guid categoryId, Guid ingredientId) => new()
    {
        Name = name,
        Description = "Description",
        PreparationSteps = ["Prepare"],
        Categories = [categoryId],
        RecipeIngredients = [new CreateRecipeIngredientDto
        {
            Ingredient = ingredientId,
            Quantity = 1,
            Unit = UnitDto.Gram
        }]
    };

    protected sealed record RecipeSetup(UserDto User, CategoryDto Category, IngredientDto Ingredient, RecipeDto Recipe);
}
