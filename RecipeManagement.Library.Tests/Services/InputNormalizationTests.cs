using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Services;

[TestFixture]
public class InputNormalizationTests : UnitTestBase
{
    [Test]
    public async Task InvalidRecipeIsRejectedBeforeAnythingIsSaved()
    {
        // Arrange
        var input = new CreateRecipeDto
        {
            Name = "zero-quantity",
            PreparationSteps = ["Prepare"],
            Categories = [Category.Id],
            RecipeIngredients = [new CreateRecipeIngredientDto { Ingredient = Ingredient.Id, Quantity = 0, Unit = UnitDto.Gram }]
        };

        // Act
        var act = () => Recipes.CreateAsync(User, input);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>().WithMessage("*greater than zero*");
        (await Recipes.GetByNameAsync(User, "zero-quantity")).Should().BeNull();
    }
}
