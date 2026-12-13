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
    public async Task<RecipeDto> CreateAsync(Guid userId, CreateRecipeDto dto, CancellationToken token = default)
    {
        var recipe = await BuildRecipeAsync(userId, dto, token: token);
        var createdRecipe = await recipeRepo.AddAsync(recipe, token);
        return Mapper.ToDto(createdRecipe);
    }

    /// <inheritdoc />
    public async Task<RecipeDto> UpdateAsync(Guid userId, Guid id, CreateRecipeDto recipe, CancellationToken token = default)
    {
        var existingRecipe = await recipeRepo.GetByIdAsync(id, userId, token);

        var updatedRecipe = await BuildRecipeAsync(userId, recipe, id, token);
        var savedRecipe = await recipeRepo.UpdateAsync(existingRecipe, updatedRecipe, token);
        return Mapper.ToDto(savedRecipe);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid userId, Guid id, CancellationToken token = default)
    {
        var recipe = await recipeRepo.GetByIdAsync(id, userId, token);
        await recipeRepo.DeleteAsync(recipe, token);
    }

    /// <inheritdoc />
    public async Task<RecipeDto> GetByIdAsync(Guid userId, Guid id, string? ownerUsername = null, CancellationToken token = default)
    {
        var recipeOwnerId = await GetUser(userId, ownerUsername, token);
        var recipe = await recipeRepo.GetByIdAsync(id, recipeOwnerId, token);

        return Mapper.ToDto(recipe);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetAllAsync(Guid userId, string? ownerUsername = null, CancellationToken token = default)
    {
        var recipeOwnerId = await GetUser(userId, ownerUsername, token);
        var recipes = await recipeRepo.GetAllAsync(recipeOwnerId, token);

        return [.. recipes.Select(Mapper.ToDto)];
    }

    /// <inheritdoc />
    public async Task<RecipeDto?> GetByNameAsync(Guid userId, string name, CancellationToken token = default)
    {
        var recipe = await recipeRepo.GetByNameAsync(name, token);

        if (recipe == null)
            return null;

        if (recipe.User.Id != userId)
            throw new AccessDeniedException("User does not have permission to view this recipe.");

        return Mapper.ToDto(recipe);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetByCategoryAsync(Guid userId, string categoryName, string? ownerUsername = null, CancellationToken token = default)
    {
        var recipeOwnerId = await GetUser(userId, ownerUsername, token);
        var category = await categoryRepo.GetByNameAsync(categoryName, token);
        if(category == null || category.User.Id != recipeOwnerId)
            throw new KeyNotFoundException($"Category '{categoryName}' was not found for this user.");

        var recipes = await recipeRepo.GetByCategoryAsync(recipeOwnerId, category, token);
        return [.. recipes.Select(Mapper.ToDto)];
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetByIngredientAsync(Guid userId, string ingredientName, string? ownerUsername = null, CancellationToken token = default)
    {
        var recipeOwnerId = await GetUser(userId, ownerUsername, token);
        var ingredient = await ingredientRepo.GetByNameAsync(ingredientName, token);
        if (ingredient == null)
            throw new KeyNotFoundException($"Ingredient '{ingredientName}' was not found for this user.");

        var recipes = await recipeRepo.GetByIngredientAsync(recipeOwnerId, ingredient, token);
        return [.. recipes.Select(Mapper.ToDto)];
    }

    public async Task FavoriteRecipe(Guid userId, string recipeName, CancellationToken token = default)
    {
        var user = await userRepo.GetByIdAsync(userId, token);
        var recipe = await recipeRepo.GetByNameAsync(recipeName, token);
        if (recipe == null)
            throw new KeyNotFoundException($"Recipe '{recipeName}' was not found.");

        await recipeRepo.ToggleFavorite(recipe, user, token);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetFavoriteRecipes(Guid userId, CancellationToken token = default)
    {
        var user = await userRepo.GetByIdAsync(userId, token);
        var recipes = await recipeRepo.GetFavoriteRecipesAsync(user, token);
        return [.. recipes.Select(Mapper.ToDto)];
    }

    private async Task<Guid> GetUser(Guid userId, string? otherUsername, CancellationToken token)
    {
        await userRepo.GetByIdAsync(userId, token);
        if (otherUsername != null)
        {
            var owner = await userRepo.GetByUsernameAsync(otherUsername, token);
            userId = owner.Id;
        }

        return userId;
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

        var user = await userRepo.GetByIdAsync(userId, token);
        var categories = await categoryRepo.GetByIdsAsync(userId, [.. dto.Categories], token);
        if (categories.Count != dto.Categories.Distinct().Count())
            throw new ArgumentException(
                "One or more categories do not exist or do not belong to this user.", nameof(dto));

        var ingredients = await ingredientRepo.GetByIdsAsync(
            [.. dto.RecipeIngredients.Select(i => i.Ingredient)], token);
        if (ingredients.Count != dto.RecipeIngredients.Select(i => i.Ingredient).Distinct().Count())
            throw new ArgumentException("One or more ingredients do not exist.", nameof(dto));

        return Mapper.ToDomain(dto, user, categories, ingredients, id);
    }
}
