using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;

namespace RecipeManagement.Library.Services;

internal class IngredientService(IIngredientRepository ingredientRepo, IUserRepository userRepo) : IIngredientService
{
    public async Task<IngredientDto> CreateAsync(Guid userId, IngredientDto dto, CancellationToken cancellationToken)
    {
        await userRepo.GetByIdAsync(userId, cancellationToken);

        var ingredient = Mapper.ToDomain(dto);
        var createdIngredient = await ingredientRepo.AddAsync(ingredient, cancellationToken);
        return Mapper.ToDto(createdIngredient);
    }
}