using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.IntegrationTests;

[TestFixture]
public class RecipeServiceTests : IntegrationTestBase
{
    [Test]
    public async Task CreateRetrieveAndFilterRecipeThroughPublicServices()
    {
        // Arrange
        var user = await RegisterAsync("recipe-owner");
        var category = await Categories.CreateAsync(user, new CreateCategoryDto
        {
            Name = "Dinner",
            Description = "Evening meals"
        });
        var ingredient = await Ingredients.CreateAsync(user, new CreateIngredientDto
        {
            Name = "Rice",
            Description = "Long grain rice"
        });
        var recipeInput = new CreateRecipeDto
        {
            Name = "Rice bowl",
            Description = "A simple dinner",
            PreparationSteps = ["Cook rice", "Serve warm"],
            Categories = [category.Id],
            RecipeIngredients = [new CreateRecipeIngredientDto
            {
                Ingredient = ingredient.Id,
                Quantity = 1,
                Unit = UnitDto.Gram
            }]
        };

        // Act
        var created = await Recipes.CreateAsync(user, recipeInput);
        var byId = await Recipes.GetByIdAsync(user, created.Id);
        var byName = await Recipes.GetByNameAsync(user, created.Name);
        var all = await Recipes.GetAllAsync(user);
        var byCategory = await Recipes.GetByCategoryAsync(user, category.Id);
        var byIngredient = await Recipes.GetByIngredientAsync(user, ingredient.Id);

        // Assert
        byId.Name.Should().Be("Rice bowl");
        byName.Should().NotBeNull();
        byName!.Id.Should().Be(created.Id);
        all.Should().ContainSingle(recipe => recipe.Id == created.Id);
        byCategory.Should().ContainSingle(recipe => recipe.Id == created.Id);
        byIngredient.Should().ContainSingle(recipe => recipe.Id == created.Id);
        created.PreparationSteps.Should().Equal("Cook rice", "Serve warm");
        created.RecipeIngredients.Should().ContainSingle(item => item.Ingredient.Name == "Rice");
        created.Categories.Should().ContainSingle(item => item.Name == "Dinner");
    }

    [Test]
    public async Task MarkAndUnmarkFavoriteCanBeRepeated()
    {
        // Arrange
        var owner = await RegisterAsync("favorite-owner");
        var category = await Categories.CreateAsync(owner, new CreateCategoryDto
        {
            Name = "Dessert",
            Description = "Sweet dishes"
        });
        var ingredient = await Ingredients.CreateAsync(owner, new CreateIngredientDto
        {
            Name = "Cocoa",
            Description = "Unsweetened cocoa"
        });
        var brownie = await Recipes.CreateAsync(owner, new CreateRecipeDto
        {
            Name = "Brownie",
            Description = "Chocolate brownie",
            PreparationSteps = ["Bake"],
            Categories = [category.Id],
            RecipeIngredients = [new CreateRecipeIngredientDto
            {
                Ingredient = ingredient.Id,
                Quantity = 2,
                Unit = UnitDto.Piece
            }]
        });
        var reader = await RegisterAsync("favorite-reader");

        // Act
        await Recipes.MarkFavoriteAsync(reader, brownie.Id);
        await Recipes.MarkFavoriteAsync(reader, brownie.Id);
        var afterAdding = await Recipes.GetFavoriteRecipesAsync(reader);
        await Recipes.UnmarkFavoriteAsync(reader, brownie.Id);
        await Recipes.UnmarkFavoriteAsync(reader, brownie.Id);
        var afterRemoving = await Recipes.GetFavoriteRecipesAsync(reader);

        // Assert
        afterAdding.Should().ContainSingle(recipe => recipe.Name == "Brownie");
        afterRemoving.Should().BeEmpty();
    }

    [Test]
    public async Task DeletingRecipePreservesSharedIngredientAndRejectsCategoryDeletionWhileUsed()
    {
        // Arrange
        var user = await RegisterAsync("deletion-owner");
        var category = await Categories.CreateAsync(user, new CreateCategoryDto
        {
            Name = "Breakfast",
            Description = "Morning meals"
        });
        var ingredient = await Ingredients.CreateAsync(user, new CreateIngredientDto
        {
            Name = "Oats",
            Description = "Rolled oats"
        });
        var recipe = await Recipes.CreateAsync(user, new CreateRecipeDto
        {
            Name = "Porridge",
            Description = "Warm oats",
            PreparationSteps = ["Boil"],
            Categories = [category.Id],
            RecipeIngredients = [new CreateRecipeIngredientDto
            {
                Ingredient = ingredient.Id,
                Quantity = 1,
                Unit = UnitDto.Piece
            }]
        });

        // Act
        RuleViolationException? categoryDeletionException = null;
        try
        {
            await Categories.DeleteAsync(user, category.Id);
        }
        catch (RuleViolationException exception)
        {
            categoryDeletionException = exception;
        }

        await Recipes.DeleteAsync(user, recipe.Id);
        var retainedIngredient = await Ingredients.GetByNameAsync(user, ingredient.Name);
        await Categories.DeleteAsync(user, category.Id);

        // Assert
        categoryDeletionException.Should().NotBeNull();
        categoryDeletionException!.Message.Should().Contain("assigned to one or more recipes");
        retainedIngredient.Should().NotBeNull();
        (await Recipes.GetAllAsync(user)).Should().BeEmpty();
        (await Categories.GetByNameAsync(user, category.Name)).Should().BeNull();
    }

    [Test]
    public async Task UpdateAndReadRecipesOwnedByAnotherUser()
    {
        // Arrange
        var setup = await CreateRecipeAsync("recipe-api-owner", "original-recipe");
        var reader = await RegisterAsync("recipe-api-reader");
        var updatedInput = new CreateRecipeDto
        {
            Name = "updated-recipe",
            Description = "Updated description",
            PreparationSteps = ["First", "Second"],
            Categories = [setup.Category.Id],
            RecipeIngredients = [new CreateRecipeIngredientDto
            {
                Ingredient = setup.Ingredient.Id,
                Quantity = 3,
                Unit = UnitDto.Kilogram
            }]
        };

        // Act
        var updated = await Recipes.UpdateAsync(setup.User, setup.Recipe.Id, updatedInput);
        var byIdForReader = await Recipes.GetByIdAsync(reader, updated.Id);
        var allForReader = await Recipes.GetAllAsync(reader, setup.User.Id);
        var byName = await Recipes.GetByNameAsync(setup.User, updated.Name);

        // Assert
        updated.Description.Should().Be("Updated description");
        updated.PreparationSteps.Should().Equal("First", "Second");
        updated.RecipeIngredients.Should().ContainSingle(item => item.Quantity == 3 && item.Unit == UnitDto.Kilogram);
        byIdForReader.Should().BeEquivalentTo(updated);
        byIdForReader.Owner.Should().BeEquivalentTo(setup.User);
        byIdForReader.Categories.Should().ContainSingle().Which.Owner.Should().BeEquivalentTo(setup.User);
        allForReader.Should().ContainSingle(recipe => recipe.Id == updated.Id);
        byName.Should().BeEquivalentTo(updated);
    }

    [Test]
    public async Task GetByNameReturnsNullOrRecipesOfAnyOwner()
    {
        // Arrange
        var deletedUser = await CreateDeletedUserAsync();
        var setup = await CreateRecipeAsync("name-owner", "named-recipe");
        var otherUser = await RegisterAsync("name-reader");

        // Act
        var missing = await Recipes.GetByNameAsync(setup.User, "not-present");
        var otherUsersRecipe = await Recipes.GetByNameAsync(otherUser, setup.Recipe.Name);
        var missingRequester = () => Recipes.GetByNameAsync(deletedUser, setup.Recipe.Name);

        // Assert
        missing.Should().BeNull();
        otherUsersRecipe.Should().BeEquivalentTo(setup.Recipe);
        await missingRequester.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task ValidateRequiredDataAndReferences()
    {
        // Arrange
        var deletedUser = await CreateDeletedUserAsync();
        var user = await RegisterAsync("invalid-recipe-owner");
        var category = await Categories.CreateAsync(user, new CreateCategoryDto { Name = "Valid category" });
        var ingredient = await Ingredients.CreateAsync(user, new CreateIngredientDto { Name = "Valid ingredient" });
        var valid = BuildRecipeInput("valid-recipe", category.Id, ingredient.Id);

        // Act
        var blankName = () => Recipes.CreateAsync(user, BuildRecipeInput(" ", category.Id, ingredient.Id));
        var noSteps = () => Recipes.CreateAsync(user, new CreateRecipeDto
        {
            Name = "no-steps", Categories = [category.Id], RecipeIngredients = valid.RecipeIngredients
        });
        var noIngredients = () => Recipes.CreateAsync(user, new CreateRecipeDto
        {
            Name = "no-ingredients", PreparationSteps = ["Cook"], Categories = [category.Id]
        });
        var noCategories = () => Recipes.CreateAsync(user, new CreateRecipeDto
        {
            Name = "no-categories", PreparationSteps = ["Cook"], RecipeIngredients = valid.RecipeIngredients
        });
        var missingOwner = () => Recipes.CreateAsync(deletedUser, valid);
        var missingCategory = () => Recipes.CreateAsync(user, BuildRecipeInput("bad-category", Guid.NewGuid(), ingredient.Id));
        var missingIngredient = () => Recipes.CreateAsync(user, BuildRecipeInput("bad-ingredient", category.Id, Guid.NewGuid()));

        // Assert
        await blankName.Should().ThrowAsync<ArgumentException>();
        await noSteps.Should().ThrowAsync<ArgumentException>().WithMessage("*at least one preparation step*");
        await noIngredients.Should().ThrowAsync<ArgumentException>().WithMessage("*at least one ingredient*");
        await noCategories.Should().ThrowAsync<ArgumentException>().WithMessage("*at least one category*");
        await missingOwner.Should().ThrowAsync<NotFoundException>();
        await missingCategory.Should().ThrowAsync<ArgumentException>().WithMessage("*categories do not exist*");
        await missingIngredient.Should().ThrowAsync<ArgumentException>().WithMessage("*ingredients do not exist*");
    }

    [Test]
    public async Task RejectDuplicateNamesAndInvalidUpdates()
    {
        // Arrange
        var setup = await CreateRecipeAsync("update-owner", "recipe-one");
        var another = await CreateRecipeAsync("update-owner-two", "recipe-two");
        var duplicateName = BuildRecipeInput(another.Recipe.Name, setup.Category.Id, setup.Ingredient.Id);
        var invalidUpdate = new CreateRecipeDto { Name = "invalid-update" };
        var validUpdate = BuildRecipeInput("missing-update", setup.Category.Id, setup.Ingredient.Id);

        // Act
        var duplicateCreate = () => Recipes.CreateAsync(setup.User, duplicateName);
        var duplicateUpdate = () => Recipes.UpdateAsync(setup.User, setup.Recipe.Id, duplicateName);
        var missingUpdate = () => Recipes.UpdateAsync(setup.User, Guid.NewGuid(), validUpdate);
        var invalidInputUpdate = () => Recipes.UpdateAsync(setup.User, setup.Recipe.Id, invalidUpdate);

        // Assert
        await duplicateCreate.Should().ThrowAsync<NameConflictException>();
        await duplicateUpdate.Should().ThrowAsync<NameConflictException>();
        await missingUpdate.Should().ThrowAsync<NotFoundException>();
        await invalidInputUpdate.Should().ThrowAsync<ArgumentException>();
    }

    [Test]
    public async Task FilterByAnotherOwnersCategoryAndIngredient()
    {
        // Arrange
        var setup = await CreateRecipeAsync("filter-owner", "filter-recipe");
        var reader = await RegisterAsync("filter-reader");
        var unusedCategory = await Categories.CreateAsync(setup.User, new CreateCategoryDto { Name = "Unused category" });
        var unusedIngredient = await Ingredients.CreateAsync(setup.User, new CreateIngredientDto { Name = "Unused ingredient" });

        // Act
        var byCategory = await Recipes.GetByCategoryAsync(reader, setup.Category.Id, setup.User.Id);
        var byIngredient = await Recipes.GetByIngredientAsync(reader, setup.Ingredient.Id, setup.User.Id);
        var emptyCategory = await Recipes.GetByCategoryAsync(setup.User, unusedCategory.Id);
        var emptyIngredient = await Recipes.GetByIngredientAsync(setup.User, unusedIngredient.Id);
        var missingCategory = () => Recipes.GetByCategoryAsync(setup.User, Guid.NewGuid());
        var missingIngredient = () => Recipes.GetByIngredientAsync(setup.User, Guid.NewGuid());
        var missingOwner = () => Recipes.GetAllAsync(reader, Guid.NewGuid());

        // Assert
        byCategory.Should().ContainSingle(recipe => recipe.Id == setup.Recipe.Id);
        byIngredient.Should().ContainSingle(recipe => recipe.Id == setup.Recipe.Id);
        emptyCategory.Should().BeEmpty();
        emptyIngredient.Should().BeEmpty();
        await missingCategory.Should().ThrowAsync<NotFoundException>();
        await missingIngredient.Should().ThrowAsync<NotFoundException>();
        await missingOwner.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task ValidateUsersAndRecipesForFavorites()
    {
        // Arrange
        var deletedUser = await CreateDeletedUserAsync();
        var setup = await CreateRecipeAsync("favorite-errors-owner", "favorite-errors-recipe");
        var user = await RegisterAsync("favorite-errors-user");
        var emptyFavorites = await Recipes.GetFavoriteRecipesAsync(user);

        // Act
        var markMissingRecipe = () => Recipes.MarkFavoriteAsync(user, Guid.NewGuid());
        var markMissingUser = () => Recipes.MarkFavoriteAsync(deletedUser, setup.Recipe.Id);
        var unmarkMissingRecipe = () => Recipes.UnmarkFavoriteAsync(user, Guid.NewGuid());
        var unmarkMissingUser = () => Recipes.UnmarkFavoriteAsync(deletedUser, setup.Recipe.Id);
        var getMissingUserFavorites = () => Recipes.GetFavoriteRecipesAsync(deletedUser);

        // Assert
        emptyFavorites.Should().BeEmpty();
        await markMissingRecipe.Should().ThrowAsync<NotFoundException>();
        await markMissingUser.Should().ThrowAsync<NotFoundException>();
        await unmarkMissingRecipe.Should().ThrowAsync<NotFoundException>();
        await unmarkMissingUser.Should().ThrowAsync<NotFoundException>();
        await getMissingUserFavorites.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task OtherUsersCanReadButNotDeleteRecipes()
    {
        // Arrange
        var setup = await CreateRecipeAsync("delete-owner", "delete-recipe");
        var otherUser = await RegisterAsync("delete-other-user");

        // Act
        var missingRecipe = () => Recipes.DeleteAsync(setup.User, Guid.NewGuid());
        var otherUsersDelete = () => Recipes.DeleteAsync(otherUser, setup.Recipe.Id);
        var readByOtherUser = await Recipes.GetByIdAsync(otherUser, setup.Recipe.Id);

        // Assert
        await missingRecipe.Should().ThrowAsync<NotFoundException>();
        await otherUsersDelete.Should().ThrowAsync<AccessDeniedException>();
        readByOtherUser.Should().BeEquivalentTo(setup.Recipe);
    }
}
