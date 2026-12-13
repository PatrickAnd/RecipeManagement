using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class IngredientDtoTests
{
    [Test]
    public void StoresIdNameAndDescription()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var dto = new IngredientDto { Id = id, Name = "Rice", Description = "Long grain" };

        // Assert
        dto.Id.Should().Be(id);
        dto.Name.Should().Be("Rice");
        dto.Description.Should().Be("Long grain");
    }
}
