using FluentAssertions;
using RecipeManagement.Library.Persistence;

namespace RecipeManagement.Library.Tests.Persistence;

[TestFixture]
public class DatabaseInitializerTests : UnitTestBase
{
    [Test]
    public async Task InitializeCreatesProtectedAdminAccount()
    {
        // Arrange
        var initializer = new DatabaseInitializer(Context);

        // Act
        await initializer.InitializeAsync();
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
        await new DatabaseInitializer(Context).InitializeAsync();
        var initializedAdmin = (await UserRepository.GetByUsernameAsync("admin", CancellationToken.None))!;

        // Assert
        initializedAdmin.IsSystemAccount.Should().BeTrue();
    }
}
