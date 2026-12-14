using FluentAssertions;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Tests.Domain;

[TestFixture]
public class RecipeTests
{
    [Test]
    public void UpdateFromReplacesRecipeValuesAndAssociatedCollections()
    {
        // Arrange
        var user = new User("recipe-owner", "password-hash");
        var firstIngredient = new Ingredient("First", "");
        var secondIngredient = new Ingredient("Second", "");
        var firstCategory = new Category(Guid.NewGuid(), user, "First category", "");
        var secondCategory = new Category(Guid.NewGuid(), user, "Second category", "");
        var original = new Recipe(Guid.NewGuid(), user, "Original", "Before", ["Old step"],
            [new RecipeIngredient(firstIngredient, 1, Unit.Gram)], [firstCategory]);
        var updated = new Recipe(Guid.NewGuid(), new User("other", "password-hash"), "Updated", "After", ["New step"],
            [new RecipeIngredient(secondIngredient, 2, Unit.Liter)], [secondCategory]);

        // Act
        original.UpdateFrom(updated);

        // Assert
        original.User.Should().BeSameAs(user);
        original.Name.Should().Be("Updated");
        original.Description.Should().Be("After");
        original.PreparationSteps.Should().Equal("New step");
        original.RecipeIngredients.Should().ContainSingle().Which.Ingredient.Should().BeSameAs(secondIngredient);
        original.RecipeIngredients.Single().Quantity.Should().Be(2);
        original.Categories.Should().ContainSingle().Which.Should().BeSameAs(secondCategory);
    }
}
