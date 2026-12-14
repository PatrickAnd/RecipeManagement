using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.IntegrationTests;

[TestFixture]
public class UserServiceTests : IntegrationTestBase
{
    [Test]
    public async Task CreateReadAndDeleteRegularUser()
    {
        // Arrange
        var user = await RegisterAsync("api-user");

        // Act
        var byId = await Users.GetAsync(user.Id);
        var byUsername = await Users.GetByUsernameAsync(user.Username);
        await Users.DeleteAsync(user, user.Id);
        var missingUser = () => Users.GetAsync(user.Id);

        // Assert
        byId.Should().BeEquivalentTo(user);
        byUsername.Should().BeEquivalentTo(user);
        await missingUser.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task RejectInvalidConflictingAndProtectedUserOperations()
    {
        // Arrange
        var deletedUser = await CreateDeletedUserAsync();
        var existing = await RegisterAsync("existing-user");
        var admin = await Users.GetByUsernameAsync("admin");

        // Act
        var blankUsername = () => Users.CreateAsync(" ", Password);
        var duplicateUsername = () => Users.CreateAsync("EXISTING-USER", Password);
        var missingRequester = () => Users.DeleteAsync(deletedUser, existing.Id);
        var missingTarget = () => Users.DeleteAsync(existing, Guid.NewGuid());
        var protectedAccount = () => Users.DeleteAsync(existing, admin.Id);

        // Assert
        await blankUsername.Should().ThrowAsync<ArgumentException>();
        await duplicateUsername.Should().ThrowAsync<NameConflictException>();
        await missingRequester.Should().ThrowAsync<NotFoundException>();
        await missingTarget.Should().ThrowAsync<NotFoundException>();
        await protectedAccount.Should().ThrowAsync<RuleViolationException>()
            .WithMessage("Cannot delete system account.");
    }

    [Test]
    public async Task RegisterAuthenticateAndChangePassword()
    {
        // Arrange
        var user = await RegisterAsync("login-user");

        // Act
        var authenticated = await Users.AuthenticateAsync("LOGIN-USER", Password);
        await Users.ChangePasswordAsync(user, Password, "changed-password");
        var withOldPassword = () => Users.AuthenticateAsync(user.Username, Password);
        var withNewPassword = await Users.AuthenticateAsync(user.Username, "changed-password");
        var admin = await Users.AuthenticateAsync("admin", AdminPassword);

        // Assert
        authenticated.Should().BeEquivalentTo(user);
        await withOldPassword.Should().ThrowAsync<AuthenticationFailedException>();
        withNewPassword.Should().BeEquivalentTo(user);
        admin.Username.Should().Be("admin");
    }
}
