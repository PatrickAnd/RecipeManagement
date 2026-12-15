using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.IntegrationTests;

[TestFixture]
public class SharingTests : IntegrationTestBase
{
    [Test]
    public async Task UsersShareCategoriesAndIngredientsButOnlyChangeTheirOwnData()
    {
        // Arrange
        var admin = await SetUpAdminAsync();
        var anna = await RegisterAsync(admin, "anna");
        var berta = await RegisterAsync(admin, "berta");
        var cakes = await StepAsync(app => app.Categories.CreateAsync(anna, new CreateCategoryDto { Name = "Cakes" }));
        var flour = await StepAsync(app => app.Ingredients.CreateAsync(anna, new CreateIngredientDto { Name = "Flour" }));
        var annasCake = await StepAsync(app => app.Recipes.CreateAsync(anna, Recipe("Sponge cake", cakes.Id, flour.Id)));

        // Act
        var bertasCake = await StepAsync(app => app.Recipes.CreateAsync(berta, Recipe("Marble cake", cakes.Id, flour.Id)));
        var annasRecipesForBerta = await StepAsync(app => app.Recipes.GetAllAsync(berta, anna.Id));
        var bertasOwnRecipes = await StepAsync(app => app.Recipes.GetAllAsync(berta));
        var annasCakesForBerta = await StepAsync(app => app.Recipes.GetByCategoryAsync(berta, cakes.Id, anna.Id));
        var bertasFlourRecipesForAnna = await StepAsync(app => app.Recipes.GetByIngredientAsync(anna, flour.Id, berta.Id));
        var categoriesForBerta = await StepAsync(app => app.Categories.GetAllAsync(berta));
        var updateOthersRecipe = await CaptureFailureAsync(() =>
            StepAsync(app => app.Recipes.UpdateAsync(berta, annasCake.Id, Recipe("Taken over", cakes.Id, flour.Id))));
        var deleteOthersRecipe = await CaptureFailureAsync(() => StepAsync(app => app.Recipes.DeleteAsync(berta, annasCake.Id)));
        var renameOthersCategory = await CaptureFailureAsync(() =>
            StepAsync(app => app.Categories.UpdateAsync(berta, cakes.Id, new CreateCategoryDto { Name = "Mine" })));
        var deleteCategoryUsedByOthers = await CaptureFailureAsync(() =>
            StepAsync(app => app.Categories.DeleteAsync(anna, cakes.Id)));
        var takeOthersRecipeName = await CaptureFailureAsync(() =>
            StepAsync(app => app.Recipes.CreateAsync(berta, Recipe("SPONGE CAKE", cakes.Id, flour.Id))));
        await StepAsync(app => app.Categories.UpdateAsync(anna, cakes.Id, new CreateCategoryDto { Name = "Cakes and tarts" }));
        var bertasCakeAfterRename = await StepAsync(app => app.Recipes.GetByIdAsync(berta, bertasCake.Id));

        // Assert
        annasRecipesForBerta.Should().ContainSingle().Which.Owner.Should().BeEquivalentTo(anna);
        bertasOwnRecipes.Should().ContainSingle().Which.Id.Should().Be(bertasCake.Id);
        annasCakesForBerta.Should().ContainSingle().Which.Id.Should().Be(annasCake.Id);
        bertasFlourRecipesForAnna.Should().ContainSingle().Which.Id.Should().Be(bertasCake.Id);
        categoriesForBerta.Should().ContainSingle().Which.Owner.Should().BeEquivalentTo(anna);
        updateOthersRecipe.Should().BeOfType<AccessDeniedException>();
        deleteOthersRecipe.Should().BeOfType<AccessDeniedException>();
        renameOthersCategory.Should().BeOfType<AccessDeniedException>();
        deleteCategoryUsedByOthers.Should().BeOfType<RuleViolationException>();
        takeOthersRecipeName.Should().BeOfType<NameConflictException>();
        bertasCakeAfterRename.Owner.Should().BeEquivalentTo(berta);
        bertasCakeAfterRename.Categories.Should().ContainSingle().Which.Should().BeEquivalentTo(new
        {
            Name = "Cakes and tarts",
            Owner = new { anna.Id, anna.Username }
        });
    }
}
