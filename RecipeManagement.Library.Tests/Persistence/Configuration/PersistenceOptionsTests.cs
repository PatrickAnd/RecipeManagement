using FluentAssertions;
using RecipeManagement.Library.Persistence.Configuration;

namespace RecipeManagement.Library.Tests.Persistence.Configuration;

[TestFixture]
public class PersistenceOptionsTests
{
    [Test]
    public void ConnectionStringDefaultsToEmptyAndCanBeConfigured()
    {
        // Arrange
        var options = new PersistenceOptions();

        // Act
        var defaultConnectionString = options.ConnectionString;
        options.ConnectionString = "Data Source=recipes.db";

        // Assert
        defaultConnectionString.Should().BeEmpty();
        options.ConnectionString.Should().Be("Data Source=recipes.db");
    }
}
