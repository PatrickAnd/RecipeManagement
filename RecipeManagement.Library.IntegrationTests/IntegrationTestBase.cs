using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.IntegrationTests;

public abstract class IntegrationTestBase
{
    protected const string Password = "integration-password";
    protected const string AdminPassword = "integration-admin-password";

    private SqliteConnection _keepAliveConnection = null!;
    private ServiceProvider _serviceProvider = null!;
    private AsyncServiceScope _scope;

    protected IUserService Users { get; private set; } = null!;
    protected IIngredientService Ingredients { get; private set; } = null!;
    protected ICategoryService Categories { get; private set; } = null!;
    protected IRecipeService Recipes { get; private set; } = null!;
    protected AuthenticatedUser Admin { get; private set; } = null!;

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
        await scopedServices.GetRequiredService<IDatabaseInitializer>().InitializeAsync(AdminPassword);
        Users = scopedServices.GetRequiredService<IUserService>();
        Ingredients = scopedServices.GetRequiredService<IIngredientService>();
        Categories = scopedServices.GetRequiredService<ICategoryService>();
        Recipes = scopedServices.GetRequiredService<IRecipeService>();
        Admin = await Users.AuthenticateAsync("admin", AdminPassword);
    }

    [TearDown]
    public async Task TearDownAsync()
    {
        await _scope.DisposeAsync();
        await _serviceProvider.DisposeAsync();
        await _keepAliveConnection.DisposeAsync();
    }

    protected async Task<AuthenticatedUser> RegisterAsync(string username)
    {
        await Users.CreateAsync(Admin, username, Password);
        return await Users.AuthenticateAsync(username, Password);
    }

    protected async Task<AuthenticatedUser> CreateDeletedUserAsync()
    {
        var user = await RegisterAsync("deleted-after-login");
        await Users.DeleteAsync(user, user.Id);
        return user;
    }

    protected async Task<RecipeSetup> CreateRecipeAsync(string username, string recipeName)
    {
        var user = await RegisterAsync(username);
        var category = await Categories.CreateAsync(user,
            new CreateCategoryDto { Name = $"{recipeName}-category" });
        var ingredient = await Ingredients.CreateAsync(user,
            new CreateIngredientDto { Name = $"{recipeName}-ingredient" });
        var recipe = await Recipes.CreateAsync(user, BuildRecipeInput(recipeName, category.Id, ingredient.Id));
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

    protected sealed record RecipeSetup(AuthenticatedUser User, CategoryDto Category, IngredientDto Ingredient, RecipeDto Recipe);
}
