using FluentAssertions;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Tests.Domain;

[TestFixture]
public class RecipeFavoriteTests
{
    [Test]
    public void ConstructorAndObjectInitializerStoreFavoriteRelationships()
    {
        // Arrange
        var user = new User("favorite-owner");
        var recipe = new Recipe(Guid.NewGuid(), user, "Favorite", "", [], [], []);

        // Act
        var favorite = new RecipeFavorite(user, recipe);
        var efFavorite = new RecipeFavorite
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            User = user,
            RecipeId = recipe.Id,
            Recipe = recipe
        };

        // Assert
        favorite.User.Should().BeSameAs(user);
        favorite.Recipe.Should().BeSameAs(recipe);
        efFavorite.Id.Should().NotBeEmpty();
        efFavorite.UserId.Should().Be(user.Id);
        efFavorite.RecipeId.Should().Be(recipe.Id);
    }
}
