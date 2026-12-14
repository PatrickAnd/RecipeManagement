using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class RecipeRepository(RecipeDbContext context) : IRecipeRepository
{
    public async Task<Recipe> AddAsync(Recipe recipe, CancellationToken token = default)
    {
        context.Recipes.Add(recipe);
        await context.SaveChangesOrTranslateAsync(token, nameConflictMessage: NameConflictMessage(recipe.Name));
        return recipe;
    }

    public async Task<Recipe> UpdateAsync(Recipe existingRecipe, Recipe updatedRecipe, CancellationToken token)
    {
        existingRecipe.UpdateFrom(updatedRecipe);
        await context.SaveChangesOrTranslateAsync(token, nameConflictMessage: NameConflictMessage(updatedRecipe.Name));
        return existingRecipe;
    }

    public async Task<Recipe> GetByIdAsync(Guid id, CancellationToken token = default) =>
        await WithDetails()
            .FirstOrDefaultAsync(r => r.Id == id, token)
            ?? throw new NotFoundException($"Recipe '{id}' was not found.");

    public async Task<Recipe> GetByIdAsync(Guid id, Guid userId, CancellationToken token = default) =>
        await WithDetails()
            .FirstOrDefaultAsync(r => r.Id == id && r.User.Id == userId, token)
            ?? throw new NotFoundException($"Recipe '{id}' was not found for this user.");

    public async Task<IReadOnlyList<Recipe>> GetAllAsync(Guid userId, CancellationToken token = default) =>
        await ReadOnlyWithDetails()
            .Where(r => r.User.Id == userId)
            .OrderBy(r => r.Name)
            .ToListAsync(token);

    public async Task<Recipe?> GetByNameAsync(string name, CancellationToken token = default) =>
        await WithDetails()
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Name == name, token);

    public async Task<IReadOnlyList<Recipe>> GetByCategoryAsync(Guid ownerId, Guid categoryId, CancellationToken token = default) =>
        await ReadOnlyWithDetails()
            .Where(r => r.User.Id == ownerId && r.Categories.Any(c => c.Id == categoryId))
            .OrderBy(r => r.Name)
            .ToListAsync(token);

    public async Task<IReadOnlyList<Recipe>> GetByIngredientAsync(Guid ownerId, Guid ingredientId, CancellationToken token = default) =>
        await ReadOnlyWithDetails()
            .Where(r => r.User.Id == ownerId && r.RecipeIngredients.Any(ri => ri.Ingredient.Id == ingredientId))
            .OrderBy(r => r.Name)
            .ToListAsync(token);

    public async Task DeleteAsync(Recipe recipe, CancellationToken token = default)
    {
        context.Recipes.Remove(recipe);
        await context.SaveChangesAsync(token);
    }

    public async Task<bool> ToggleFavoriteAsync(Recipe recipe, User user, CancellationToken token = default)
    {
        var favorite = await context.FavoriteRecipes
            .FirstOrDefaultAsync(f => f.User == user && f.Recipe == recipe, token);

        if (favorite == null)
            context.FavoriteRecipes.Add(new RecipeFavorite(user, recipe));
        else
            context.FavoriteRecipes.Remove(favorite);

        await context.SaveChangesAsync(token);
        return favorite == null;
    }

    public async Task<IReadOnlyList<Recipe>> GetFavoriteRecipesAsync(User user, CancellationToken token = default) =>
        await ReadOnlyWithDetails()
            .Where(r => context.FavoriteRecipes.Any(f => f.UserId == user.Id && f.RecipeId == r.Id))
            .OrderBy(r => r.Name)
            .ToListAsync(token);

    private IQueryable<Recipe> WithDetails() =>
        context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.Categories);

    /// <summary>
    /// Für Listen, die nur in DTOs umgewandelt werden: Da danach nichts geändert wird, müssen die Entitäten nicht
    /// verfolgt werden.
    /// </summary>
    private IQueryable<Recipe> ReadOnlyWithDetails() => WithDetails().AsNoTracking();

    private static string NameConflictMessage(string name) => $"A recipe named '{name}' already exists.";
}
