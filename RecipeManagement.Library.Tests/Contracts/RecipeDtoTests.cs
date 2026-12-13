using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class RecipeDtoTests
{
    [Test]
    public void InitializesNestedCollectionsAndStoresRecipeId()
    {
        // Arrange
        var id = Guid.NewGuid();
        var dto = new RecipeDto();

        // Act
        var steps = dto.PreparationSteps;
        var ingredients = dto.RecipeIngredients;
        var categories = dto.Categories;
        var populated = new RecipeDto { Id = id, PreparationSteps = ["Serve"] };

        // Assert
        steps.Should().BeEmpty();
        ingredients.Should().BeEmpty();
        categories.Should().BeEmpty();
        populated.Id.Should().Be(id);
        populated.PreparationSteps.Should().ContainSingle().Which.Should().Be("Serve");
    }
}
