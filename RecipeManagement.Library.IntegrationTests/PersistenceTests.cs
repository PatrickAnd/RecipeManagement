using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.IntegrationTests;

[TestFixture]
public class PersistenceTests : IntegrationTestBase
{
    [Test]
    public async Task DataAndPasswordsSurviveARestart()
    {
        // Arrange
        var admin = await SetUpAdminAsync();
        var anna = await RegisterAsync(admin, "anna");
        var cakes = await StepAsync(app => app.Categories.CreateAsync(anna,
            new CreateCategoryDto { Name = "Cakes", Description = "Sweet" }));
        var flour = await StepAsync(app => app.Ingredients.CreateAsync(anna, new CreateIngredientDto { Name = "Flour" }));
        var recipe = await StepAsync(app => app.Recipes.CreateAsync(anna,
            Recipe("Sponge cake", cakes.Id, flour.Id, 500, UnitDto.Gram) with { Description = "Light" }));
        await StepAsync(app => app.Recipes.MarkFavoriteAsync(anna, recipe.Id));

        // Act
        await RestartAsync();
        var annaAfterRestart = await StepAsync(app => app.Users.AuthenticateAsync("anna", Password));
        var recipeAfterRestart = await StepAsync(app => app.Recipes.GetByIdAsync(annaAfterRestart, recipe.Id));
        var favoritesAfterRestart = await StepAsync(app => app.Recipes.GetFavoriteRecipesAsync(annaAfterRestart));
        var categoriesAfterRestart = await StepAsync(app => app.Categories.GetAllAsync(annaAfterRestart));
        var ingredientsAfterRestart = await StepAsync(app => app.Ingredients.GetAllAsync(annaAfterRestart));

        // Assert
        annaAfterRestart.Should().BeEquivalentTo(anna);
        recipeAfterRestart.Should().BeEquivalentTo(recipe);
        favoritesAfterRestart.Should().ContainSingle().Which.Should().BeEquivalentTo(recipe);
        categoriesAfterRestart.Should().ContainSingle().Which.Should().BeEquivalentTo(cakes);
        ingredientsAfterRestart.Should().ContainSingle().Which.Should().BeEquivalentTo(flour);
    }
}
