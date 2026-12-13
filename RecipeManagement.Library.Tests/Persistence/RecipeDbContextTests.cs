using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Tests.Persistence;

[TestFixture]
public class RecipeDbContextTests : UnitTestBase
{
    [Test]
    public void ExposesSetsAndRestrictsDeletingLinkedIngredientsAndCategories()
    {
        // Arrange
        var model = Context.Model;

        // Act
        var ingredientForeignKey = model.FindEntityType(typeof(RecipeIngredient))!.GetForeignKeys()
            .Single(foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Ingredient));
        var categoryForeignKey = model.FindEntityType(typeof(CategoryRecipe))!.GetForeignKeys()
            .Single(foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Category));

        // Assert
        Context.Recipes.Should().NotBeNull();
        Context.Users.Should().NotBeNull();
        Context.Ingredients.Should().NotBeNull();
        Context.Categories.Should().NotBeNull();
        Context.FavoriteRecipes.Should().NotBeNull();
        ingredientForeignKey.DeleteBehavior.Should().Be(DeleteBehavior.Restrict);
        categoryForeignKey.DeleteBehavior.Should().Be(DeleteBehavior.Restrict);
    }
}
