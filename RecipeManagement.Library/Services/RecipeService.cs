using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;

namespace RecipeManagement.Library.Services;

internal class RecipeService(IRecipeRepository recipeRepo, IUserRepository userRepo,
    ICategoryRepository categoryRepo, IIngredientRepository ingredientRepo) : IRecipeService
{
    public async Task<RecipeDto> CreateAsync(Guid userId, CreateRecipeDto dto, CancellationToken cancellationToken = default)
    {
        var recipe = await BuildRecipeAsync(userId, dto, cancellationToken: cancellationToken);
        var createdRecipe = await recipeRepo.AddAsync(recipe, cancellationToken);
        return Mapper.ToDto(createdRecipe);
    }

    public async Task<RecipeDto> UpdateAsync(Guid userId, Guid id, CreateRecipeDto recipe, CancellationToken cancellationToken = default)
    {
        var existingRecipe = await recipeRepo.GetByIdAsync(id, userId, cancellationToken);

        var updatedRecipe = await BuildRecipeAsync(userId, recipe, id, cancellationToken);
        var savedRecipe = await recipeRepo.UpdateAsync(existingRecipe, updatedRecipe, cancellationToken);
        return Mapper.ToDto(savedRecipe);
    }

    public async Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var recipe = await recipeRepo.GetByIdAsync(id, userId, cancellationToken);

        await recipeRepo.DeleteAsync(id, cancellationToken);
    }

    public async Task<RecipeDto> GetAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var recipe = await recipeRepo.GetByIdAsync(id, userId, cancellationToken);

        return Mapper.ToDto(recipe);
    }

    public async Task<RecipeDto?> GetByNameAsync(Guid userId, string name, CancellationToken cancellationToken = default)
    {
        var recipe = await recipeRepo.GetByNameAsync(name, cancellationToken);

        if (recipe == null)
            return null;

        if (recipe.User.Id != userId)
            throw new InvalidOperationException("User does not have permission to view this recipe.");

        return Mapper.ToDto(recipe);
    }

    private async Task<Recipe> BuildRecipeAsync(Guid userId, CreateRecipeDto dto, Guid? id = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new InvalidOperationException("Recipe name cannot be blank.");

        if (dto.PreparationSteps.Count == 0)
            throw new InvalidOperationException("Recipe must have at least one preparation step.");

        if (dto.RecipeIngredients.Count == 0)
            throw new InvalidOperationException("Recipe must have at least one ingredient.");

        if (dto.Categories.Count == 0)
            throw new InvalidOperationException("Recipe must have at least one category.");

        var user = await userRepo.GetByIdAsync(userId, cancellationToken);
        var categories = await categoryRepo.GetByIdsAsync(userId, [.. dto.Categories], cancellationToken);
        if (categories.Count != dto.Categories.Distinct().Count())
            throw new InvalidOperationException("One or more categories do not exist.");

        var ingredients = await ingredientRepo.GetByIdsAsync([.. dto.RecipeIngredients.Select(i => i.Ingredient)], cancellationToken);
        if (ingredients.Count != dto.RecipeIngredients.Select(i => i.Ingredient).Distinct().Count())
            throw new InvalidOperationException("One or more ingredients do not exist.");

        return Mapper.ToDomain(dto, user, categories, ingredients, id);
    }
}
