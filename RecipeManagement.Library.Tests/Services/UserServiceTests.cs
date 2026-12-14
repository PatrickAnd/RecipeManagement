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
        var result = await Users.CreateAsync(Admin, username, Password);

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
        var act = () => service.CreateAsync(Admin, username, Password);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>().WithParameterName("username");
    }

    [Test]
    public async Task CreateAsyncRejectsDuplicateUsername()
    {
        // Arrange
        await Users.CreateAsync(Admin, "duplicate-user", Password);

        // Act
        var act = () => Users.CreateAsync(Admin, "DUPLICATE-USER", Password);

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
        var act = () => Users.CreateAsync(Admin, username, Password);

        // Assert
        await act.Should().ThrowAsync<RuleViolationException>();
    }

    [Test]
    public async Task DeletingUserRemovesTheirRecipesAndCategories()
    {
        // Arrange
        var user = await Users.CreateAsync(Admin, "leaving-user", Password);
        var category = await Categories.CreateAsync(LogIn(user), new CreateCategoryDto { Name = "leaving-category" });
        var recipe = await CreateRecipeAsync(LogIn(user), "leaving-recipe", category.Id, Ingredient.Id);

        // Act
        await Users.DeleteAsync(User, user.Id);
        var categoryAfterDelete = () => Categories.GetAsync(User, category.Id);
        var recipeAfterDelete = () => Recipes.GetByIdAsync(User, recipe.Id);

        // Assert
        await categoryAfterDelete.Should().ThrowAsync<NotFoundException>();
        await recipeAfterDelete.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task DeletingUserIsRejectedWhileOtherUsersRecipesUseTheirCategories()
    {
        // Arrange
        var otherUser = await Users.CreateAsync(Admin, "category-borrower", Password);
        await CreateRecipeAsync(LogIn(otherUser), "borrowed-category-recipe", Category.Id, Ingredient.Id);

        // Act
        var deleteCreator = () => Users.DeleteAsync(LogIn(otherUser), User.Id);

        // Assert
        await deleteCreator.Should().ThrowAsync<RuleViolationException>().WithMessage("*other users' recipes use*");
        (await Users.GetByUsernameAsync(Admin, User.Username)).Should().BeEquivalentTo(User);
        (await Categories.GetAsync(LogIn(otherUser), Category.Id)).Should().BeEquivalentTo(Category);
    }

    [Test]
    public async Task GetAndDeleteAsyncSupportRegularUsersAndProtectSystemAccount()
    {
        // Arrange
        var user = await Users.CreateAsync(Admin, "deletable-user", Password);
        var systemUser = (await UserRepository.GetByUsernameAsync("admin", CancellationToken.None))!;

        // Act
        var byName = await Users.GetByUsernameAsync(User, user.Username);
        await Users.DeleteAsync(User, user.Id);
        var missingUser = () => Users.GetByUsernameAsync(User, user.Username);
        var protectedDelete = () => Users.DeleteAsync(User, systemUser.Id);
        var missingRequester = () => Users.DeleteAsync(LogIn(Guid.NewGuid()), user.Id);
        var missingTarget = () => Users.DeleteAsync(User, Guid.NewGuid());

        // Assert
        byName.Should().BeEquivalentTo(user);
        await missingUser.Should().ThrowAsync<NotFoundException>();
        await protectedDelete.Should().ThrowAsync<RuleViolationException>();
        await missingRequester.Should().ThrowAsync<NotFoundException>();
        await missingTarget.Should().ThrowAsync<NotFoundException>();
        (await Users.GetByUsernameAsync(Admin, User.Username)).Id.Should().Be(User.Id);
    }

    private static readonly string[] InvalidPasswords = ["", "        ", "seven77", new string('x', 129)];

    [TestCaseSource(nameof(InvalidPasswords))]
    public async Task CreateAsyncRejectsInvalidPassword(string password)
    {
        // Act
        var act = () => Users.CreateAsync(Admin, "password-user", password);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>().WithParameterName("password");
    }

    [Test]
    public async Task CreateAsyncStoresOnlyAHashOfThePassword()
    {
        // Act
        var created = await Users.CreateAsync(Admin, "hashed-user", Password);
        var stored = await UserRepository.GetByIdAsync(created.Id, CancellationToken.None);

        // Assert
        stored.PasswordHash.Should().NotContain(Password);
        PasswordHasher.Verify(Password, stored.PasswordHash).Should().BeTrue();
    }

    [Test]
    public async Task AuthenticateAsyncReturnsTheUserForTheCorrectPassword()
    {
        // Act
        var user = await Users.AuthenticateAsync(User.Username, Password);
        var admin = await Users.AuthenticateAsync("admin", AdminPassword);

        // Assert
        user.Should().BeEquivalentTo(User);
        admin.Username.Should().Be("admin");
    }

    [Test]
    public async Task AuthenticateAsyncRejectsWrongPasswordAndUnknownUserWithTheSameMessage()
    {
        // Act
        var wrongPassword = () => Users.AuthenticateAsync(User.Username, "wrong-password");
        var unknownUser = () => Users.AuthenticateAsync("unknown-user", Password);

        // Assert
        var wrongPasswordError = await wrongPassword.Should().ThrowAsync<AuthenticationFailedException>();
        var unknownUserError = await unknownUser.Should().ThrowAsync<AuthenticationFailedException>();
        unknownUserError.Which.Message.Should().Be(wrongPasswordError.Which.Message);
    }

    [Test]
    public async Task ChangePasswordAsyncReplacesThePassword()
    {
        // Act
        await Users.ChangePasswordAsync(User, Password, "new-unit-password");
        var withOldPassword = () => Users.AuthenticateAsync(User.Username, Password);
        var withNewPassword = await Users.AuthenticateAsync(User.Username, "new-unit-password");

        // Assert
        await withOldPassword.Should().ThrowAsync<AuthenticationFailedException>();
        withNewPassword.Id.Should().Be(User.Id);
    }

    [Test]
    public async Task ChangePasswordAsyncRejectsWrongCurrentPassword()
    {
        // Act
        var act = () => Users.ChangePasswordAsync(User, "wrong-password", "new-unit-password");

        // Assert
        await act.Should().ThrowAsync<AuthenticationFailedException>();
        (await Users.AuthenticateAsync(User.Username, Password)).Id.Should().Be(User.Id);
    }

    [Test]
    public async Task ChangePasswordAsyncValidatesTheNewPassword()
    {
        // Act
        var act = () => Users.ChangePasswordAsync(User, Password, "short");

        // Assert
        await act.Should().ThrowAsync<ArgumentException>().WithParameterName("newPassword");
    }

    [Test]
    public async Task AuthenticateAsyncReturnsALoginForTheAccount()
    {
        // Act
        var login = await Users.AuthenticateAsync(User.Username, Password);

        // Assert
        login.Id.Should().Be(User.Id);
        login.Username.Should().Be(User.Username);
    }

    [Test]
    public async Task CreateAsyncRequiresARegisteredLogin()
    {
        // Arrange
        var unknownLogin = LogIn(Guid.NewGuid());

        // Act
        var withoutLogin = () => Users.CreateAsync(null!, "no-login-user", Password);
        var withUnknownLogin = () => Users.CreateAsync(unknownLogin, "unknown-login-user", Password);
        var byRegularUser = await Users.CreateAsync(User, "created-by-user", Password);

        // Assert
        await withoutLogin.Should().ThrowAsync<ArgumentNullException>().WithParameterName("user");
        await withUnknownLogin.Should().ThrowAsync<NotFoundException>();
        (await Users.GetAllAsync(Admin)).Select(user => user.Username).Should()
            .NotContain(["no-login-user", "unknown-login-user"]);
        byRegularUser.Username.Should().Be("created-by-user");
    }

    [Test]
    public async Task GetByUsernameAsyncRequiresARegisteredLogin()
    {
        // Act
        var withoutLogin = () => Users.GetByUsernameAsync(null!, User.Username);
        var withUnknownLogin = () => Users.GetByUsernameAsync(LogIn(Guid.NewGuid()), User.Username);

        // Assert
        await withoutLogin.Should().ThrowAsync<ArgumentNullException>().WithParameterName("user");
        await withUnknownLogin.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task ServicesRejectAMissingLogin()
    {
        // Act
        var users = () => Users.GetAllAsync(null!);
        var categories = () => Categories.GetAllAsync(null!);
        var ingredients = () => Ingredients.GetAllAsync(null!);
        var recipes = () => Recipes.GetAllAsync(null!);

        // Assert
        await users.Should().ThrowAsync<ArgumentNullException>().WithParameterName("user");
        await categories.Should().ThrowAsync<ArgumentNullException>().WithParameterName("user");
        await ingredients.Should().ThrowAsync<ArgumentNullException>().WithParameterName("user");
        await recipes.Should().ThrowAsync<ArgumentNullException>().WithParameterName("user");
    }

    [Test]
    public async Task LoginOfADeletedAccountIsRejected()
    {
        // Arrange
        var login = await Users.AuthenticateAsync(User.Username, Password);
        var admin = await Users.AuthenticateAsync("admin", AdminPassword);
        await Users.DeleteAsync(admin, User.Id);

        // Act
        var act = () => Recipes.GetAllAsync(login);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }
}
