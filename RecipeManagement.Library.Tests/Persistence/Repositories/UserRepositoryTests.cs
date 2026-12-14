using FluentAssertions;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Persistence.Repositories;

[TestFixture]
public class UserRepositoryTests : UnitTestBase
{
    [Test]
    public async Task AddAndGetUsersByIdAndUsername()
    {
        // Arrange
        var user = new User("repository-user", "password-hash");

        // Act
        var added = await UserRepository.AddAsync(user, CancellationToken.None);
        var byId = await UserRepository.GetByIdAsync(added.Id, CancellationToken.None);
        var byUsername = await UserRepository.GetByUsernameAsync(user.Username, CancellationToken.None);

        // Assert
        added.Should().BeSameAs(user);
        byId.Id.Should().Be(added.Id);
        byUsername!.Username.Should().Be("repository-user");
    }

    [Test]
    public async Task RejectDuplicateUsernameAndReportMissingLookups()
    {
        // Arrange
        await UserRepository.AddAsync(new User("unique-user", "password-hash"), CancellationToken.None);

        // Act
        var duplicate = () => UserRepository.AddAsync(new User("UNIQUE-USER", "password-hash"), CancellationToken.None);
        var missingId = () => UserRepository.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);
        var missingName = await UserRepository.GetByUsernameAsync("unknown-user", CancellationToken.None);

        // Assert
        await duplicate.Should().ThrowAsync<NameConflictException>();
        await missingId.Should().ThrowAsync<NotFoundException>();
        missingName.Should().BeNull();
    }

    [Test]
    public async Task DeleteRemovesUser()
    {
        // Arrange
        var user = await UserRepository.AddAsync(new User("delete-user", "password-hash"), CancellationToken.None);

        // Act
        await UserRepository.DeleteAsync(user, CancellationToken.None);
        var lookup = () => UserRepository.GetByIdAsync(user.Id, CancellationToken.None);

        // Assert
        await lookup.Should().ThrowAsync<NotFoundException>();
    }
}
