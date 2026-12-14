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
        var user = await Users.CreateAsync("recipe-owner");
        var category = await Categories.CreateAsync(user.Id, new CreateCategoryDto
        {
            Name = "Dinner",
            Description = "Evening meals"
        });
        var ingredient = await Ingredients.CreateAsync(user.Id, new CreateIngredientDto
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
        var created = await Recipes.CreateAsync(user.Id, recipeInput);
        var byId = await Recipes.GetByIdAsync(user.Id, created.Id);
        var byName = await Recipes.GetByNameAsync(user.Id, created.Name);
        var all = await Recipes.GetAllAsync(user.Id);
        var byCategory = await Recipes.GetByCategoryAsync(user.Id, category.Id);
        var byIngredient = await Recipes.GetByIngredientAsync(user.Id, ingredient.Id);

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
    public async Task FavoriteToggleAddsAndRemovesRecipeForUser()
    {
        // Arrange
        var owner = await Users.CreateAsync("favorite-owner");
        var category = await Categories.CreateAsync(owner.Id, new CreateCategoryDto
        {
            Name = "Dessert",
            Description = "Sweet dishes"
        });
        var ingredient = await Ingredients.CreateAsync(owner.Id, new CreateIngredientDto
        {
            Name = "Cocoa",
            Description = "Unsweetened cocoa"
        });
        var brownie = await Recipes.CreateAsync(owner.Id, new CreateRecipeDto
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
        var reader = await Users.CreateAsync("favorite-reader");

        // Act
        var added = await Recipes.ToggleFavoriteAsync(reader.Id, brownie.Id);
        var afterAdding = await Recipes.GetFavoriteRecipesAsync(reader.Id);
        var stillFavorite = await Recipes.ToggleFavoriteAsync(reader.Id, brownie.Id);
        var afterRemoving = await Recipes.GetFavoriteRecipesAsync(reader.Id);

        // Assert
        added.Should().BeTrue();
        afterAdding.Should().ContainSingle(recipe => recipe.Name == "Brownie");
        stillFavorite.Should().BeFalse();
        afterRemoving.Should().BeEmpty();
    }

    [Test]
    public async Task DeletingRecipePreservesSharedIngredientAndRejectsCategoryDeletionWhileUsed()
    {
        // Arrange
        var user = await Users.CreateAsync("deletion-owner");
        var category = await Categories.CreateAsync(user.Id, new CreateCategoryDto
        {
            Name = "Breakfast",
            Description = "Morning meals"
        });
        var ingredient = await Ingredients.CreateAsync(user.Id, new CreateIngredientDto
        {
            Name = "Oats",
            Description = "Rolled oats"
        });
        var recipe = await Recipes.CreateAsync(user.Id, new CreateRecipeDto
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
            await Categories.DeleteAsync(user.Id, category.Id);
        }
        catch (RuleViolationException exception)
        {
            categoryDeletionException = exception;
        }

        await Recipes.DeleteAsync(user.Id, recipe.Id);
        var retainedIngredient = await Ingredients.GetByNameAsync(user.Id, ingredient.Name);
        await Categories.DeleteAsync(user.Id, category.Id);

        // Assert
        categoryDeletionException.Should().NotBeNull();
        categoryDeletionException!.Message.Should().Contain("assigned to one or more recipes");
        retainedIngredient.Should().NotBeNull();
        (await Recipes.GetAllAsync(user.Id)).Should().BeEmpty();
        (await Categories.GetByNameAsync(user.Id, category.Name)).Should().BeNull();
    }

    [Test]
    public async Task UpdateAndReadRecipesOwnedByAnotherUser()
    {
        // Arrange
        var setup = await CreateRecipeAsync("recipe-api-owner", "original-recipe");
        var reader = await Users.CreateAsync("recipe-api-reader");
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
        var updated = await Recipes.UpdateAsync(setup.User.Id, setup.Recipe.Id, updatedInput);
        var byIdForReader = await Recipes.GetByIdAsync(reader.Id, updated.Id);
        var allForReader = await Recipes.GetAllAsync(reader.Id, setup.User.Id);
        var byName = await Recipes.GetByNameAsync(setup.User.Id, updated.Name);

        // Assert
        updated.Description.Should().Be("Updated description");
        updated.PreparationSteps.Should().Equal("First", "Second");
        updated.RecipeIngredients.Should().ContainSingle(item => item.Quantity == 3 && item.Unit == UnitDto.Kilogram);
        byIdForReader.Should().BeEquivalentTo(updated);
        allForReader.Should().ContainSingle(recipe => recipe.Id == updated.Id);
        byName.Should().BeEquivalentTo(updated);
    }

    [Test]
    public async Task GetByNameReturnsNullOrRecipesOfAnyOwner()
    {
        // Arrange
        var setup = await CreateRecipeAsync("name-owner", "named-recipe");
        var otherUser = await Users.CreateAsync("name-reader");

        // Act
        var missing = await Recipes.GetByNameAsync(setup.User.Id, "not-present");
        var otherUsersRecipe = await Recipes.GetByNameAsync(otherUser.Id, setup.Recipe.Name);
        var missingRequester = () => Recipes.GetByNameAsync(Guid.NewGuid(), setup.Recipe.Name);

        // Assert
        missing.Should().BeNull();
        otherUsersRecipe.Should().BeEquivalentTo(setup.Recipe);
        await missingRequester.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task ValidateRequiredDataAndReferences()
    {
        // Arrange
        var user = await Users.CreateAsync("invalid-recipe-owner");
        var category = await Categories.CreateAsync(user.Id, new CreateCategoryDto { Name = "Valid category" });
        var ingredient = await Ingredients.CreateAsync(user.Id, new CreateIngredientDto { Name = "Valid ingredient" });
        var valid = BuildRecipeInput("valid-recipe", category.Id, ingredient.Id);

        // Act
        var blankName = () => Recipes.CreateAsync(user.Id, BuildRecipeInput(" ", category.Id, ingredient.Id));
        var noSteps = () => Recipes.CreateAsync(user.Id, new CreateRecipeDto
        {
            Name = "no-steps", Categories = [category.Id], RecipeIngredients = valid.RecipeIngredients
        });
        var noIngredients = () => Recipes.CreateAsync(user.Id, new CreateRecipeDto
        {
            Name = "no-ingredients", PreparationSteps = ["Cook"], Categories = [category.Id]
        });
        var noCategories = () => Recipes.CreateAsync(user.Id, new CreateRecipeDto
        {
            Name = "no-categories", PreparationSteps = ["Cook"], RecipeIngredients = valid.RecipeIngredients
        });
        var missingOwner = () => Recipes.CreateAsync(Guid.NewGuid(), valid);
        var missingCategory = () => Recipes.CreateAsync(user.Id, BuildRecipeInput("bad-category", Guid.NewGuid(), ingredient.Id));
        var missingIngredient = () => Recipes.CreateAsync(user.Id, BuildRecipeInput("bad-ingredient", category.Id, Guid.NewGuid()));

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
        var duplicateCreate = () => Recipes.CreateAsync(setup.User.Id, duplicateName);
        var duplicateUpdate = () => Recipes.UpdateAsync(setup.User.Id, setup.Recipe.Id, duplicateName);
        var missingUpdate = () => Recipes.UpdateAsync(setup.User.Id, Guid.NewGuid(), validUpdate);
        var invalidInputUpdate = () => Recipes.UpdateAsync(setup.User.Id, setup.Recipe.Id, invalidUpdate);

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
        var reader = await Users.CreateAsync("filter-reader");
        var unusedCategory = await Categories.CreateAsync(setup.User.Id, new CreateCategoryDto { Name = "Unused category" });
        var unusedIngredient = await Ingredients.CreateAsync(setup.User.Id, new CreateIngredientDto { Name = "Unused ingredient" });

        // Act
        var byCategory = await Recipes.GetByCategoryAsync(reader.Id, setup.Category.Id, setup.User.Id);
        var byIngredient = await Recipes.GetByIngredientAsync(reader.Id, setup.Ingredient.Id, setup.User.Id);
        var emptyCategory = await Recipes.GetByCategoryAsync(setup.User.Id, unusedCategory.Id);
        var emptyIngredient = await Recipes.GetByIngredientAsync(setup.User.Id, unusedIngredient.Id);
        var missingCategory = () => Recipes.GetByCategoryAsync(setup.User.Id, Guid.NewGuid());
        var missingIngredient = () => Recipes.GetByIngredientAsync(setup.User.Id, Guid.NewGuid());
        var missingOwner = () => Recipes.GetAllAsync(reader.Id, Guid.NewGuid());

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
        var setup = await CreateRecipeAsync("favorite-errors-owner", "favorite-errors-recipe");
        var user = await Users.CreateAsync("favorite-errors-user");
        var emptyFavorites = await Recipes.GetFavoriteRecipesAsync(user.Id);

        // Act
        var favoriteMissingRecipe = () => Recipes.ToggleFavoriteAsync(user.Id, Guid.NewGuid());
        var favoriteMissingUser = () => Recipes.ToggleFavoriteAsync(Guid.NewGuid(), setup.Recipe.Id);
        var getMissingUserFavorites = () => Recipes.GetFavoriteRecipesAsync(Guid.NewGuid());

        // Assert
        emptyFavorites.Should().BeEmpty();
        await favoriteMissingRecipe.Should().ThrowAsync<NotFoundException>();
        await favoriteMissingUser.Should().ThrowAsync<NotFoundException>();
        await getMissingUserFavorites.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task OtherUsersCanReadButNotDeleteRecipes()
    {
        // Arrange
        var setup = await CreateRecipeAsync("delete-owner", "delete-recipe");
        var otherUser = await Users.CreateAsync("delete-other-user");

        // Act
        var missingRecipe = () => Recipes.DeleteAsync(setup.User.Id, Guid.NewGuid());
        var otherUsersDelete = () => Recipes.DeleteAsync(otherUser.Id, setup.Recipe.Id);
        var readByOtherUser = await Recipes.GetByIdAsync(otherUser.Id, setup.Recipe.Id);

        // Assert
        await missingRecipe.Should().ThrowAsync<NotFoundException>();
        await otherUsersDelete.Should().ThrowAsync<AccessDeniedException>();
        readByOtherUser.Should().BeEquivalentTo(setup.Recipe);
    }
}
