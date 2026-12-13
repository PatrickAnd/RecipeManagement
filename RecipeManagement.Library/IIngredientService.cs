using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

public interface IIngredientService
{
    Task<IngredientDto> CreateAsync(Guid userId, CreateIngredientDto ingredient, CancellationToken cancellationToken = default);

    Task<IngredientDto?> GetByNameAsync(Guid userId, string name, CancellationToken cancellationToken = default);
}
