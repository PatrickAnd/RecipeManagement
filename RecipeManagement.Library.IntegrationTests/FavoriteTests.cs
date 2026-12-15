using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.IntegrationTests;

[TestFixture]
public class FavoriteTests : IntegrationTestBase
{
    [Test]
    public async Task EachUserKeepsTheirOwnFavorites()
    {
        // Arrange
        var admin = await SetUpAdminAsync();
        var anna = await RegisterAsync(admin, "anna");
        var berta = await RegisterAsync(admin, "berta");
        var cakes = await StepAsync(app => app.Categories.CreateAsync(anna, new CreateCategoryDto { Name = "Cakes" }));
        var flour = await StepAsync(app => app.Ingredients.CreateAsync(anna, new CreateIngredientDto { Name = "Flour" }));
        var annasCake = await StepAsync(app => app.Recipes.CreateAsync(anna, Recipe("Sponge cake", cakes.Id, flour.Id)));
        var bertasCake = await StepAsync(app => app.Recipes.CreateAsync(berta, Recipe("Marble cake", cakes.Id, flour.Id)));

        // Act
        await StepAsync(app => app.Recipes.MarkFavoriteAsync(anna, annasCake.Id));
        await StepAsync(app => app.Recipes.MarkFavoriteAsync(anna, bertasCake.Id));
        await StepAsync(app => app.Recipes.MarkFavoriteAsync(anna, bertasCake.Id));
        var annasFavorites = await StepAsync(app => app.Recipes.GetFavoriteRecipesAsync(anna));
        var bertasFavorites = await StepAsync(app => app.Recipes.GetFavoriteRecipesAsync(berta));
        await StepAsync(app => app.Recipes.UnmarkFavoriteAsync(anna, annasCake.Id));
        await StepAsync(app => app.Recipes.UnmarkFavoriteAsync(anna, annasCake.Id));
        var afterUnmarking = await StepAsync(app => app.Recipes.GetFavoriteRecipesAsync(anna));
        await StepAsync(app => app.Recipes.DeleteAsync(berta, bertasCake.Id));
        var afterDeletion = await StepAsync(app => app.Recipes.GetFavoriteRecipesAsync(anna));
        var markDeletedRecipe = await CaptureFailureAsync(() =>
            StepAsync(app => app.Recipes.MarkFavoriteAsync(anna, bertasCake.Id)));

        // Assert
        annasFavorites.Select(recipe => recipe.Name).Should().Equal("Marble cake", "Sponge cake");
        bertasFavorites.Should().BeEmpty();
        afterUnmarking.Should().ContainSingle().Which.Id.Should().Be(bertasCake.Id);
        afterDeletion.Should().BeEmpty();
        markDeletedRecipe.Should().BeOfType<NotFoundException>();
    }
}
