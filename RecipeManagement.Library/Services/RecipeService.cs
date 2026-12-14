using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;
using RecipeManagement.Library.Services.Validation;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Services;

internal class RecipeService(IRecipeRepository recipeRepo, IUserRepository userRepo,
    ICategoryRepository categoryRepo, IIngredientRepository ingredientRepo,
    IInputValidator<CreateRecipeDto> recipeValidator) : IRecipeService
{
    /// <inheritdoc />
    public async Task<RecipeDto> CreateAsync(Guid userId, CreateRecipeDto recipe, CancellationToken token = default)
    {
        var input = recipeValidator.Normalize(recipe);
        var newRecipe = await BuildRecipeAsync(userId, input, token: token);
        var createdRecipe = await recipeRepo.AddAsync(newRecipe, token);
        return Mapper.ToDto(createdRecipe);
    }

    /// <inheritdoc />
    public async Task<RecipeDto> UpdateAsync(Guid userId, Guid recipeId, CreateRecipeDto recipe, CancellationToken token = default)
    {
        var input = recipeValidator.Normalize(recipe);
        var existingRecipe = await GetOwnRecipeAsync(userId, recipeId, token);

        var updatedRecipe = await BuildRecipeAsync(userId, input, recipeId, token);
        var savedRecipe = await recipeRepo.UpdateAsync(existingRecipe, updatedRecipe, token);
        return Mapper.ToDto(savedRecipe);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid userId, Guid recipeId, CancellationToken token = default)
    {
        var recipe = await GetOwnRecipeAsync(userId, recipeId, token);
        await recipeRepo.DeleteAsync(recipe, token);
    }

    /// <inheritdoc />
    public async Task<RecipeDto> GetByIdAsync(Guid userId, Guid recipeId, CancellationToken token = default)
    {
        await userRepo.GetByIdAsync(userId, token);
        var recipe = await recipeRepo.GetByIdAsync(recipeId, token);

        return Mapper.ToDto(recipe);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetAllAsync(Guid userId, Guid? ownerId = null, CancellationToken token = default)
    {
        var recipeOwnerId = await userRepo.ResolveOwnerIdAsync(userId, ownerId, token);
        var recipes = await recipeRepo.GetAllAsync(recipeOwnerId, token);

        return [.. recipes.Select(Mapper.ToDto)];
    }

    /// <inheritdoc />
    public async Task<RecipeDto?> GetByNameAsync(Guid userId, string name, CancellationToken token = default)
    {
        var recipeName = TextRules.Lookup(name, nameof(name));
        await userRepo.GetByIdAsync(userId, token);
        var recipe = await recipeRepo.GetByNameAsync(recipeName, token);

        return recipe == null ? null : Mapper.ToDto(recipe);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetByCategoryAsync(Guid userId, Guid categoryId, Guid? ownerId = null,
        CancellationToken token = default)
    {
        var recipeOwnerId = await userRepo.ResolveOwnerIdAsync(userId, ownerId, token);
        if (!await categoryRepo.ExistsAsync(categoryId, token))
            throw new NotFoundException($"Category '{categoryId}' was not found.");

        var recipes = await recipeRepo.GetByCategoryAsync(recipeOwnerId, categoryId, token);
        return [.. recipes.Select(Mapper.ToDto)];
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetByIngredientAsync(Guid userId, Guid ingredientId, Guid? ownerId = null,
        CancellationToken token = default)
    {
        var recipeOwnerId = await userRepo.ResolveOwnerIdAsync(userId, ownerId, token);
        if (!await ingredientRepo.ExistsAsync(ingredientId, token))
            throw new NotFoundException($"Ingredient '{ingredientId}' was not found.");

        var recipes = await recipeRepo.GetByIngredientAsync(recipeOwnerId, ingredientId, token);
        return [.. recipes.Select(Mapper.ToDto)];
    }

    /// <inheritdoc />
    public async Task<bool> ToggleFavoriteAsync(Guid userId, Guid recipeId, CancellationToken token = default)
    {
        var user = await userRepo.GetByIdAsync(userId, token);
        var recipe = await recipeRepo.GetByIdAsync(recipeId, token);
        return await recipeRepo.ToggleFavoriteAsync(recipe, user, token);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetFavoriteRecipesAsync(Guid userId, CancellationToken token = default)
    {
        await userRepo.GetByIdAsync(userId, token);
        var recipes = await recipeRepo.GetFavoriteRecipesAsync(userId, token);
        return [.. recipes.Select(Mapper.ToDto)];
    }

    private async Task<Recipe> GetOwnRecipeAsync(Guid userId, Guid recipeId, CancellationToken token)
    {
        await userRepo.GetByIdAsync(userId, token);
        var recipe = await recipeRepo.GetByIdAsync(recipeId, token);
        if (recipe.User.Id != userId)
            throw new AccessDeniedException(
                $"Recipe '{recipe.Name}' can only be changed or deleted by the user who created it.");

        return recipe;
    }

    private async Task<Recipe> BuildRecipeAsync(Guid userId, CreateRecipeDto recipe, Guid? id = null,
        CancellationToken token = default)
    {
        var user = await userRepo.GetByIdAsync(userId, token);
        var categories = await categoryRepo.GetByIdsAsync([.. recipe.Categories], token);
        if (categories.Count != recipe.Categories.Distinct().Count())
            throw new ArgumentException("One or more categories do not exist.", nameof(recipe));

        var ingredients = await ingredientRepo.GetByIdsAsync(
            [.. recipe.RecipeIngredients.Select(i => i.Ingredient)], token);
        if (ingredients.Count != recipe.RecipeIngredients.Count)
            throw new ArgumentException("One or more ingredients do not exist.", nameof(recipe));

        return Mapper.ToDomain(recipe, user, categories, ingredients, id);
    }
}
