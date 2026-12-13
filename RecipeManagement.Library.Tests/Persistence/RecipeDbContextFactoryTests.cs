using FluentAssertions;
using RecipeManagement.Library.Persistence;

namespace RecipeManagement.Library.Tests.Persistence;

[TestFixture]
public class RecipeDbContextFactoryTests
{
    [Test]
    public void CreateDbContextUsesSqliteProvider()
    {
        // Arrange
        var factory = new RecipeDbContextFactory();

        // Act
        using var context = factory.CreateDbContext([]);

        // Assert
        context.Database.ProviderName.Should().Contain("Sqlite");
    }
}
