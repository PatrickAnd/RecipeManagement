using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.IntegrationTests;

[TestFixture]
public class ErrorHandlingTests : IntegrationTestBase
{
    [Test]
    public async Task LibraryErrorsReachTheHostAndTheApplicationKeepsWorking()
    {
        // Arrange
        var admin = await SetUpAdminAsync();
        var anna = await RegisterAsync(admin, "anna");
        var berta = await RegisterAsync(admin, "berta");
        var cakes = await StepAsync(app => app.Categories.CreateAsync(anna, new CreateCategoryDto { Name = "Cakes" }));
        var flour = await StepAsync(app => app.Ingredients.CreateAsync(anna, new CreateIngredientDto { Name = "Flour" }));
        var annasCake = await StepAsync(app => app.Recipes.CreateAsync(anna, Recipe("Sponge cake", cakes.Id, flour.Id)));

        // Act
        var invalidInput = await CaptureFailureAsync(() =>
            StepAsync(app => app.Categories.CreateAsync(anna, new CreateCategoryDto { Name = " " })));
        var missingLogin = await CaptureFailureAsync(() => StepAsync(app => app.Recipes.GetAllAsync(null!)));
        var wrongPassword = await CaptureFailureAsync(() =>
            StepAsync(app => app.Users.AuthenticateAsync("anna", "wrong-password")));
        var unknownRecipe = await CaptureFailureAsync(() =>
            StepAsync(app => app.Recipes.GetByIdAsync(anna, Guid.NewGuid())));
        var othersRecipe = await CaptureFailureAsync(() => StepAsync(app => app.Recipes.DeleteAsync(berta, annasCake.Id)));
        var categoryInUse = await CaptureFailureAsync(() => StepAsync(app => app.Categories.DeleteAsync(anna, cakes.Id)));
        var (duplicateName, nextRecipe) = await StepAsync(async app =>
        {
            var failure = await CaptureFailureAsync(() =>
                app.Recipes.CreateAsync(berta, Recipe("Sponge cake", cakes.Id, flour.Id)));
            var next = await app.Recipes.CreateAsync(berta, Recipe("Marble cake", cakes.Id, flour.Id));
            return (failure, next);
        });

        // Assert
        invalidInput.Should().BeOfType<ArgumentException>();
        missingLogin.Should().BeOfType<ArgumentNullException>();
        wrongPassword.Should().BeOfType<AuthenticationFailedException>();
        unknownRecipe.Should().BeOfType<NotFoundException>();
        othersRecipe.Should().BeOfType<AccessDeniedException>();
        categoryInUse.Should().BeOfType<RuleViolationException>();
        duplicateName.Should().BeOfType<NameConflictException>();
        nextRecipe.Name.Should().Be("Marble cake");
        new[] { wrongPassword, unknownRecipe, othersRecipe, categoryInUse, duplicateName }
            .Should().AllBeAssignableTo<RecipeManagementException>();
    }
}
