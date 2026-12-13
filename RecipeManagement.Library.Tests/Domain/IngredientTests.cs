using FluentAssertions;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Tests.Domain;

[TestFixture]
public class IngredientTests
{
    [Test]
    public void StoresConstructorValues()
    {
        // Act
        var ingredient = new Ingredient("Flour", "Plain");

        // Assert
        ingredient.Name.Should().Be("Flour");
        ingredient.Description.Should().Be("Plain");
    }
}
