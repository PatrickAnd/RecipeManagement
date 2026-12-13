using FluentAssertions;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Tests.Domain;

[TestFixture]
public class UserTests
{
    [Test]
    public void StoresUsernameSystemAccountAndInitializesCollections()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var user = new User("account-name") { Id = id, IsSystemAccount = true };

        // Assert
        user.Id.Should().Be(id);
        user.Username.Should().Be("account-name");
        user.IsSystemAccount.Should().BeTrue();
        user.Recipes.Should().BeEmpty();
        user.Categories.Should().BeEmpty();
        user.FavoriteRecipes.Should().BeEmpty();
    }
}
