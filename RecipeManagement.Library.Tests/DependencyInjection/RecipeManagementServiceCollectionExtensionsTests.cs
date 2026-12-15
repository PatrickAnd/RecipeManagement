using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace RecipeManagement.Library.Tests.DependencyInjection;

[TestFixture]
public class RecipeManagementServiceCollectionExtensionsTests
{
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
