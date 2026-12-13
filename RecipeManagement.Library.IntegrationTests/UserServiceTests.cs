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
        var user = await Users.CreateAsync("api-user");

        // Act
        var byId = await Users.GetAsync(user.Id);
        var byUsername = await Users.GetByUsernameAsync(user.Username);
        await Users.DeleteAsync(user.Id, user.Username);
        var missingUser = () => Users.GetAsync(user.Id);

        // Assert
        byId.Should().BeEquivalentTo(user);
        byUsername.Should().BeEquivalentTo(user);
        await missingUser.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Test]
    public async Task RejectInvalidConflictingAndProtectedUserOperations()
    {
        // Arrange
        var existing = await Users.CreateAsync("existing-user");
        var admin = await Users.GetByUsernameAsync("admin");

        // Act
        var blankUsername = () => Users.CreateAsync(" ");
        var duplicateUsername = () => Users.CreateAsync("EXISTING-USER");
        var missingRequester = () => Users.DeleteAsync(Guid.NewGuid(), existing.Username);
        var missingTarget = () => Users.DeleteAsync(existing.Id, "missing-user");
        var protectedAccount = () => Users.DeleteAsync(existing.Id, admin.Username);

        // Assert
        await blankUsername.Should().ThrowAsync<ArgumentException>();
        await duplicateUsername.Should().ThrowAsync<NameConflictException>();
        await missingRequester.Should().ThrowAsync<KeyNotFoundException>();
        await missingTarget.Should().ThrowAsync<KeyNotFoundException>();
        await protectedAccount.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Cannot delete system account.");
    }
}
