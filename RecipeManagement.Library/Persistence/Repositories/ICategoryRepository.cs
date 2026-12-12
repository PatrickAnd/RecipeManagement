using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal interface ICategoryRepository
{
    Task<Category> AddAsync(Category category, CancellationToken cancellationToken = default);

    Task<Category> UpdateAsync(Category existingCategory, Category updatedCategory, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Category> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);

    Task<ICollection<Category>> GetByIdsAsync(Guid userId, ICollection<Guid> ids, CancellationToken cancellationToken = default);

    Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> NameExistsAsync(string name, CancellationToken cancellationToken = default);
}
