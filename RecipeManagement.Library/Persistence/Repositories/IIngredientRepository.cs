using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal interface IIngredientRepository
{
    Task<Ingredient> AddAsync(Ingredient ingredient, CancellationToken token = default);

    Task DeleteAsync(Guid id, CancellationToken token = default);

    Task<Ingredient> GetByIdAsync(Guid id, CancellationToken token = default);

    Task<ICollection<Ingredient>> GetByIdsAsync(ICollection<Guid> ids, CancellationToken token = default);

    Task<Ingredient?> GetByNameAsync(string name, CancellationToken token = default);
}
