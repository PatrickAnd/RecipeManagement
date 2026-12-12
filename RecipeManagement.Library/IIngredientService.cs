using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

public interface IIngredientService
{
    Task<IngredientDto> CreateAsync(Guid userId, IngredientDto ingredient, CancellationToken cancellationToken = default);
}