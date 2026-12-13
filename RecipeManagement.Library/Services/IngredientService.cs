using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;

namespace RecipeManagement.Library.Services;

internal class IngredientService(IIngredientRepository ingredientRepo, IUserRepository userRepo) : IIngredientService
{
    /// <inheritdoc />
    public async Task<IngredientDto> CreateAsync(Guid userId, CreateIngredientDto dto, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Ingredient name cannot be blank.", nameof(dto));

        await userRepo.GetByIdAsync(userId, token);

        var ingredient = Mapper.ToDomain(dto);
        var createdIngredient = await ingredientRepo.AddAsync(ingredient, token);
        return Mapper.ToDto(createdIngredient);
    }

    /// <inheritdoc />
    public async Task<IngredientDto?> GetByNameAsync(Guid userId, string name, CancellationToken token)
    {
        await userRepo.GetByIdAsync(userId, token);
        var ingredient = await ingredientRepo.GetByNameAsync(name, token);
        return ingredient == null ? null : Mapper.ToDto(ingredient);
    }
}
