using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Logging;

[TestFixture]
public class LoggingTests : UnitTestBase
{
    [Test]
    public async Task FailedLoginsAreLoggedAsWarningsWithoutThePassword()
    {
        // Act
        var wrongPassword = () => Users.AuthenticateAsync(User.Username, "secret-wrong-password");
        var unknownUser = () => Users.AuthenticateAsync("unknown-user", "secret-wrong-password");
        await wrongPassword.Should().ThrowAsync<AuthenticationFailedException>();
        await unknownUser.Should().ThrowAsync<AuthenticationFailedException>();

        // Assert
        var entries = Logs.GetSnapshot();
        entries.Should().HaveCount(2).And.OnlyContain(entry => entry.Id.Id == 7 && entry.Level == LogLevel.Warning);
        entries.Select(entry => entry.GetStructuredStateValue("Username")).Should().Equal(User.Username, "unknown-user");
        entries.Should().NotContain(entry => entry.Message.Contains("secret-wrong-password"));
    }

    [Test]
    public async Task AccountChangesAreLoggedWithTheActingUser()
    {
        // Arrange
        var created = await Users.CreateAsync(Admin, "logged-user", Password);
        var wrongCurrentPassword = () => Users.ChangePasswordAsync(User, "wrong-password", "new-unit-password");

        // Act
        await wrongCurrentPassword.Should().ThrowAsync<AuthenticationFailedException>();
        await Users.ChangePasswordAsync(User, Password, "new-unit-password");
        await Users.DeleteAsync(Admin, created.Id);

        // Assert
        Logs.GetSnapshot().Select(entry => (entry.Id.Id, entry.Level, entry.Message)).Should().Equal(
            (4, LogLevel.Information, $"User {Admin.Id} created account {created.Id}"),
            (8, LogLevel.Warning, $"User {User.Id} gave a wrong current password when changing their password"),
            (6, LogLevel.Information, $"User {User.Id} changed their password"),
            (5, LogLevel.Information, $"User {Admin.Id} deleted account {created.Id}"));
    }

    [Test]
    public async Task ChangesToAnotherUsersRecipeOrCategoryAreLoggedAsWarnings()
    {
        // Arrange
        var recipe = await CreateRecipeAsync(User, "logged-recipe", Category.Id, Ingredient.Id);
        Logs.Clear();
        var foreignRecipeDelete = () => Recipes.DeleteAsync(Admin, recipe.Id);
        var foreignCategoryDelete = () => Categories.DeleteAsync(Admin, Category.Id);

        // Act
        await foreignRecipeDelete.Should().ThrowAsync<AccessDeniedException>();
        await foreignCategoryDelete.Should().ThrowAsync<AccessDeniedException>();

        // Assert
        Logs.GetSnapshot().Select(entry => (entry.Id.Id, entry.Level, entry.Message)).Should().Equal(
            (9, LogLevel.Warning, $"User {Admin.Id} was denied changing or deleting recipe {recipe.Id} of user {User.Id}"),
            (10, LogLevel.Warning, $"User {Admin.Id} was denied changing or deleting category {Category.Id} of user {User.Id}"));
    }

    [Test]
    public async Task UserErrorsAreNotLogged()
    {
        // Act
        var duplicate = () => Categories.CreateAsync(User, new CreateCategoryDto { Name = Category.Name });
        var invalid = () => Recipes.CreateAsync(User, new CreateRecipeDto { Name = "invalid-recipe" });
        await duplicate.Should().ThrowAsync<NameConflictException>();
        await invalid.Should().ThrowAsync<ArgumentException>();

        // Assert
        Logs.GetSnapshot().Should().BeEmpty();
    }
}
