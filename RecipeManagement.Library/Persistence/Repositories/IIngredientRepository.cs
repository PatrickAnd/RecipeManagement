using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal interface IIngredientRepository
{
    Task<Ingredient> AddAsync(Ingredient ingredient, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Ingredient> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ICollection<Ingredient>> GetByIdsAsync(ICollection<Guid> ids, CancellationToken cancellationToken = default);

    Task<Ingredient?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> NameExistsAsync(string name, CancellationToken cancellationToken = default);
}
