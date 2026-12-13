using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Services;

[TestFixture]
public class RecipeServiceTests : UnitTestBase
{
    [Test]
    public async Task CreateUpdateGetFilterAndToggleFavorite()
    {
        // Arrange
        var recipe = await CreateRecipeAsync(User.Id, "unit-recipe", Category.Id, Ingredient.Id);
        var reader = await Users.CreateAsync("recipe-reader");
        var updatedInput = BuildRecipe("updated-unit-recipe", Category.Id, Ingredient.Id, "Updated");

        // Act
        var updated = await Recipes.UpdateAsync(User.Id, recipe.Id, updatedInput);
        var byId = await Recipes.GetByIdAsync(User.Id, recipe.Id);
        var all = await Recipes.GetAllAsync(User.Id);
        var byName = await Recipes.GetByNameAsync(User.Id, updated.Name);
        var byCategory = await Recipes.GetByCategoryAsync(User.Id, Category.Name);
        var byIngredient = await Recipes.GetByIngredientAsync(User.Id, Ingredient.Name);
        var byOwnerUsername = await Recipes.GetByIdAsync(reader.Id, recipe.Id, User.Username);
        var allForOwner = await Recipes.GetAllAsync(reader.Id, User.Username);
        await Recipes.FavoriteRecipeAsync(reader.Id, updated.Name);
        var favorite = await Recipes.GetFavoriteRecipesAsync(reader.Id);
        await Recipes.FavoriteRecipeAsync(reader.Id, updated.Name);
        var noLongerFavorite = await Recipes.GetFavoriteRecipesAsync(reader.Id);

        // Assert
        updated.Description.Should().Be("Updated");
        byId.Should().BeEquivalentTo(updated);
        all.Should().ContainSingle(item => item.Id == recipe.Id);
        byName.Should().BeEquivalentTo(updated);
        byCategory.Should().ContainSingle(item => item.Id == recipe.Id);
        byIngredient.Should().ContainSingle(item => item.Id == recipe.Id);
        byOwnerUsername.Should().BeEquivalentTo(updated);
        allForOwner.Should().ContainSingle(item => item.Id == recipe.Id);
        favorite.Should().ContainSingle(item => item.Id == recipe.Id);
        noLongerFavorite.Should().BeEmpty();
    }

    [Test]
    public async Task CreateAndUpdateValidateDataReferencesOwnershipAndConflicts()
    {
        // Arrange
        var existing = await CreateRecipeAsync(User.Id, "already-existing", Category.Id, Ingredient.Id);
        var otherUser = await Users.CreateAsync("other-recipe-owner");
        var otherCategory = await Categories.CreateAsync(otherUser.Id, new CreateCategoryDto { Name = "other-category" });
        var otherRecipe = await CreateRecipeAsync(otherUser.Id, "other-existing-recipe", otherCategory.Id, Ingredient.Id);
        var validInput = BuildRecipe("candidate", Category.Id, Ingredient.Id);

        // Act
        var blankName = () => Recipes.CreateAsync(User.Id, BuildRecipe(" ", Category.Id, Ingredient.Id));
        var noSteps = () => Recipes.CreateAsync(User.Id, new CreateRecipeDto
        {
            Name = "missing-steps", Categories = [Category.Id], RecipeIngredients = validInput.RecipeIngredients
        });
        var noIngredients = () => Recipes.CreateAsync(User.Id, new CreateRecipeDto
        {
            Name = "missing-ingredients", PreparationSteps = ["Cook"], Categories = [Category.Id]
        });
        var noCategories = () => Recipes.CreateAsync(User.Id, new CreateRecipeDto
        {
            Name = "missing-categories", PreparationSteps = ["Cook"], RecipeIngredients = validInput.RecipeIngredients
        });
        var missingUser = () => Recipes.CreateAsync(Guid.NewGuid(), validInput);
        var missingCategory = () => Recipes.CreateAsync(User.Id, BuildRecipe("bad-category", Guid.NewGuid(), Ingredient.Id));
        var wrongUsersCategory = () => Recipes.CreateAsync(User.Id, BuildRecipe("bad-owner-category", otherCategory.Id, Ingredient.Id));
        var missingIngredient = () => Recipes.CreateAsync(User.Id, BuildRecipe("bad-ingredient", Category.Id, Guid.NewGuid()));
        var duplicateName = () => Recipes.CreateAsync(User.Id, BuildRecipe(otherRecipe.Name, Category.Id, Ingredient.Id));
        var duplicateUpdate = () => Recipes.UpdateAsync(User.Id, existing.Id, BuildRecipe(otherRecipe.Name, Category.Id, Ingredient.Id));
        var missingUpdate = () => Recipes.UpdateAsync(User.Id, Guid.NewGuid(), new CreateRecipeDto());

        // Assert
        await blankName.Should().ThrowAsync<ArgumentException>();
        await noSteps.Should().ThrowAsync<ArgumentException>().WithMessage("*preparation step*");
        await noIngredients.Should().ThrowAsync<ArgumentException>().WithMessage("*at least one ingredient*");
        await noCategories.Should().ThrowAsync<ArgumentException>().WithMessage("*at least one category*");
        await missingUser.Should().ThrowAsync<KeyNotFoundException>();
        await missingCategory.Should().ThrowAsync<ArgumentException>().WithMessage("*categories do not exist*");
        await wrongUsersCategory.Should().ThrowAsync<ArgumentException>().WithMessage("*categories do not exist*");
        await missingIngredient.Should().ThrowAsync<ArgumentException>().WithMessage("*ingredients do not exist*");
        await duplicateName.Should().ThrowAsync<NameConflictException>();
        await duplicateUpdate.Should().ThrowAsync<NameConflictException>();
        await missingUpdate.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Test]
    public async Task ReadsAndDeletesEnforceOwnerScopeAndFilterNotFoundCases()
    {
        // Arrange
        var recipe = await CreateRecipeAsync(User.Id, "lookup-recipe", Category.Id, Ingredient.Id);
        var reader = await Users.CreateAsync("lookup-reader");
        var otherUser = await Users.CreateAsync("lookup-other-owner");
        var otherCategory = await Categories.CreateAsync(otherUser.Id, new CreateCategoryDto { Name = "lookup-other-category" });
        var otherIngredient = await Ingredients.CreateAsync(otherUser.Id, new CreateIngredientDto { Name = "lookup-other-ingredient" });
        await CreateRecipeAsync(otherUser.Id, "lookup-other-recipe", otherCategory.Id, otherIngredient.Id);

        // Act
        var missingRecipe = () => Recipes.GetByIdAsync(User.Id, Guid.NewGuid());
        var wrongOwnerRecipe = () => Recipes.GetByIdAsync(reader.Id, recipe.Id);
        var missingOwner = () => Recipes.GetAllAsync(reader.Id, "missing-owner");
        var missingName = await Recipes.GetByNameAsync(User.Id, "unknown-recipe");
        var otherUsersRecipeByName = await Recipes.GetByNameAsync(reader.Id, recipe.Name);
        var missingNameRequester = () => Recipes.GetByNameAsync(Guid.NewGuid(), recipe.Name);
        var missingCategory = () => Recipes.GetByCategoryAsync(User.Id, "unknown-category");
        var wrongOwnerCategory = () => Recipes.GetByCategoryAsync(reader.Id, Category.Name);
        var missingIngredient = () => Recipes.GetByIngredientAsync(User.Id, "unknown-ingredient");
        var missingFavoriteRecipe = () => Recipes.FavoriteRecipeAsync(reader.Id, "unknown-recipe");
        var missingFavoriteUser = () => Recipes.FavoriteRecipeAsync(Guid.NewGuid(), recipe.Name);
        var missingFavoritesUser = () => Recipes.GetFavoriteRecipesAsync(Guid.NewGuid());
        var missingDelete = () => Recipes.DeleteAsync(User.Id, Guid.NewGuid());

        // Assert
        await missingRecipe.Should().ThrowAsync<KeyNotFoundException>();
        await wrongOwnerRecipe.Should().ThrowAsync<KeyNotFoundException>();
        await missingOwner.Should().ThrowAsync<KeyNotFoundException>();
        missingName.Should().BeNull();
        otherUsersRecipeByName.Should().BeEquivalentTo(recipe);
        await missingNameRequester.Should().ThrowAsync<KeyNotFoundException>();
        await missingCategory.Should().ThrowAsync<KeyNotFoundException>();
        await wrongOwnerCategory.Should().ThrowAsync<KeyNotFoundException>();
        await missingIngredient.Should().ThrowAsync<KeyNotFoundException>();
        await missingFavoriteRecipe.Should().ThrowAsync<KeyNotFoundException>();
        await missingFavoriteUser.Should().ThrowAsync<KeyNotFoundException>();
        await missingFavoritesUser.Should().ThrowAsync<KeyNotFoundException>();
        await missingDelete.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Test]
    public async Task DeleteRemovesRecipeForOwner()
    {
        // Arrange
        var recipe = await CreateRecipeAsync(User.Id, "delete-recipe", Category.Id, Ingredient.Id);

        // Act
        await Recipes.DeleteAsync(User.Id, recipe.Id);
        var deleted = () => Recipes.GetByIdAsync(User.Id, recipe.Id);

        // Assert
        await deleted.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Test]
    public async Task FiltersReturnEmptyWhenNoRecipeMatches()
    {
        // Arrange
        var unusedCategory = await Categories.CreateAsync(User.Id, new CreateCategoryDto { Name = "unused-category" });
        var unusedIngredient = await Ingredients.CreateAsync(User.Id, new CreateIngredientDto { Name = "unused-ingredient" });

        // Act
        var noCategoryRecipes = await Recipes.GetByCategoryAsync(User.Id, unusedCategory.Name);
        var noIngredientRecipes = await Recipes.GetByIngredientAsync(User.Id, unusedIngredient.Name);

        // Assert
        noCategoryRecipes.Should().BeEmpty();
        noIngredientRecipes.Should().BeEmpty();
    }

    private static CreateRecipeDto BuildRecipe(string name, Guid categoryId, Guid ingredientId, string description) => new()
    {
        Name = name,
        Description = description,
        PreparationSteps = ["Prepare"],
        Categories = [categoryId],
        RecipeIngredients = [new CreateRecipeIngredientDto { Ingredient = ingredientId, Quantity = 1, Unit = UnitDto.Gram }]
    };
}
