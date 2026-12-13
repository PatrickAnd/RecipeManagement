using FluentAssertions;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Tests.Domain;

[TestFixture]
public class UserTests
{
    [Test]
    public void StoresUsernameAndInitializesCollections()
    {
        // Act
        var user = new User("account-name");

        // Assert
        user.Username.Should().Be("account-name");
        user.IsSystemAccount.Should().BeFalse();
        user.Recipes.Should().BeEmpty();
        user.Categories.Should().BeEmpty();
        user.FavoriteRecipes.Should().BeEmpty();
    }

    [Test]
    public void MarkAsSystemAccountSetsTheFlag()
    {
        // Arrange
        var user = new User("account-name");

        // Act
        user.MarkAsSystemAccount();

        // Assert
        user.IsSystemAccount.Should().BeTrue();
    }
}
