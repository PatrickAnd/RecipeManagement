using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal interface ICategoryRepository
{
    Task<Category> AddAsync(Category category, CancellationToken token);

    Task<Category> UpdateAsync(Category existingCategory, Category updatedCategory, CancellationToken token);

    Task DeleteAsync(Category category, CancellationToken token);

    Task<Category> GetByIdAsync(Guid id, CancellationToken token);

    Task<IReadOnlyList<Category>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken token);

    Task<Category?> GetByNameAsync(string name, CancellationToken token);

    Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken token);

    Task<bool> ExistsAsync(Guid id, CancellationToken token);
}
