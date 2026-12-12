using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

public interface IRecipeService
{
    Task<RecipeDto> CreateAsync(Guid userId, CreateRecipeDto recipe, CancellationToken cancellationToken = default);

    Task<RecipeDto> UpdateAsync(Guid userId, Guid id, CreateRecipeDto recipe, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);

    Task<RecipeDto> GetAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);

    Task<RecipeDto?> GetByNameAsync(Guid userId, string name, CancellationToken cancellationToken = default);
}
