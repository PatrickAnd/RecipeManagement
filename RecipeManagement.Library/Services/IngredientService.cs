using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;
using RecipeManagement.Library.Services.Validation;

namespace RecipeManagement.Library.Services;

internal class IngredientService(IIngredientRepository ingredientRepo, IUserRepository userRepo,
    IInputValidator<CreateIngredientDto> ingredientValidator) : IIngredientService
{
    /// <inheritdoc />
    public async Task<IngredientDto> CreateAsync(Guid userId, CreateIngredientDto ingredient, CancellationToken token = default)
    {
        var input = ingredientValidator.Normalize(ingredient);
        await userRepo.GetByIdAsync(userId, token);

        var newIngredient = Mapper.ToDomain(input);
        var createdIngredient = await ingredientRepo.AddAsync(newIngredient, token);
        return Mapper.ToDto(createdIngredient);
    }

    /// <inheritdoc />
    public async Task<IngredientDto?> GetByNameAsync(Guid userId, string name, CancellationToken token = default)
    {
        var ingredientName = TextRules.Lookup(name, nameof(name));
        await userRepo.GetByIdAsync(userId, token);
        var ingredient = await ingredientRepo.GetByNameAsync(ingredientName, token);
        return ingredient == null ? null : Mapper.ToDto(ingredient);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<IngredientDto>> GetAllAsync(Guid userId, CancellationToken token = default)
    {
        await userRepo.GetByIdAsync(userId, token);
        var ingredients = await ingredientRepo.GetAllAsync(token);
        return [.. ingredients.Select(Mapper.ToDto)];
    }
}
