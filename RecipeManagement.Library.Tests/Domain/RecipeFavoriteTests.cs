using FluentAssertions;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Tests.Domain;

[TestFixture]
public class RecipeFavoriteTests
{
    [Test]
    public void ConstructorStoresFavoriteRelationships()
    {
        // Arrange
        var user = new User("favorite-owner", "password-hash");
        var recipe = new Recipe(Guid.NewGuid(), user, "Favorite", "", [], [], []);

        // Act
        var favorite = new RecipeFavorite(user, recipe);

        // Assert
        favorite.User.Should().BeSameAs(user);
        favorite.Recipe.Should().BeSameAs(recipe);
    }
}
