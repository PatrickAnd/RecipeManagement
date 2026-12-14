using FluentAssertions;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Tests.Domain;

[TestFixture]
public class CategoryRecipeTests
{
    [Test]
    public void StoresCategoryAndRecipeRelationship()
    {
        // Arrange
        var user = new User("join-owner", "password-hash");
        var category = new Category(Guid.NewGuid(), user, "Join category", "");
        var recipe = new Recipe(Guid.NewGuid(), user, "Join recipe", "", [], [], [category]);

        // Act
        var link = new CategoryRecipe
        {
            CategoryId = category.Id,
            Category = category,
            RecipeId = recipe.Id,
            Recipe = recipe
        };

        // Assert
        link.CategoryId.Should().Be(category.Id);
        link.Category.Should().BeSameAs(category);
        link.RecipeId.Should().Be(recipe.Id);
        link.Recipe.Should().BeSameAs(recipe);
    }
}
