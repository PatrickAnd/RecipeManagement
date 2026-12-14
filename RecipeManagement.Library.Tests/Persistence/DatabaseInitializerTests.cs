using FluentAssertions;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Persistence;

namespace RecipeManagement.Library.Tests.Persistence;

[TestFixture]
public class DatabaseInitializerTests : UnitTestBase
{
    [Test]
    public async Task InitializeCreatesProtectedAdminAccount()
    {
        // Arrange
        await RemoveAdminAsync();

        // Act
        await CreateDatabaseInitializer().InitializeAsync(AdminPassword);
        var admin = (await UserRepository.GetByUsernameAsync("admin", CancellationToken.None))!;

        // Assert
        admin.IsSystemAccount.Should().BeTrue();
    }

    [Test]
    public async Task InitializeMarksAnExistingAdminAsProtected()
    {
        // Arrange
        var admin = (await UserRepository.GetByUsernameAsync("admin", CancellationToken.None))!;
        Context.Entry(admin).Property(user => user.IsSystemAccount).CurrentValue = false;
        await Context.SaveChangesAsync();

        // Act
        await CreateDatabaseInitializer().InitializeAsync();
        var initializedAdmin = (await UserRepository.GetByUsernameAsync("admin", CancellationToken.None))!;

        // Assert
        initializedAdmin.IsSystemAccount.Should().BeTrue();
    }

    [Test]
    public async Task InitializeGivesTheSystemAccountTheGivenPassword()
    {
        // Arrange
        await RemoveAdminAsync();

        // Act
        await CreateDatabaseInitializer().InitializeAsync("first-admin-password");
        var admin = await Users.AuthenticateAsync("admin", "first-admin-password");

        // Assert
        admin.Username.Should().Be("admin");
    }

    [Test]
    public async Task InitializeKeepsAnExistingAdminPassword()
    {
        // Arrange
        var admin = await Users.AuthenticateAsync("admin", AdminPassword);
        await Users.ChangePasswordAsync(admin, AdminPassword, "changed-admin-password");

        // Act
        await CreateDatabaseInitializer().InitializeAsync("other-admin-password");

        // Assert
        (await Users.AuthenticateAsync("admin", "changed-admin-password")).Id.Should().Be(admin.Id);
    }

    [Test]
    public async Task InitializeSetsThePasswordForASystemAccountWithoutOne()
    {
        // Arrange
        var admin = await RemoveAdminPasswordAsync();

        // Act
        await CreateDatabaseInitializer().InitializeAsync(AdminPassword);

        // Assert
        (await Users.AuthenticateAsync("admin", AdminPassword)).Id.Should().Be(admin.Id);
    }

    [Test]
    public async Task InitializeFailsWhenTheSystemAccountNeedsAPasswordButNoneIsGiven()
    {
        // Arrange
        await RemoveAdminAsync();

        // Act
        var act = () => CreateDatabaseInitializer().InitializeAsync();

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*initial password*");
    }

    [TestCase("")]
    [TestCase("        ")]
    [TestCase("seven77")]
    public async Task InitializeRejectsAnInvalidAdminPasswordAndCreatesNoAccount(string adminPassword)
    {
        // Arrange
        await RemoveAdminAsync();

        // Act
        var act = () => CreateDatabaseInitializer().InitializeAsync(adminPassword);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>().WithParameterName("adminPassword");
        (await UserRepository.GetByUsernameAsync("admin", CancellationToken.None)).Should().BeNull();
    }

    [Test]
    public async Task RequiresAdminPasswordIsFalseOnceTheSystemAccountHasAPassword()
    {
        // Act
        var required = await CreateDatabaseInitializer().RequiresAdminPasswordAsync();

        // Assert
        required.Should().BeFalse();
    }

    [Test]
    public async Task RequiresAdminPasswordIsTrueWithoutASystemAccount()
    {
        // Arrange
        await RemoveAdminAsync();

        // Act
        var required = await CreateDatabaseInitializer().RequiresAdminPasswordAsync();

        // Assert
        required.Should().BeTrue();
    }

    [Test]
    public async Task RequiresAdminPasswordIsTrueForASystemAccountWithoutPassword()
    {
        // Arrange
        await RemoveAdminPasswordAsync();

        // Act
        var required = await CreateDatabaseInitializer().RequiresAdminPasswordAsync();

        // Assert
        required.Should().BeTrue();
    }

    private async Task RemoveAdminAsync()
    {
        var admin = (await UserRepository.GetByUsernameAsync("admin", CancellationToken.None))!;
        Context.Users.Remove(admin);
        await Context.SaveChangesAsync();
    }

    private async Task<User> RemoveAdminPasswordAsync()
    {
        var admin = (await UserRepository.GetByUsernameAsync("admin", CancellationToken.None))!;
        Context.Entry(admin).Property(user => user.PasswordHash).CurrentValue = string.Empty;
        await Context.SaveChangesAsync();
        return admin;
    }
}
