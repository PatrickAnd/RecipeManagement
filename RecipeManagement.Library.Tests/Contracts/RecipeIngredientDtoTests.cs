using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class RecipeIngredientDtoTests
{
    [Test]
    public void StoresNestedIngredientAndPortion()
    {
        // Arrange
        var ingredient = new IngredientDto { Name = "Oats" };

        // Act
        var dto = new RecipeIngredientDto { Ingredient = ingredient, Quantity = 50, Unit = UnitDto.Gram };

        // Assert
        dto.Ingredient.Should().BeSameAs(ingredient);
        dto.Quantity.Should().Be(50);
        dto.Unit.Should().Be(UnitDto.Gram);
    }
}
