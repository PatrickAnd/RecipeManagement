using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.IntegrationTests;

[TestFixture]
public class UserManagementTests : IntegrationTestBase
{
    [Test]
    public async Task RegisteredUsersCreateAccountsAndChangeTheirPassword()
    {
        // Arrange
        var admin = await SetUpAdminAsync();

        // Act
        var anna = await RegisterAsync(admin, "anna");
        var berta = await RegisterAsync(anna, "berta");
        var annaIgnoringCase = await StepAsync(app => app.Users.AuthenticateAsync("ANNA", Password));
        await StepAsync(app => app.Users.ChangePasswordAsync(anna, Password, "annas-new-password"));
        var oldPassword = await CaptureFailureAsync(() => StepAsync(app => app.Users.AuthenticateAsync("anna", Password)));
        var newPassword = await StepAsync(app => app.Users.AuthenticateAsync("anna", "annas-new-password"));
        var accounts = await StepAsync(app => app.Users.GetAllAsync(berta));
        var bertaByName = await StepAsync(app => app.Users.GetByUsernameAsync(anna, "berta"));
        var reservedName = await CaptureFailureAsync(() => StepAsync(app => app.Users.CreateAsync(anna, "Admin", Password)));
        var deleteAdmin = await CaptureFailureAsync(() => StepAsync(app => app.Users.DeleteAsync(anna, admin.Id)));

        // Assert
        annaIgnoringCase.Should().BeEquivalentTo(anna);
        oldPassword.Should().BeOfType<AuthenticationFailedException>();
        newPassword.Should().BeEquivalentTo(anna);
        accounts.Select(account => account.Username).Should().Equal("admin", "anna", "berta");
        bertaByName.Id.Should().Be(berta.Id);
        reservedName.Should().BeOfType<RuleViolationException>();
        deleteAdmin.Should().BeOfType<RuleViolationException>();
    }

    [Test]
    public async Task DeletedAccountTakesItsDataOnceNoOtherRecipeUsesItsCategories()
    {
        // Arrange
        var admin = await SetUpAdminAsync();
        var anna = await RegisterAsync(admin, "anna");
        var berta = await RegisterAsync(admin, "berta");
        var cakes = await StepAsync(app => app.Categories.CreateAsync(anna, new CreateCategoryDto { Name = "Cakes" }));
        var flour = await StepAsync(app => app.Ingredients.CreateAsync(anna, new CreateIngredientDto { Name = "Flour" }));
        await StepAsync(app => app.Recipes.CreateAsync(anna, Recipe("Sponge cake", cakes.Id, flour.Id)));
        var bertasCake = await StepAsync(app => app.Recipes.CreateAsync(berta, Recipe("Marble cake", cakes.Id, flour.Id)));

        // Act
        var deleteWhileUsed = await CaptureFailureAsync(() => StepAsync(app => app.Users.DeleteAsync(admin, anna.Id)));
        await StepAsync(app => app.Recipes.DeleteAsync(berta, bertasCake.Id));
        await StepAsync(app => app.Users.DeleteAsync(admin, anna.Id));
        var logIn = await CaptureFailureAsync(() => StepAsync(app => app.Users.AuthenticateAsync("anna", Password)));
        var useOldLogin = await CaptureFailureAsync(() => StepAsync(app => app.Recipes.GetAllAsync(anna)));
        var annasRecipe = await StepAsync(app => app.Recipes.GetByNameAsync(berta, "Sponge cake"));
        var annasCategory = await StepAsync(app => app.Categories.GetByNameAsync(berta, "Cakes"));
        var sharedIngredient = await StepAsync(app => app.Ingredients.GetByNameAsync(berta, "Flour"));

        // Assert
        deleteWhileUsed.Should().BeOfType<RuleViolationException>();
        logIn.Should().BeOfType<AuthenticationFailedException>();
        useOldLogin.Should().BeOfType<NotFoundException>();
        annasRecipe.Should().BeNull();
        annasCategory.Should().BeNull();
        sharedIngredient.Should().NotBeNull();
    }
}
