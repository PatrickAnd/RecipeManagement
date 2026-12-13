using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal interface IRecipeRepository
{
    Task<Recipe> AddAsync(Recipe recipe, CancellationToken token);

    Task<Recipe> UpdateAsync(Recipe existingRecipe, Recipe updatedRecipe, CancellationToken token);

    Task<Recipe> GetByIdAsync(Guid id, Guid userId, CancellationToken token);

    Task<IReadOnlyList<Recipe>> GetAllAsync(Guid userId, CancellationToken token);

    Task<Recipe?> GetByNameAsync(string name, CancellationToken token = default);

    Task<IReadOnlyList<Recipe>> GetByCategoryAsync(Guid recipeOwnerId, Category category, CancellationToken token);

    Task<IReadOnlyList<Recipe>> GetByIngredientAsync(Guid recipeOwnerId, Ingredient ingredient, CancellationToken token);

    Task DeleteAsync(Recipe recipe, CancellationToken token);

    Task ToggleFavorite(Recipe recipe, User user, CancellationToken token);

    Task<IReadOnlyList<Recipe>> GetFavoriteRecipesAsync(User user, CancellationToken token);
}
