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
        var byCategory = await Recipes.GetByCategoryAsync(User.Id, Category.Id);
        var byIngredient = await Recipes.GetByIngredientAsync(User.Id, Ingredient.Id);
        var byIdForReader = await Recipes.GetByIdAsync(reader.Id, recipe.Id);
        var allForOwner = await Recipes.GetAllAsync(reader.Id, User.Id);
        var byIngredientForOwner = await Recipes.GetByIngredientAsync(reader.Id, Ingredient.Id, User.Id);
        var byIngredientForReader = await Recipes.GetByIngredientAsync(reader.Id, Ingredient.Id);
        var isFavorite = await Recipes.ToggleFavoriteAsync(reader.Id, recipe.Id);
        var favorite = await Recipes.GetFavoriteRecipesAsync(reader.Id);
        var isStillFavorite = await Recipes.ToggleFavoriteAsync(reader.Id, recipe.Id);
        var noLongerFavorite = await Recipes.GetFavoriteRecipesAsync(reader.Id);

        // Assert
        updated.Description.Should().Be("Updated");
        byId.Should().BeEquivalentTo(updated);
        all.Should().ContainSingle(item => item.Id == recipe.Id);
        byName.Should().BeEquivalentTo(updated);
        byCategory.Should().ContainSingle(item => item.Id == recipe.Id);
        byIngredient.Should().ContainSingle(item => item.Id == recipe.Id);
        byIdForReader.Should().BeEquivalentTo(updated);
        allForOwner.Should().ContainSingle(item => item.Id == recipe.Id);
        byIngredientForOwner.Should().ContainSingle(item => item.Id == recipe.Id);
        byIngredientForReader.Should().BeEmpty();
        isFavorite.Should().BeTrue();
        favorite.Should().ContainSingle(item => item.Id == recipe.Id);
        isStillFavorite.Should().BeFalse();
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
        var missingIngredient = () => Recipes.CreateAsync(User.Id, BuildRecipe("bad-ingredient", Category.Id, Guid.NewGuid()));
        var duplicateName = () => Recipes.CreateAsync(User.Id, BuildRecipe(otherRecipe.Name, Category.Id, Ingredient.Id));
        var duplicateUpdate = () => Recipes.UpdateAsync(User.Id, existing.Id, BuildRecipe(otherRecipe.Name, Category.Id, Ingredient.Id));
        var missingUpdate = () => Recipes.UpdateAsync(User.Id, Guid.NewGuid(), validInput);
        var foreignUpdate = () => Recipes.UpdateAsync(otherUser.Id, existing.Id, validInput);

        // Assert
        await blankName.Should().ThrowAsync<ArgumentException>();
        await noSteps.Should().ThrowAsync<ArgumentException>().WithMessage("*preparation step*");
        await noIngredients.Should().ThrowAsync<ArgumentException>().WithMessage("*at least one ingredient*");
        await noCategories.Should().ThrowAsync<ArgumentException>().WithMessage("*at least one category*");
        await missingUser.Should().ThrowAsync<NotFoundException>();
        await missingCategory.Should().ThrowAsync<ArgumentException>().WithMessage("*categories do not exist*");
        await missingIngredient.Should().ThrowAsync<ArgumentException>().WithMessage("*ingredients do not exist*");
        await duplicateName.Should().ThrowAsync<NameConflictException>();
        await duplicateUpdate.Should().ThrowAsync<NameConflictException>();
        await missingUpdate.Should().ThrowAsync<NotFoundException>();
        await foreignUpdate.Should().ThrowAsync<AccessDeniedException>().WithMessage("*user who created it*");
    }

    [Test]
    public async Task ReadsAndDeletesReportMissingUsersRecipesCategoriesAndIngredients()
    {
        // Arrange
        var recipe = await CreateRecipeAsync(User.Id, "lookup-recipe", Category.Id, Ingredient.Id);
        var reader = await Users.CreateAsync("lookup-reader");
        var otherUser = await Users.CreateAsync("lookup-other-owner");
        var otherCategory = await Categories.CreateAsync(otherUser.Id, new CreateCategoryDto { Name = "lookup-other-category" });
        var otherIngredient = await Ingredients.CreateAsync(otherUser.Id, new CreateIngredientDto { Name = "lookup-other-ingredient" });
        var otherRecipe = await CreateRecipeAsync(otherUser.Id, "lookup-other-recipe", otherCategory.Id, otherIngredient.Id);

        // Act
        var missingRecipe = () => Recipes.GetByIdAsync(User.Id, Guid.NewGuid());
        var missingRequester = () => Recipes.GetByIdAsync(Guid.NewGuid(), recipe.Id);
        var otherUsersCategory = await Recipes.GetByCategoryAsync(reader.Id, otherCategory.Id, otherUser.Id);
        var readersOwnInOtherCategory = await Recipes.GetByCategoryAsync(reader.Id, otherCategory.Id);
        var missingCategoryOwner = () => Recipes.GetByCategoryAsync(reader.Id, otherCategory.Id, Guid.NewGuid());
        var missingOwner = () => Recipes.GetAllAsync(reader.Id, Guid.NewGuid());
        var missingIngredientOwner = () => Recipes.GetByIngredientAsync(reader.Id, Ingredient.Id, Guid.NewGuid());
        var missingName = await Recipes.GetByNameAsync(User.Id, "unknown-recipe");
        var otherUsersRecipeByName = await Recipes.GetByNameAsync(reader.Id, recipe.Name);
        var missingNameRequester = () => Recipes.GetByNameAsync(Guid.NewGuid(), recipe.Name);
        var missingCategory = () => Recipes.GetByCategoryAsync(User.Id, Guid.NewGuid());
        var missingIngredient = () => Recipes.GetByIngredientAsync(User.Id, Guid.NewGuid());
        var missingFavoriteRecipe = () => Recipes.ToggleFavoriteAsync(reader.Id, Guid.NewGuid());
        var missingFavoriteUser = () => Recipes.ToggleFavoriteAsync(Guid.NewGuid(), recipe.Id);
        var missingFavoritesUser = () => Recipes.GetFavoriteRecipesAsync(Guid.NewGuid());
        var missingDelete = () => Recipes.DeleteAsync(User.Id, Guid.NewGuid());
        var foreignDelete = () => Recipes.DeleteAsync(reader.Id, recipe.Id);

        // Assert
        await missingRecipe.Should().ThrowAsync<NotFoundException>();
        await missingRequester.Should().ThrowAsync<NotFoundException>();
        otherUsersCategory.Should().ContainSingle(item => item.Id == otherRecipe.Id);
        readersOwnInOtherCategory.Should().BeEmpty();
        await missingCategoryOwner.Should().ThrowAsync<NotFoundException>();
        await missingOwner.Should().ThrowAsync<NotFoundException>();
        await missingIngredientOwner.Should().ThrowAsync<NotFoundException>();
        missingName.Should().BeNull();
        otherUsersRecipeByName.Should().BeEquivalentTo(recipe);
        await missingNameRequester.Should().ThrowAsync<NotFoundException>();
        await missingCategory.Should().ThrowAsync<NotFoundException>();
        await missingIngredient.Should().ThrowAsync<NotFoundException>();
        await missingFavoriteRecipe.Should().ThrowAsync<NotFoundException>();
        await missingFavoriteUser.Should().ThrowAsync<NotFoundException>();
        await missingFavoritesUser.Should().ThrowAsync<NotFoundException>();
        await missingDelete.Should().ThrowAsync<NotFoundException>();
        await foreignDelete.Should().ThrowAsync<AccessDeniedException>();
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
        await deleted.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task FiltersReturnEmptyWhenNoRecipeMatches()
    {
        // Arrange
        var unusedCategory = await Categories.CreateAsync(User.Id, new CreateCategoryDto { Name = "unused-category" });
        var unusedIngredient = await Ingredients.CreateAsync(User.Id, new CreateIngredientDto { Name = "unused-ingredient" });

        // Act
        var noCategoryRecipes = await Recipes.GetByCategoryAsync(User.Id, unusedCategory.Id);
        var noIngredientRecipes = await Recipes.GetByIngredientAsync(User.Id, unusedIngredient.Id);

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
