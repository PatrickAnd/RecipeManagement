using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class RecipeIngredientBaseDtoTests
{
    [Test]
    public void DerivedRecipeIngredientContractsShareQuantityAndUnit()
    {
        // Arrange
        RecipeIngredientBaseDto input = new CreateRecipeIngredientDto();
        RecipeIngredientBaseDto output = new RecipeIngredientDto();

        // Act
        input = new CreateRecipeIngredientDto { Quantity = 3, Unit = UnitDto.Liter };
        output = new RecipeIngredientDto { Quantity = input.Quantity, Unit = input.Unit };

        // Assert
        input.Quantity.Should().Be(3);
        input.Unit.Should().Be(UnitDto.Liter);
        output.Quantity.Should().Be(input.Quantity);
        output.Unit.Should().Be(input.Unit);
    }
}
