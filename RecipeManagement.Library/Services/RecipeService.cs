using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;

namespace RecipeManagement.Library.Services;

internal class RecipeService(IRecipeRepository recipeRepo, IUserRepository userRepo,
    ICategoryRepository categoryRepo, IIngredientRepository ingredientRepo) : IRecipeService
{
    /// <inheritdoc />
    public async Task<RecipeDto> CreateAsync(Guid userId, CreateRecipeDto dto, CancellationToken cancellationToken = default)
    {
        var recipe = await BuildRecipeAsync(userId, dto, cancellationToken: cancellationToken);
        var createdRecipe = await recipeRepo.AddAsync(recipe, cancellationToken);
        return Mapper.ToDto(createdRecipe);
    }

    /// <inheritdoc />
    public async Task<RecipeDto> UpdateAsync(Guid userId, Guid id, CreateRecipeDto recipe, CancellationToken cancellationToken = default)
    {
        var existingRecipe = await recipeRepo.GetByIdAsync(id, userId, cancellationToken);

        var updatedRecipe = await BuildRecipeAsync(userId, recipe, id, cancellationToken);
        var savedRecipe = await recipeRepo.UpdateAsync(existingRecipe, updatedRecipe, cancellationToken);
        return Mapper.ToDto(savedRecipe);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var recipe = await recipeRepo.GetByIdAsync(id, userId, cancellationToken);
        await recipeRepo.DeleteAsync(recipe, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<RecipeDto> GetByIdAsync(Guid userId, Guid id, string? ownerUsername = null, CancellationToken cancellationToken = default)
    {
        await userRepo.GetByIdAsync(userId, cancellationToken);
        var recipeOwnerId = userId;
        if (ownerUsername != null)
        {
            var owner = await userRepo.GetByUsernameAsync(ownerUsername, cancellationToken);
            recipeOwnerId = owner.Id;
        }

        var recipe = await recipeRepo.GetByIdAsync(id, recipeOwnerId, cancellationToken);

        return Mapper.ToDto(recipe);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetAllAsync(Guid userId, string? ownerUsername = null, CancellationToken cancellationToken = default)
    {
        await userRepo.GetByIdAsync(userId, cancellationToken);
        var recipeOwnerId = userId;
        if (ownerUsername != null)
        {
            var owner = await userRepo.GetByUsernameAsync(ownerUsername, cancellationToken);
            recipeOwnerId = owner.Id;
        }

        var recipes = await recipeRepo.GetAllAsync(recipeOwnerId, cancellationToken);

        return [.. recipes.Select(Mapper.ToDto)];
    }

    /// <inheritdoc />
    public async Task<RecipeDto?> GetByNameAsync(Guid userId, string name, CancellationToken cancellationToken = default)
    {
        var recipe = await recipeRepo.GetByNameAsync(name, cancellationToken);

        if (recipe == null)
            return null;

        if (recipe.User.Id != userId)
            throw new AccessDeniedException("User does not have permission to view this recipe.");

        return Mapper.ToDto(recipe);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetByCategoryAsync(Guid userId, string category, string? ownerUsername = null, CancellationToken token = default)
    {
        var recipeOwnerId = await GetUser(userId, ownerUsername, token);
        var recipes = await recipeRepo.GetByCategoryAsync(recipeOwnerId, category, token);
        return [.. recipes.Select(Mapper.ToDto)];
    }

    private async Task<Guid> GetUser(Guid userId, string? ownerUsername, CancellationToken token)
    {
        await userRepo.GetByIdAsync(userId, token);
        var recipeOwnerId = userId;
        if (ownerUsername != null)
        {
            var owner = await userRepo.GetByUsernameAsync(ownerUsername, token);
            recipeOwnerId = owner.Id;
        }

        return recipeOwnerId;
    }

    private async Task<Recipe> BuildRecipeAsync(Guid userId, CreateRecipeDto dto, Guid? id = null,
        CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Recipe name cannot be blank.", nameof(dto));

        if (dto.PreparationSteps.Count == 0)
            throw new ArgumentException("Recipe must have at least one preparation step.", nameof(dto));

        if (dto.RecipeIngredients.Count == 0)
            throw new ArgumentException("Recipe must have at least one ingredient.", nameof(dto));

        if (dto.Categories.Count == 0)
            throw new ArgumentException("Recipe must have at least one category.", nameof(dto));

        var user = await userRepo.GetByIdAsync(userId, cancellationToken);
        var categories = await categoryRepo.GetByIdsAsync(userId, [.. dto.Categories], cancellationToken);
        if (categories.Count != dto.Categories.Distinct().Count())
            throw new ArgumentException(
                "One or more categories do not exist or do not belong to this user.", nameof(dto));

        var ingredients = await ingredientRepo.GetByIdsAsync(
            [.. dto.RecipeIngredients.Select(i => i.Ingredient)], cancellationToken);
        if (ingredients.Count != dto.RecipeIngredients.Select(i => i.Ingredient).Distinct().Count())
            throw new ArgumentException("One or more ingredients do not exist.", nameof(dto));

        return Mapper.ToDomain(dto, user, categories, ingredients, id);
    }
}
