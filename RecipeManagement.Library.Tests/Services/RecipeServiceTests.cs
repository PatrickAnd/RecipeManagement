using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Services;

[TestFixture]
public class RecipeServiceTests : UnitTestBase
{
    [Test]
    public async Task ResultsNameTheOwnersOfRecipesAndTheirCategories()
    {
        // Arrange
        var other = LogIn(await Users.CreateAsync(Admin, "owner-other-user", Password));
        var otherCategory = await Categories.CreateAsync(other, new CreateCategoryDto { Name = "owner-other-category" });
        var input = BuildRecipe("owner-mixed-recipe", Category.Id, Ingredient.Id) with
        {
            Categories = [Category.Id, otherCategory.Id]
        };
        var created = await Recipes.CreateAsync(other, input);
        await Recipes.MarkFavoriteAsync(User, created.Id);

        // Act
        var updated = await Recipes.UpdateAsync(other, created.Id, input);
        var byId = await Recipes.GetByIdAsync(User, created.Id);
        var byName = await Recipes.GetByNameAsync(User, created.Name);
        var all = await Recipes.GetAllAsync(User, other.Id);
        var byCategory = await Recipes.GetByCategoryAsync(User, Category.Id, other.Id);
        var byIngredient = await Recipes.GetByIngredientAsync(User, Ingredient.Id, other.Id);
        var favorites = await Recipes.GetFavoriteRecipesAsync(User);
        var categories = await Categories.GetAllAsync(User);
        var categoryById = await Categories.GetAsync(User, otherCategory.Id);
        var categoryByName = await Categories.GetByNameAsync(User, otherCategory.Name);
        var updatedCategory = await Categories.UpdateAsync(other, otherCategory.Id,
            new CreateCategoryDto { Name = otherCategory.Name });

        // Assert
        RecipeDto[] recipes = [created, updated, byId, byName!, .. all, .. byCategory, .. byIngredient, .. favorites];
        recipes.Should().HaveCount(8).And.AllSatisfy(recipe =>
        {
            recipe.Owner.Should().BeEquivalentTo(other);
            recipe.Categories.Single(c => c.Id == Category.Id).Owner.Should().BeEquivalentTo(User);
            recipe.Categories.Single(c => c.Id == otherCategory.Id).Owner.Should().BeEquivalentTo(other);
        });
        categories.Single(c => c.Id == Category.Id).Owner.Should().BeEquivalentTo(User);
        CategoryDto[] otherCategories = [otherCategory, categoryById, categoryByName!, updatedCategory,
            categories.Single(c => c.Id == otherCategory.Id)];
        otherCategories.Should().AllSatisfy(category => category.Owner.Should().BeEquivalentTo(other));
    }

    [Test]
    public async Task CreateUpdateGetFilterAndMarkFavorite()
    {
        // Arrange
        var recipe = await CreateRecipeAsync(User, "unit-recipe", Category.Id, Ingredient.Id);
        var reader = await Users.CreateAsync(Admin, "recipe-reader", Password);
        var updatedInput = BuildRecipe("updated-unit-recipe", Category.Id, Ingredient.Id, "Updated");

        // Act
        var updated = await Recipes.UpdateAsync(User, recipe.Id, updatedInput);
        var byId = await Recipes.GetByIdAsync(User, recipe.Id);
        var all = await Recipes.GetAllAsync(User);
        var byName = await Recipes.GetByNameAsync(User, updated.Name);
        var byCategory = await Recipes.GetByCategoryAsync(User, Category.Id);
        var byIngredient = await Recipes.GetByIngredientAsync(User, Ingredient.Id);
        var byIdForReader = await Recipes.GetByIdAsync(LogIn(reader), recipe.Id);
        var allForOwner = await Recipes.GetAllAsync(LogIn(reader), User.Id);
        var byIngredientForOwner = await Recipes.GetByIngredientAsync(LogIn(reader), Ingredient.Id, User.Id);
        var byIngredientForReader = await Recipes.GetByIngredientAsync(LogIn(reader), Ingredient.Id);
        await Recipes.MarkFavoriteAsync(LogIn(reader), recipe.Id);
        await Recipes.MarkFavoriteAsync(LogIn(reader), recipe.Id);
        var favorite = await Recipes.GetFavoriteRecipesAsync(LogIn(reader));
        await Recipes.UnmarkFavoriteAsync(LogIn(reader), recipe.Id);
        await Recipes.UnmarkFavoriteAsync(LogIn(reader), recipe.Id);
        var noLongerFavorite = await Recipes.GetFavoriteRecipesAsync(LogIn(reader));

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
        favorite.Should().ContainSingle(item => item.Id == recipe.Id);
        noLongerFavorite.Should().BeEmpty();
    }

    [Test]
    public async Task CreateAndUpdateValidateDataReferencesOwnershipAndConflicts()
    {
        // Arrange
        var existing = await CreateRecipeAsync(User, "already-existing", Category.Id, Ingredient.Id);
        var otherUser = await Users.CreateAsync(Admin, "other-recipe-owner", Password);
        var otherCategory = await Categories.CreateAsync(LogIn(otherUser), new CreateCategoryDto { Name = "other-category" });
        var otherRecipe = await CreateRecipeAsync(LogIn(otherUser), "other-existing-recipe", otherCategory.Id, Ingredient.Id);
        var validInput = BuildRecipe("candidate", Category.Id, Ingredient.Id);

        // Act
        var blankName = () => Recipes.CreateAsync(User, BuildRecipe(" ", Category.Id, Ingredient.Id));
        var noSteps = () => Recipes.CreateAsync(User, new CreateRecipeDto
        {
            Name = "missing-steps", Categories = [Category.Id], RecipeIngredients = validInput.RecipeIngredients
        });
        var noIngredients = () => Recipes.CreateAsync(User, new CreateRecipeDto
        {
            Name = "missing-ingredients", PreparationSteps = ["Cook"], Categories = [Category.Id]
        });
        var noCategories = () => Recipes.CreateAsync(User, new CreateRecipeDto
        {
            Name = "missing-categories", PreparationSteps = ["Cook"], RecipeIngredients = validInput.RecipeIngredients
        });
        var missingUser = () => Recipes.CreateAsync(LogIn(Guid.NewGuid()), validInput);
        var missingCategory = () => Recipes.CreateAsync(User, BuildRecipe("bad-category", Guid.NewGuid(), Ingredient.Id));
        var missingIngredient = () => Recipes.CreateAsync(User, BuildRecipe("bad-ingredient", Category.Id, Guid.NewGuid()));
        var duplicateName = () => Recipes.CreateAsync(User, BuildRecipe(otherRecipe.Name, Category.Id, Ingredient.Id));
        var duplicateUpdate = () => Recipes.UpdateAsync(User, existing.Id, BuildRecipe(otherRecipe.Name, Category.Id, Ingredient.Id));
        var missingUpdate = () => Recipes.UpdateAsync(User, Guid.NewGuid(), validInput);
        var foreignUpdate = () => Recipes.UpdateAsync(LogIn(otherUser), existing.Id, validInput);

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
        var recipe = await CreateRecipeAsync(User, "lookup-recipe", Category.Id, Ingredient.Id);
        var reader = await Users.CreateAsync(Admin, "lookup-reader", Password);
        var otherUser = await Users.CreateAsync(Admin, "lookup-other-owner", Password);
        var otherCategory = await Categories.CreateAsync(LogIn(otherUser), new CreateCategoryDto { Name = "lookup-other-category" });
        var otherIngredient = await Ingredients.CreateAsync(LogIn(otherUser), new CreateIngredientDto { Name = "lookup-other-ingredient" });
        var otherRecipe = await CreateRecipeAsync(LogIn(otherUser), "lookup-other-recipe", otherCategory.Id, otherIngredient.Id);

        // Act
        var missingRecipe = () => Recipes.GetByIdAsync(User, Guid.NewGuid());
        var missingRequester = () => Recipes.GetByIdAsync(LogIn(Guid.NewGuid()), recipe.Id);
        var otherUsersCategory = await Recipes.GetByCategoryAsync(LogIn(reader), otherCategory.Id, otherUser.Id);
        var readersOwnInOtherCategory = await Recipes.GetByCategoryAsync(LogIn(reader), otherCategory.Id);
        var missingCategoryOwner = () => Recipes.GetByCategoryAsync(LogIn(reader), otherCategory.Id, Guid.NewGuid());
        var missingOwner = () => Recipes.GetAllAsync(LogIn(reader), Guid.NewGuid());
        var missingIngredientOwner = () => Recipes.GetByIngredientAsync(LogIn(reader), Ingredient.Id, Guid.NewGuid());
        var missingName = await Recipes.GetByNameAsync(User, "unknown-recipe");
        var otherUsersRecipeByName = await Recipes.GetByNameAsync(LogIn(reader), recipe.Name);
        var missingNameRequester = () => Recipes.GetByNameAsync(LogIn(Guid.NewGuid()), recipe.Name);
        var missingCategory = () => Recipes.GetByCategoryAsync(User, Guid.NewGuid());
        var missingIngredient = () => Recipes.GetByIngredientAsync(User, Guid.NewGuid());
        var markMissingRecipe = () => Recipes.MarkFavoriteAsync(LogIn(reader), Guid.NewGuid());
        var markMissingUser = () => Recipes.MarkFavoriteAsync(LogIn(Guid.NewGuid()), recipe.Id);
        var unmarkMissingRecipe = () => Recipes.UnmarkFavoriteAsync(LogIn(reader), Guid.NewGuid());
        var unmarkMissingUser = () => Recipes.UnmarkFavoriteAsync(LogIn(Guid.NewGuid()), recipe.Id);
        var missingFavoritesUser = () => Recipes.GetFavoriteRecipesAsync(LogIn(Guid.NewGuid()));
        var missingDelete = () => Recipes.DeleteAsync(User, Guid.NewGuid());
        var foreignDelete = () => Recipes.DeleteAsync(LogIn(reader), recipe.Id);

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
        await markMissingRecipe.Should().ThrowAsync<NotFoundException>();
        await markMissingUser.Should().ThrowAsync<NotFoundException>();
        await unmarkMissingRecipe.Should().ThrowAsync<NotFoundException>();
        await unmarkMissingUser.Should().ThrowAsync<NotFoundException>();
        await missingFavoritesUser.Should().ThrowAsync<NotFoundException>();
        await missingDelete.Should().ThrowAsync<NotFoundException>();
        await foreignDelete.Should().ThrowAsync<AccessDeniedException>();
    }

    [Test]
    public async Task DeleteRemovesRecipeForOwner()
    {
        // Arrange
        var recipe = await CreateRecipeAsync(User, "delete-recipe", Category.Id, Ingredient.Id);

        // Act
        await Recipes.DeleteAsync(User, recipe.Id);
        var deleted = () => Recipes.GetByIdAsync(User, recipe.Id);

        // Assert
        await deleted.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task FiltersReturnEmptyWhenNoRecipeMatches()
    {
        // Arrange
        var unusedCategory = await Categories.CreateAsync(User, new CreateCategoryDto { Name = "unused-category" });
        var unusedIngredient = await Ingredients.CreateAsync(User, new CreateIngredientDto { Name = "unused-ingredient" });

        // Act
        var noCategoryRecipes = await Recipes.GetByCategoryAsync(User, unusedCategory.Id);
        var noIngredientRecipes = await Recipes.GetByIngredientAsync(User, unusedIngredient.Id);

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
