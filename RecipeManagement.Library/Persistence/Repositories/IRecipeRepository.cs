using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal interface IRecipeRepository
{
    Task<Recipe> AddAsync(Recipe recipe, CancellationToken cancellationToken);

    Task<Recipe> UpdateAsync(Recipe existingRecipe, Recipe updatedRecipe, CancellationToken cancellationToken);

    Task<Recipe> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Recipe>> GetAllAsync(Guid userId, CancellationToken cancellationToken);

    Task<Recipe?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    Task DeleteAsync(Recipe recipe, CancellationToken cancellationToken);
    Task<IReadOnlyList<Recipe>> GetByCategoryAsync(Guid recipeOwnerId, string category, CancellationToken token);
}
