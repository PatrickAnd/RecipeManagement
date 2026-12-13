using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class CreateIngredientDtoTests
{
    [Test]
    public void StoresIngredientNameAndDescription()
    {
        // Arrange
        var dto = new CreateIngredientDto();

        // Act
        dto.Name = "Rice";
        dto.Description = "Long grain";

        // Assert
        dto.Name.Should().Be("Rice");
        dto.Description.Should().Be("Long grain");
    }
}
