using FluentAssertions;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Tests.Domain;

[TestFixture]
public class RecipeIngredientTests
{
    [Test]
    public void StoresIngredientQuantityUnitAndId()
    {
        // Arrange
        var ingredient = new Ingredient { Name = "Sugar" };
        var id = Guid.NewGuid();

        // Act
        var recipeIngredient = new RecipeIngredient
        {
            Id = id,
            Ingredient = ingredient,
            Quantity = 1.5m,
            Unit = Unit.Tablespoon
        };

        // Assert
        recipeIngredient.Id.Should().Be(id);
        recipeIngredient.Ingredient.Should().BeSameAs(ingredient);
        recipeIngredient.Quantity.Should().Be(1.5m);
        recipeIngredient.Unit.Should().Be(Unit.Tablespoon);
    }
}
