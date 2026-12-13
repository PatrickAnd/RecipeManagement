using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RecipeManagement.Library.DependencyInjection;
using RecipeManagement.Library.Persistence.Configuration;

namespace RecipeManagement.Library.Tests.DependencyInjection;

[TestFixture]
public class ServiceCollectionExtensionsTests
{
    [Test]
    public void AddRecipeManagementRegistersServicesAndConnectionOptions()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddRecipeManagement(options => options.ConnectionString = "Data Source=unit-tests.db");
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        // Act
        var configuredOptions = provider.GetRequiredService<IOptions<PersistenceOptions>>().Value;
        var userService = scope.ServiceProvider.GetRequiredService<IUserService>();
        var categoryService = scope.ServiceProvider.GetRequiredService<ICategoryService>();
        var ingredientService = scope.ServiceProvider.GetRequiredService<IIngredientService>();
        var recipeService = scope.ServiceProvider.GetRequiredService<IRecipeService>();
        var initializer = scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>();

        // Assert
        configuredOptions.ConnectionString.Should().Be("Data Source=unit-tests.db");
        userService.Should().NotBeNull();
        categoryService.Should().NotBeNull();
        ingredientService.Should().NotBeNull();
        recipeService.Should().NotBeNull();
        initializer.Should().NotBeNull();
    }

    [Test]
    public void InvalidConnectionStringFailsWhenTheDatabaseContextIsCreated()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddRecipeManagement(options => options.ConnectionString = " ");
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        // Act
        var resolve = () => scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>();

        // Assert
        resolve.Should().Throw<OptionsValidationException>().WithMessage("*must not be empty*");
    }
}
