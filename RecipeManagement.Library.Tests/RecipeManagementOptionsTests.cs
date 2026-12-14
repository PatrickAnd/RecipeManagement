using FluentAssertions;

namespace RecipeManagement.Library.Tests;

[TestFixture]
public class RecipeManagementOptionsTests
{
    [Test]
    public void ConnectionStringDefaultsToEmptyAndCanBeConfigured()
    {
        // Arrange
        var options = new RecipeManagementOptions();

        // Act
        var defaultConnectionString = options.ConnectionString;
        options.ConnectionString = "Data Source=recipes.db";

        // Assert
        defaultConnectionString.Should().BeEmpty();
        options.ConnectionString.Should().Be("Data Source=recipes.db");
    }
}
