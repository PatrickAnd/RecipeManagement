using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

public interface ICategoryService
{
    Task<CategoryDto> CreateAsync(Guid userId, CreateCategoryDto category, CancellationToken cancellationToken = default);

    Task<CategoryDto> UpdateAsync(Guid userId, Guid id, CreateCategoryDto category, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);

    Task<CategoryDto> GetAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);

    Task<CategoryDto?> GetByNameAsync(Guid userId, string name, CancellationToken cancellationToken = default);
}
