using FluentAssertions;
using RecipeManagement.Library.Persistence.Configuration;

namespace RecipeManagement.Library.Tests.Persistence.Configuration;

[TestFixture]
public class RecipeManagementOptionsValidatorTests
{
    private readonly RecipeManagementOptionsValidator _validator = new();

    [TestCase("Data Source=recipes.db")]
    [TestCase("Data Source=shared;Mode=Memory;Cache=Shared")]
    public void AcceptsConnectionStringWithDataSource(string connectionString)
    {
        // Act
        var result = _validator.Validate(null, new RecipeManagementOptions { ConnectionString = connectionString });

        // Assert
        result.Succeeded.Should().BeTrue();
    }

    [TestCase("", "*must not be empty*")]
    [TestCase("   ", "*must not be empty*")]
    [TestCase("recipes.db", "*is invalid*")]
    [TestCase("Data Source=recipes.db;Colour=Blue", "*is invalid*")]
    [TestCase("Mode=Memory", "*must specify a Data Source*")]
    public void RejectsInvalidConnectionString(string connectionString, string expectedMessage)
    {
        // Act
        var result = _validator.Validate(null, new RecipeManagementOptions { ConnectionString = connectionString });

        // Assert
        result.Failed.Should().BeTrue();
        result.FailureMessage.Should().Match(expectedMessage);
    }
}
