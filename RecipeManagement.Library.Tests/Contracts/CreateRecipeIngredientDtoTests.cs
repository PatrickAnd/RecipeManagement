using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class CreateRecipeIngredientDtoTests
{
    [Test]
    public void StoresIngredientIdQuantityAndUnit()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var dto = new CreateRecipeIngredientDto { Ingredient = id, Quantity = 2.5m, Unit = UnitDto.Tablespoon };

        // Assert
        dto.Ingredient.Should().Be(id);
        dto.Quantity.Should().Be(2.5m);
        dto.Unit.Should().Be(UnitDto.Tablespoon);
    }
}
