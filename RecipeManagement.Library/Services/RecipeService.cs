using Microsoft.Extensions.Logging;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Logging;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;
using RecipeManagement.Library.Services.Validation;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Services;

internal class RecipeService(IRecipeRepository recipeRepo, IUserRepository userRepo,
    ICategoryRepository categoryRepo, IIngredientRepository ingredientRepo,
    IInputValidator<CreateRecipeDto> recipeValidator, ILogger<RecipeService> logger) : IRecipeService
{
    /// <inheritdoc />
    public async Task<RecipeDto> CreateAsync(AuthenticatedUser user, CreateRecipeDto recipe, CancellationToken token = default)
    {
        var input = recipeValidator.Normalize(recipe);
        var newRecipe = await BuildRecipeAsync(user, input, token: token);
        var createdRecipe = await recipeRepo.AddAsync(newRecipe, token);
        return Mapper.ToDto(createdRecipe);
    }

    /// <inheritdoc />
    public async Task<RecipeDto> UpdateAsync(AuthenticatedUser user, Guid recipeId, CreateRecipeDto recipe, CancellationToken token = default)
    {
        var input = recipeValidator.Normalize(recipe);
        var existingRecipe = await GetOwnRecipeAsync(user, recipeId, token);

        var updatedRecipe = await BuildRecipeAsync(user, input, recipeId, token);
        var savedRecipe = await recipeRepo.UpdateAsync(existingRecipe, updatedRecipe, token);
        return Mapper.ToDto(savedRecipe);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(AuthenticatedUser user, Guid recipeId, CancellationToken token = default)
    {
        var recipe = await GetOwnRecipeAsync(user, recipeId, token);
        await recipeRepo.DeleteAsync(recipe, token);
    }

    /// <inheritdoc />
    public async Task<RecipeDto> GetByIdAsync(AuthenticatedUser user, Guid recipeId, CancellationToken token = default)
    {
        await userRepo.GetRegisteredAsync(user, token);
        var recipe = await recipeRepo.GetByIdAsync(recipeId, token);

        return Mapper.ToDto(recipe);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetAllAsync(AuthenticatedUser user, Guid? ownerId = null, CancellationToken token = default)
    {
        var recipeOwnerId = await userRepo.ResolveOwnerIdAsync(user, ownerId, token);
        var recipes = await recipeRepo.GetAllAsync(recipeOwnerId, token);

        return [.. recipes.Select(Mapper.ToDto)];
    }

    /// <inheritdoc />
    public async Task<RecipeDto?> GetByNameAsync(AuthenticatedUser user, string name, CancellationToken token = default)
    {
        var recipeName = TextRules.Lookup(name, nameof(name));
        await userRepo.GetRegisteredAsync(user, token);
        var recipe = await recipeRepo.GetByNameAsync(recipeName, token);

        return recipe == null ? null : Mapper.ToDto(recipe);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetByCategoryAsync(AuthenticatedUser user, Guid categoryId, Guid? ownerId = null,
        CancellationToken token = default)
    {
        var recipeOwnerId = await userRepo.ResolveOwnerIdAsync(user, ownerId, token);
        if (!await categoryRepo.ExistsAsync(categoryId, token))
            throw new NotFoundException($"Category '{categoryId}' was not found.");

        var recipes = await recipeRepo.GetByCategoryAsync(recipeOwnerId, categoryId, token);
        return [.. recipes.Select(Mapper.ToDto)];
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetByIngredientAsync(AuthenticatedUser user, Guid ingredientId, Guid? ownerId = null,
        CancellationToken token = default)
    {
        var recipeOwnerId = await userRepo.ResolveOwnerIdAsync(user, ownerId, token);
        if (!await ingredientRepo.ExistsAsync(ingredientId, token))
            throw new NotFoundException($"Ingredient '{ingredientId}' was not found.");

        var recipes = await recipeRepo.GetByIngredientAsync(recipeOwnerId, ingredientId, token);
        return [.. recipes.Select(Mapper.ToDto)];
    }

    /// <inheritdoc />
    public async Task MarkFavoriteAsync(AuthenticatedUser user, Guid recipeId, CancellationToken token = default)
    {
        var account = await userRepo.GetRegisteredAsync(user, token);
        var recipe = await recipeRepo.GetByIdAsync(recipeId, token);
        await recipeRepo.SetFavoriteAsync(recipe, account, isFavorite: true, token);
    }

    /// <inheritdoc />
    public async Task UnmarkFavoriteAsync(AuthenticatedUser user, Guid recipeId, CancellationToken token = default)
    {
        var account = await userRepo.GetRegisteredAsync(user, token);
        var recipe = await recipeRepo.GetByIdAsync(recipeId, token);
        await recipeRepo.SetFavoriteAsync(recipe, account, isFavorite: false, token);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RecipeDto>> GetFavoriteRecipesAsync(AuthenticatedUser user, CancellationToken token = default)
    {
        await userRepo.GetRegisteredAsync(user, token);
        var recipes = await recipeRepo.GetFavoriteRecipesAsync(user.Id, token);
        return [.. recipes.Select(Mapper.ToDto)];
    }

    private async Task<Recipe> GetOwnRecipeAsync(AuthenticatedUser user, Guid recipeId, CancellationToken token)
    {
        await userRepo.GetRegisteredAsync(user, token);
        var recipe = await recipeRepo.GetByIdAsync(recipeId, token);
        if (recipe.User.Id != user.Id)
        {
            Log.RecipeAccessDenied(logger, user.Id, recipe.Id, recipe.User.Id);
            throw new AccessDeniedException(
                $"Recipe '{recipe.Name}' can only be changed or deleted by the user who created it.");
        }

        return recipe;
    }

    /// <summary>
    /// Lädt Konto, Kategorien und Zutaten und erstellt daraus das Rezept. Doppelte Kategorie-IDs werden
    /// zusammengeführt, daher der Vergleich mit den eindeutigen IDs; doppelte Zutaten hat der Validator bereits
    /// abgelehnt. Fehlende Kategorien oder Zutaten sind ein Eingabefehler (<see cref="ArgumentException"/>).
    /// </summary>
    private async Task<Recipe> BuildRecipeAsync(AuthenticatedUser user, CreateRecipeDto recipe, Guid? id = null,
        CancellationToken token = default)
    {
        var account = await userRepo.GetRegisteredAsync(user, token);
        var categories = await categoryRepo.GetByIdsAsync([.. recipe.Categories], token);
        if (categories.Count != recipe.Categories.Distinct().Count())
            throw new ArgumentException("One or more categories do not exist.", nameof(recipe));

        var ingredients = await ingredientRepo.GetByIdsAsync(
            [.. recipe.RecipeIngredients.Select(i => i.Ingredient)], token);
        if (ingredients.Count != recipe.RecipeIngredients.Count)
            throw new ArgumentException("One or more ingredients do not exist.", nameof(recipe));

        return Mapper.ToDomain(recipe, account, categories, ingredients, id);
    }
}
