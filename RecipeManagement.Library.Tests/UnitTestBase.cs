using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Testing;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Persistence;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services;
using RecipeManagement.Library.Services.Security;
using RecipeManagement.Library.Services.Validation;

namespace RecipeManagement.Library.Tests;

public abstract class UnitTestBase
{
    protected const string Password = "unit-test-password";
    protected const string AdminPassword = "admin-test-password";

    private SqliteConnection _connection = null!;

    internal RecipeDbContext Context { get; private set; } = null!;
    internal IUserRepository UserRepository { get; private set; } = null!;
    internal ICategoryRepository CategoryRepository { get; private set; } = null!;
    internal IIngredientRepository IngredientRepository { get; private set; } = null!;
    internal IRecipeRepository RecipeRepository { get; private set; } = null!;

    internal IPasswordHasher PasswordHasher { get; } = new Pbkdf2PasswordHasher(iterations: 1_000);
    internal FakeLogCollector Logs { get; private set; } = null!;
    protected IUserService Users { get; private set; } = null!;
    protected ICategoryService Categories { get; private set; } = null!;
    protected IIngredientService Ingredients { get; private set; } = null!;
    protected IRecipeService Recipes { get; private set; } = null!;
    protected AuthenticatedUser Admin { get; private set; } = null!;
    protected AuthenticatedUser User { get; private set; } = null!;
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
        Logs = new FakeLogCollector();

        UserRepository = new UserRepository(Context);
        CategoryRepository = new CategoryRepository(Context);
        IngredientRepository = new IngredientRepository(Context);
        RecipeRepository = new RecipeRepository(Context);
        Users = new UserService(UserRepository, new UsernameValidator(), new PasswordValidator(), PasswordHasher,
            new FakeLogger<UserService>(Logs));
        Categories = new CategoryService(CategoryRepository, UserRepository, new CategoryInputValidator(),
            new FakeLogger<CategoryService>(Logs));
        Ingredients = new IngredientService(IngredientRepository, UserRepository, new IngredientInputValidator());
        Recipes = new RecipeService(RecipeRepository, UserRepository, CategoryRepository, IngredientRepository,
            new RecipeInputValidator(), new FakeLogger<RecipeService>(Logs));
        await CreateDatabaseInitializer().InitializeAsync(AdminPassword);
        Admin = await Users.AuthenticateAsync("admin", AdminPassword);

        User = LogIn(await Users.CreateAsync(Admin, "unit-owner", Password));
        Category = await Categories.CreateAsync(User, new CreateCategoryDto { Name = "unit-category" });
        Ingredient = await Ingredients.CreateAsync(User, new CreateIngredientDto { Name = "unit-ingredient" });
        Logs.Clear();
    }

    protected static AuthenticatedUser LogIn(UserDto user) => new(user.Id, user.Username);

    protected static AuthenticatedUser LogIn(Guid userId) => new(userId, "unknown-user");

    internal DatabaseInitializer CreateDatabaseInitializer() =>
        CreateDatabaseInitializer(Context);

    internal DatabaseInitializer CreateDatabaseInitializer(RecipeDbContext context) =>
        new(context, new PasswordValidator(), PasswordHasher, new FakeLogger<DatabaseInitializer>(Logs));

    [TearDown]
    public async Task TearDownAsync()
    {
        await Context.DisposeAsync();
        await _connection.DisposeAsync();
    }

    protected async Task<RecipeDto> CreateRecipeAsync(AuthenticatedUser user, string name, Guid categoryId,
        Guid ingredientId, string description = "Description") =>
        await Recipes.CreateAsync(user, BuildRecipe(name, categoryId, ingredientId, description));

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
