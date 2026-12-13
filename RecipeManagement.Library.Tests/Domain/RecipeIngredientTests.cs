using FluentAssertions;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Tests.Domain;

[TestFixture]
public class RecipeIngredientTests
{
    [Test]
    public void StoresIngredientQuantityAndUnit()
    {
        // Arrange
        var ingredient = new Ingredient("Sugar", "");

        // Act
        var recipeIngredient = new RecipeIngredient(ingredient, 1.5m, Unit.Tablespoon);

        // Assert
        recipeIngredient.Ingredient.Should().BeSameAs(ingredient);
        recipeIngredient.Quantity.Should().Be(1.5m);
        recipeIngredient.Unit.Should().Be(Unit.Tablespoon);
    }
}
