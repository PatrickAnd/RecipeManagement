using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class CreateIngredientDtoTests
{
    [Test]
    public void StoresIngredientNameAndDescription()
    {
        // Act
        var dto = new CreateIngredientDto { Name = "Rice", Description = "Long grain" };

        // Assert
        dto.Name.Should().Be("Rice");
        dto.Description.Should().Be("Long grain");
    }
}
