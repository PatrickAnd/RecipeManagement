using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class CreateRecipeDtoTests
{
    [Test]
    public void InitializesCollectionsAndStoresCategoriesAndIngredients()
    {
        // Arrange
        var category = Guid.NewGuid();
        var ingredient = Guid.NewGuid();
        var dto = new CreateRecipeDto();

        // Act
        var defaultSteps = dto.PreparationSteps;
        var defaultIngredients = dto.RecipeIngredients;
        var defaultCategories = dto.Categories;
        dto = new CreateRecipeDto
        {
            Name = "Rice bowl",
            Description = "Simple",
            PreparationSteps = ["Cook"],
            Categories = [category],
            RecipeIngredients = [new CreateRecipeIngredientDto { Ingredient = ingredient, Quantity = 1, Unit = UnitDto.Gram }]
        };

        // Assert
        defaultSteps.Should().BeEmpty();
        defaultIngredients.Should().BeEmpty();
        defaultCategories.Should().BeEmpty();
        dto.Name.Should().Be("Rice bowl");
        dto.Description.Should().Be("Simple");
        dto.Categories.Should().ContainSingle().Which.Should().Be(category);
        dto.RecipeIngredients.Should().ContainSingle().Which.Ingredient.Should().Be(ingredient);
    }
}
