using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.IntegrationTests;

public abstract class IntegrationTestBase
{
    protected const string AdminPassword = "integration-admin-password";
    protected const string Password = "integration-password";

    private string _connectionString = null!;
    private SqliteConnection _keepAliveConnection = null!;
    private ServiceProvider _application = null!;

    protected sealed record Services(
        IDatabaseInitializer Initializer,
        IUserService Users,
        IIngredientService Ingredients,
        ICategoryService Categories,
        IRecipeService Recipes);

    [SetUp]
    public async Task StartWithEmptyDatabaseAsync()
    {
        _connectionString = $"Data Source={Guid.NewGuid():N};Mode=Memory;Cache=Shared";
        _keepAliveConnection = new SqliteConnection(_connectionString);
        await _keepAliveConnection.OpenAsync();
        _application = StartApplication();
    }

    [TearDown]
    public async Task StopAsync()
    {
        await _application.DisposeAsync();
        await _keepAliveConnection.DisposeAsync();
    }

    protected async Task RestartAsync()
    {
        await _application.DisposeAsync();
        _application = StartApplication();
    }

    /// <summary>
    /// Jeder Schritt läuft wie in einem Host in einem eigenen Scope, damit kein Change Tracker fehlendes Nachladen aus
    /// der Datenbank verdeckt.
    /// </summary>
    protected async Task<T> StepAsync<T>(Func<Services, Task<T>> step)
    {
        await using var scope = _application.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        return await step(new Services(
            provider.GetRequiredService<IDatabaseInitializer>(),
            provider.GetRequiredService<IUserService>(),
            provider.GetRequiredService<IIngredientService>(),
            provider.GetRequiredService<ICategoryService>(),
            provider.GetRequiredService<IRecipeService>()));
    }

    protected Task StepAsync(Func<Services, Task> step) =>
        StepAsync(async services =>
        {
            await step(services);
            return true;
        });

    protected async Task<AuthenticatedUser> SetUpAdminAsync()
    {
        await StepAsync(app => app.Initializer.InitializeAsync(AdminPassword));
        return await StepAsync(app => app.Users.AuthenticateAsync("admin", AdminPassword));
    }

    protected async Task<AuthenticatedUser> RegisterAsync(AuthenticatedUser creator, string username)
    {
        await StepAsync(app => app.Users.CreateAsync(creator, username, Password));
        return await StepAsync(app => app.Users.AuthenticateAsync(username, Password));
    }

    protected static CreateRecipeDto Recipe(string name, Guid categoryId, Guid ingredientId,
        decimal quantity = 1, UnitDto unit = UnitDto.Gram) => new()
    {
        Name = name,
        PreparationSteps = ["Prepare"],
        Categories = [categoryId],
        RecipeIngredients = [new CreateRecipeIngredientDto { Ingredient = ingredientId, Quantity = quantity, Unit = unit }]
    };

    protected static async Task<Exception?> CaptureFailureAsync(Func<Task> action)
    {
        try
        {
            await action();
            return null;
        }
        catch (Exception exception)
        {
            return exception;
        }
    }

    private ServiceProvider StartApplication() =>
        new ServiceCollection()
            .AddRecipeManagement(options => options.ConnectionString = _connectionString)
            .BuildServiceProvider();
}
