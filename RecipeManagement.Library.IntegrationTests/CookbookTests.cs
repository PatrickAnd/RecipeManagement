using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.IntegrationTests;

[TestFixture]
public class CookbookTests : IntegrationTestBase
{
    [Test]
    public async Task UserBuildsSearchesAndClearsTheirCookbook()
    {
        // Arrange
        var admin = await SetUpAdminAsync();
        var anna = await RegisterAsync(admin, "anna");
        var flour = await StepAsync(app => app.Ingredients.CreateAsync(anna,
            new CreateIngredientDto { Name = "Flour", Description = "Wheat" }));
        var sugar = await StepAsync(app => app.Ingredients.CreateAsync(anna, new CreateIngredientDto { Name = "Sugar" }));
        var cakes = await StepAsync(app => app.Categories.CreateAsync(anna, new CreateCategoryDto { Name = "Cakes" }));
        var baking = await StepAsync(app => app.Categories.CreateAsync(anna, new CreateCategoryDto { Name = "Baking" }));
        var spongeCake = new CreateRecipeDto
        {
            Name = " Sponge cake ",
            Description = "Light",
            PreparationSteps = ["Mix the batter", "Bake for 45 minutes"],
            Categories = [cakes.Id, baking.Id],
            RecipeIngredients =
            [
                new CreateRecipeIngredientDto { Ingredient = sugar.Id, Quantity = 2, Unit = UnitDto.Tablespoon },
                new CreateRecipeIngredientDto { Ingredient = flour.Id, Quantity = 500, Unit = UnitDto.Gram }
            ]
        };

        // Act
        var created = await StepAsync(app => app.Recipes.CreateAsync(anna, spongeCake));
        var bread = await StepAsync(app => app.Recipes.CreateAsync(anna, Recipe("Bread", baking.Id, flour.Id)));
        var updated = await StepAsync(app => app.Recipes.UpdateAsync(anna, created.Id, spongeCake with
        {
            Description = "Moist",
            RecipeIngredients = [new CreateRecipeIngredientDto { Ingredient = flour.Id, Quantity = 400, Unit = UnitDto.Gram }]
        }));
        await StepAsync(app => app.Categories.UpdateAsync(anna, cakes.Id, new CreateCategoryDto { Name = "Cakes and tarts" }));
        var categories = await StepAsync(app => app.Categories.GetAllAsync(anna));
        var byName = await StepAsync(app => app.Recipes.GetByNameAsync(anna, "sponge CAKE"));
        var all = await StepAsync(app => app.Recipes.GetAllAsync(anna));
        var withFlour = await StepAsync(app => app.Recipes.GetByIngredientAsync(anna, flour.Id));
        var withSugar = await StepAsync(app => app.Recipes.GetByIngredientAsync(anna, sugar.Id));
        var inCakes = await StepAsync(app => app.Recipes.GetByCategoryAsync(anna, cakes.Id));
        var deleteUsedCategory = await CaptureFailureAsync(() => StepAsync(app => app.Categories.DeleteAsync(anna, baking.Id)));
        await StepAsync(app => app.Recipes.DeleteAsync(anna, bread.Id));
        await StepAsync(app => app.Recipes.DeleteAsync(anna, created.Id));
        await StepAsync(app => app.Categories.DeleteAsync(anna, baking.Id));
        var remainingRecipes = await StepAsync(app => app.Recipes.GetAllAsync(anna));
        var remainingCategories = await StepAsync(app => app.Categories.GetAllAsync(anna));
        var remainingIngredients = await StepAsync(app => app.Ingredients.GetAllAsync(anna));

        // Assert
        created.Name.Should().Be("Sponge cake");
        created.Owner.Should().BeEquivalentTo(anna);
        created.PreparationSteps.Should().Equal("Mix the batter", "Bake for 45 minutes");
        created.Categories.Select(category => category.Name).Should().Equal("Baking", "Cakes");
        created.RecipeIngredients.Select(ingredient => ingredient.Ingredient.Name).Should().Equal("Flour", "Sugar");
        updated.Description.Should().Be("Moist");
        updated.RecipeIngredients.Should().ContainSingle().Which.Quantity.Should().Be(400);
        categories.Select(category => category.Name).Should().Equal("Baking", "Cakes and tarts");
        byName!.Id.Should().Be(created.Id);
        byName.Categories.Select(category => category.Name).Should().Equal("Baking", "Cakes and tarts");
        all.Select(recipe => recipe.Name).Should().Equal("Bread", "Sponge cake");
        withFlour.Select(recipe => recipe.Name).Should().Equal("Bread", "Sponge cake");
        withSugar.Should().BeEmpty();
        inCakes.Should().ContainSingle().Which.Id.Should().Be(created.Id);
        deleteUsedCategory.Should().BeOfType<RuleViolationException>();
        remainingRecipes.Should().BeEmpty();
        remainingCategories.Should().ContainSingle().Which.Name.Should().Be("Cakes and tarts");
        remainingIngredients.Select(ingredient => ingredient.Name).Should().Equal("Flour", "Sugar");
    }
}
