using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal interface IRecipeRepository
{
    Task<Recipe> AddAsync(Recipe recipe, CancellationToken token);

    Task<Recipe> UpdateAsync(Recipe existingRecipe, Recipe updatedRecipe, CancellationToken token);

    Task<Recipe> GetByIdAsync(Guid id, CancellationToken token);

    Task<IReadOnlyList<Recipe>> GetAllAsync(Guid ownerId, CancellationToken token);

    Task<Recipe?> GetByNameAsync(string name, CancellationToken token);

    Task<IReadOnlyList<Recipe>> GetByCategoryAsync(Guid ownerId, Guid categoryId, CancellationToken token);

    Task<IReadOnlyList<Recipe>> GetByIngredientAsync(Guid ownerId, Guid ingredientId, CancellationToken token);

    Task DeleteAsync(Recipe recipe, CancellationToken token);

    Task SetFavoriteAsync(Recipe recipe, User user, bool isFavorite, CancellationToken token);

    Task<IReadOnlyList<Recipe>> GetFavoriteRecipesAsync(Guid userId, CancellationToken token);
}
