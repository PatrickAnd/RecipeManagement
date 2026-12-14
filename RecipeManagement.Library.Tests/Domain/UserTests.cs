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
        var user = new User("account-name", "password-hash");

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
        var user = new User("account-name", "password-hash");

        // Act
        user.MarkAsSystemAccount();

        // Assert
        user.IsSystemAccount.Should().BeTrue();
    }

    [Test]
    public void ChangePasswordHashReplacesTheHash()
    {
        // Arrange
        var user = new User("account-name", "password-hash");

        // Act
        user.ChangePasswordHash("new-hash");

        // Assert
        user.PasswordHash.Should().Be("new-hash");
        user.HasPassword.Should().BeTrue();
    }

    [Test]
    public void UserWithEmptyHashHasNoPassword()
    {
        // Act
        var user = new User("account-name", string.Empty);

        // Assert
        user.HasPassword.Should().BeFalse();
    }
}
