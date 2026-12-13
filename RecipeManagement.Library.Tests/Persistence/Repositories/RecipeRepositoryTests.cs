using FluentAssertions;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Persistence.Repositories;

[TestFixture]
public class RecipeRepositoryTests : UnitTestBase
{
    [Test]
    public async Task AddAndRetrieveRecipesByIdAllNameCategoryAndIngredient()
    {
        // Arrange
        var recipe = new Recipe(Guid.NewGuid(), await UserRepository.GetByIdAsync(User.Id, CancellationToken.None),
            "repository-recipe", "Description", ["Prepare"],
            [new RecipeIngredient { Ingredient = await IngredientRepository.GetByIdAsync(Ingredient.Id, CancellationToken.None), Quantity = 1, Unit = Unit.Gram }],
            [await CategoryRepository.GetByIdAsync(Category.Id, User.Id, CancellationToken.None)]);

        // Act
        var added = await RecipeRepository.AddAsync(recipe, CancellationToken.None);
        var byId = await RecipeRepository.GetByIdAsync(recipe.Id, User.Id, CancellationToken.None);
        var all = await RecipeRepository.GetAllAsync(User.Id, CancellationToken.None);
        var byName = await RecipeRepository.GetByNameAsync(recipe.Name, CancellationToken.None);
        var byCategory = await RecipeRepository.GetByCategoryAsync(User.Id, recipe.Categories.Single(), CancellationToken.None);
        var byIngredient = await RecipeRepository.GetByIngredientAsync(User.Id, recipe.RecipeIngredients.Single().Ingredient, CancellationToken.None);
        var missingName = await RecipeRepository.GetByNameAsync("not-found", CancellationToken.None);

        // Assert
        added.Id.Should().Be(recipe.Id);
        byId.Name.Should().Be(recipe.Name);
        all.Should().ContainSingle(item => item.Id == recipe.Id);
        byName.Should().NotBeNull();
        byCategory.Should().ContainSingle(item => item.Id == recipe.Id);
        byIngredient.Should().ContainSingle(item => item.Id == recipe.Id);
        missingName.Should().BeNull();
    }

    [Test]
    public async Task RejectDuplicateNamesAndUpdateRecipe()
    {
        // Arrange
        var input = await CreateRecipeAsync(User.Id, "update-repository-recipe", Category.Id, Ingredient.Id);
        var existing = await RecipeRepository.GetByIdAsync(input.Id, User.Id, CancellationToken.None);
        var duplicate = await CreateRecipeAsync(User.Id, "duplicate-repository-recipe", Category.Id, Ingredient.Id);
        var duplicateDomain = await RecipeRepository.GetByIdAsync(duplicate.Id, User.Id, CancellationToken.None);
        var updated = new Recipe(existing.Id, existing.User, "updated-repository-recipe", "Updated",
            ["Updated step"], existing.RecipeIngredients.ToList(), existing.Categories.ToList());

        // Act
        var result = await RecipeRepository.UpdateAsync(existing, updated, CancellationToken.None);
        var duplicateAdd = () => RecipeRepository.AddAsync(CopyRecipe(duplicateDomain), CancellationToken.None);
        // A failed save discards tracked entities, so the update loads its recipe again.
        var duplicateUpdate = async () =>
        {
            var current = await RecipeRepository.GetByIdAsync(existing.Id, User.Id, CancellationToken.None);
            await RecipeRepository.UpdateAsync(current,
                new Recipe(current.Id, current.User, duplicate.Name, "", ["Step"], current.RecipeIngredients.ToList(), current.Categories.ToList()),
                CancellationToken.None);
        };

        // Assert
        result.Name.Should().Be("updated-repository-recipe");
        result.Description.Should().Be("Updated");
        await duplicateAdd.Should().ThrowAsync<NameConflictException>();
        await duplicateUpdate.Should().ThrowAsync<NameConflictException>();
    }

    [Test]
    public async Task ToggleFavoriteAddsAndRemovesAndReturnsFavorites()
    {
        // Arrange
        var created = await CreateRecipeAsync(User.Id, "favorite-repository-recipe", Category.Id, Ingredient.Id);
        var recipe = await RecipeRepository.GetByIdAsync(created.Id, User.Id, CancellationToken.None);
        var reader = await UserRepository.GetByIdAsync(User.Id, CancellationToken.None);
        var otherUser = await UserRepository.AddAsync(new User("favorite-other-user"), CancellationToken.None);

        // Act
        await RecipeRepository.ToggleFavorite(recipe, reader, CancellationToken.None);
        var favorites = await RecipeRepository.GetFavoriteRecipesAsync(reader, CancellationToken.None);
        await RecipeRepository.ToggleFavorite(recipe, reader, CancellationToken.None);
        var empty = await RecipeRepository.GetFavoriteRecipesAsync(reader, CancellationToken.None);
        var otherFavorites = await RecipeRepository.GetFavoriteRecipesAsync(otherUser, CancellationToken.None);

        // Assert
        favorites.Should().ContainSingle().Which.Id.Should().Be(recipe.Id);
        empty.Should().BeEmpty();
        otherFavorites.Should().BeEmpty();
    }

    [Test]
    public async Task DeleteRemovesRecipeAndItsAssociations()
    {
        // Arrange
        var created = await CreateRecipeAsync(User.Id, "delete-repository-recipe", Category.Id, Ingredient.Id);
        var recipe = await RecipeRepository.GetByIdAsync(created.Id, User.Id, CancellationToken.None);

        // Act
        await RecipeRepository.DeleteAsync(recipe, CancellationToken.None);
        var remaining = await RecipeRepository.GetAllAsync(User.Id, CancellationToken.None);

        // Assert
        remaining.Should().BeEmpty();
        (await IngredientRepository.GetByIdAsync(Ingredient.Id, CancellationToken.None)).Name.Should().Be(Ingredient.Name);
    }

    private static Recipe CopyRecipe(Recipe recipe) => new(Guid.NewGuid(), recipe.User, recipe.Name,
        recipe.Description, recipe.PreparationSteps.ToList(), recipe.RecipeIngredients.ToList(), recipe.Categories.ToList());
}
