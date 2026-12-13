using FluentAssertions;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Tests.Domain;

[TestFixture]
public class IngredientTests
{
    [Test]
    public void StoresInitializedValues()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var ingredient = new Ingredient { Id = id, Name = "Flour", Description = "Plain" };

        // Assert
        ingredient.Id.Should().Be(id);
        ingredient.Name.Should().Be("Flour");
        ingredient.Description.Should().Be("Plain");
    }
}
