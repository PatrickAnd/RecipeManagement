using FluentAssertions;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Services;

[TestFixture]
public class ConflictHandlingTests : UnitTestBase
{
    [Test]
    public async Task FailedRecipeUpdateLeavesTheStoredRecipeUnchanged()
    {
        // Arrange
        var recipe = await CreateRecipeAsync(User, "keep-me", Category.Id, Ingredient.Id, "Original");
        var other = await CreateRecipeAsync(User, "taken-name", Category.Id, Ingredient.Id);
        var conflicting = BuildRecipe(other.Name, Category.Id, Ingredient.Id, "Changed");

        // Act
        var act = () => Recipes.UpdateAsync(User, recipe.Id, conflicting);

        // Assert
        await act.Should().ThrowAsync<NameConflictException>().WithMessage("*taken-name*");
        var stored = await Recipes.GetByIdAsync(User, recipe.Id);
        stored.Name.Should().Be("keep-me");
        stored.Description.Should().Be("Original");
    }
}
