using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Services;

[TestFixture]
public class ConflictHandlingTests : UnitTestBase
{
    [Test]
    public async Task ServicesStayUsableAfterANameConflict()
    {
        // Arrange
        var duplicate = () => Categories.CreateAsync(User, new CreateCategoryDto { Name = Category.Name });
        await duplicate.Should().ThrowAsync<NameConflictException>();

        // Act
        var next = await Categories.CreateAsync(User, new CreateCategoryDto { Name = "after-conflict" });

        // Assert
        next.Name.Should().Be("after-conflict");
        (await Categories.GetByNameAsync(User, "after-conflict"))!.Id.Should().Be(next.Id);
    }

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

    [Test]
    public async Task NameConflictKeepsTheDatabaseErrorAsInnerException()
    {
        // Act
        var act = () => Users.CreateAsync(Admin, User.Username, Password);

        // Assert
        var thrown = await act.Should().ThrowAsync<NameConflictException>();
        thrown.Which.InnerException.Should().NotBeNull();
    }
}
