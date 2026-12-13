using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal interface IRecipeRepository
{
    Task<Recipe> AddAsync(Recipe recipe, CancellationToken token);

    Task<Recipe> UpdateAsync(Recipe existingRecipe, Recipe updatedRecipe, CancellationToken token);

    Task<Recipe> GetByIdAsync(Guid id, Guid userId, CancellationToken token);

    Task<IReadOnlyList<Recipe>> GetAllAsync(Guid userId, CancellationToken token);

    Task<Recipe?> GetByNameAsync(string name, CancellationToken token = default);

    Task<IReadOnlyList<Recipe>> GetByCategoryAsync(Guid recipeOwnerId, string category, CancellationToken token);

    Task DeleteAsync(Recipe recipe, CancellationToken token);
}
