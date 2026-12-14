using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal interface ICategoryRepository
{
    Task<Category> AddAsync(Category category, CancellationToken token = default);

    Task<Category> UpdateAsync(Category existingCategory, Category updatedCategory, CancellationToken token = default);

    Task DeleteAsync(Category category, CancellationToken token = default);

    Task<Category> GetByIdAsync(Guid id, CancellationToken token = default);

    Task<ICollection<Category>> GetByIdsAsync(ICollection<Guid> ids, CancellationToken token = default);

    Task<Category?> GetByNameAsync(string name, CancellationToken token = default);

    Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken token = default);

    Task<bool> ExistsAsync(Guid id, CancellationToken token = default);
}
