using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal interface IIngredientRepository
{
    Task<Ingredient> AddAsync(Ingredient ingredient, CancellationToken token);

    Task<IReadOnlyList<Ingredient>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken token);

    Task<Ingredient?> GetByNameAsync(string name, CancellationToken token);

    Task<IReadOnlyList<Ingredient>> GetAllAsync(CancellationToken token);

    Task<bool> ExistsAsync(Guid id, CancellationToken token);
}
