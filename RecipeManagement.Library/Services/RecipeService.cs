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
        var existingRecipe = await recipeRepo.GetByIdAsync(recipeId, userId, token);

        var updatedRecipe = await BuildRecipeAsync(userId, input, recipeId, token);
        var savedRecipe = await recipeRepo.UpdateAsync(existingRecipe, updatedRecipe, token);
        return Mapper.ToDto(savedRecipe);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid userId, Guid recipeId, CancellationToken token = default)
    {
        var recipe = await recipeRepo.GetByIdAsync(recipeId, userId, token);
        await recipeRepo.DeleteAsync(recipe, token);
    }

    /// <inheritdoc />
    public async Task<RecipeDto> GetByIdAsync(Guid userId, Guid recipeId, string? ownerUsername = null, CancellationToken token = default)
    {
        var recipeOwnerId = await GetUser(userId, ownerUsername, token);
        var recipe = await recipeRepo.GetByIdAsync(recipeId, recipeOwnerId, token);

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
        var recipeName = TextRules.Lookup(name, nameof(name));
        await userRepo.GetByIdAsync(userId, token);
        var recipe = await recipeRepo.GetByNameAsync(recipeName, token);

        return recipe == null ? null : Mapper.ToDto(recipe);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetByCategoryAsync(Guid userId, string categoryName, string? ownerUsername = null, CancellationToken token = default)
    {
        var name = TextRules.Lookup(categoryName, nameof(categoryName));
        var recipeOwnerId = await GetUser(userId, ownerUsername, token);
        var category = await categoryRepo.GetByNameAsync(name, token);
        if (category == null || category.User.Id != recipeOwnerId)
            throw new NotFoundException($"Category '{categoryName}' was not found for this user.");

        var recipes = await recipeRepo.GetByCategoryAsync(recipeOwnerId, category, token);
        return [.. recipes.Select(Mapper.ToDto)];
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetByIngredientAsync(Guid userId, string ingredientName, string? ownerUsername = null, CancellationToken token = default)
    {
        var name = TextRules.Lookup(ingredientName, nameof(ingredientName));
        var recipeOwnerId = await GetUser(userId, ownerUsername, token);
        var ingredient = await ingredientRepo.GetByNameAsync(name, token);
        if (ingredient == null)
            throw new NotFoundException($"Ingredient '{ingredientName}' was not found.");

        var recipes = await recipeRepo.GetByIngredientAsync(recipeOwnerId, ingredient, token);
        return [.. recipes.Select(Mapper.ToDto)];
    }

    /// <inheritdoc />
    public async Task FavoriteRecipeAsync(Guid userId, string recipe, CancellationToken token = default)
    {
        var recipeName = TextRules.Lookup(recipe, nameof(recipe));
        var user = await userRepo.GetByIdAsync(userId, token);
        var favorite = await recipeRepo.GetByNameAsync(recipeName, token);
        if (favorite == null)
            throw new NotFoundException($"Recipe '{recipeName}' was not found.");

        await recipeRepo.ToggleFavorite(favorite, user, token);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetFavoriteRecipesAsync(Guid userId, CancellationToken token = default)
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
            var owner = await userRepo.GetByUsernameAsync(otherUsername.Trim(), token);
            userId = owner.Id;
        }

        return userId;
    }

    private async Task<Recipe> BuildRecipeAsync(Guid userId, CreateRecipeDto recipe, Guid? id = null,
        CancellationToken token = default)
    {
        var user = await userRepo.GetByIdAsync(userId, token);
        var categories = await categoryRepo.GetByIdsAsync(userId, [.. recipe.Categories], token);
        if (categories.Count != recipe.Categories.Distinct().Count())
            throw new ArgumentException(
                "One or more categories do not exist or do not belong to this user.", nameof(recipe));

        var ingredients = await ingredientRepo.GetByIdsAsync(
            [.. recipe.RecipeIngredients.Select(i => i.Ingredient)], token);
        if (ingredients.Count != recipe.RecipeIngredients.Count)
            throw new ArgumentException("One or more ingredients do not exist.", nameof(recipe));

        return Mapper.ToDomain(recipe, user, categories, ingredients, id);
    }
}
