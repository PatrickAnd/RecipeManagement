using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Services;

[TestFixture]
public class UserServiceTests : UnitTestBase
{
    [Test]
    public async Task CreateAsyncWithValidUsernameReturnsCreatedUser()
    {
        // Arrange
        var username = "service-user";

        // Act
        var result = await Users.CreateAsync(username);

        // Assert
        result.Id.Should().NotBeEmpty();
        result.Username.Should().Be(username);
    }

    [TestCase("")]
    [TestCase("   ")]
    public async Task CreateAsyncWithBlankUsernameThrowsArgumentException(string username)
    {
        // Arrange
        var service = Users;

        // Act
        var act = () => service.CreateAsync(username);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>().WithParameterName("username");
    }

    [Test]
    public async Task CreateAsyncRejectsDuplicateUsername()
    {
        // Arrange
        await Users.CreateAsync("duplicate-user");

        // Act
        var act = () => Users.CreateAsync("DUPLICATE-USER");

        // Assert
        await act.Should().ThrowAsync<NameConflictException>();
    }

    [TestCase("admin")]
    [TestCase("ADMIN")]
    [TestCase(" Admin ")]
    public async Task CreateAsyncRejectsSystemAccountUsernameEvenWhenSystemAccountIsMissing(string username)
    {
        // Arrange
        var systemAccount = (await UserRepository.GetByUsernameAsync("admin", CancellationToken.None))!;
        Context.Users.Remove(systemAccount);
        await Context.SaveChangesAsync();

        // Act
        var act = () => Users.CreateAsync(username);

        // Assert
        await act.Should().ThrowAsync<RuleViolationException>();
    }

    [Test]
    public async Task DeletingUserRemovesTheirRecipesAndCategories()
    {
        // Arrange
        var user = await Users.CreateAsync("leaving-user");
        var category = await Categories.CreateAsync(user.Id, new CreateCategoryDto { Name = "leaving-category" });
        var recipe = await CreateRecipeAsync(user.Id, "leaving-recipe", category.Id, Ingredient.Id);

        // Act
        await Users.DeleteAsync(User.Id, user.Id);
        var categoryAfterDelete = () => Categories.GetAsync(User.Id, category.Id);
        var recipeAfterDelete = () => Recipes.GetByIdAsync(User.Id, recipe.Id);

        // Assert
        await categoryAfterDelete.Should().ThrowAsync<NotFoundException>();
        await recipeAfterDelete.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task DeletingUserIsRejectedWhileOtherUsersRecipesUseTheirCategories()
    {
        // Arrange
        var otherUser = await Users.CreateAsync("category-borrower");
        await CreateRecipeAsync(otherUser.Id, "borrowed-category-recipe", Category.Id, Ingredient.Id);

        // Act
        var deleteCreator = () => Users.DeleteAsync(otherUser.Id, User.Id);

        // Assert
        await deleteCreator.Should().ThrowAsync<RuleViolationException>().WithMessage("*other users' recipes use*");
        (await Users.GetAsync(User.Id)).Should().BeEquivalentTo(User);
        (await Categories.GetAsync(otherUser.Id, Category.Id)).Should().BeEquivalentTo(Category);
    }

    [Test]
    public async Task GetAndDeleteAsyncSupportRegularUsersAndProtectSystemAccount()
    {
        // Arrange
        var user = await Users.CreateAsync("deletable-user");
        var systemUser = (await UserRepository.GetByUsernameAsync("admin", CancellationToken.None))!;

        // Act
        var byId = await Users.GetAsync(user.Id);
        var byName = await Users.GetByUsernameAsync(user.Username);
        await Users.DeleteAsync(User.Id, user.Id);
        var missingUser = () => Users.GetAsync(user.Id);
        var protectedDelete = () => Users.DeleteAsync(User.Id, systemUser.Id);
        var missingRequester = () => Users.DeleteAsync(Guid.NewGuid(), user.Id);
        var missingTarget = () => Users.DeleteAsync(User.Id, Guid.NewGuid());

        // Assert
        byId.Should().BeEquivalentTo(user);
        byName.Should().BeEquivalentTo(user);
        await missingUser.Should().ThrowAsync<NotFoundException>();
        await protectedDelete.Should().ThrowAsync<RuleViolationException>();
        await missingRequester.Should().ThrowAsync<NotFoundException>();
        await missingTarget.Should().ThrowAsync<NotFoundException>();
        (await Users.GetAsync(User.Id)).Username.Should().Be(User.Username);
    }
}
