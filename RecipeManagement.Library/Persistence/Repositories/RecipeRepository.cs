using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class RecipeRepository(RecipeDbContext context) : IRecipeRepository
{
    public async Task<Recipe> AddAsync(Recipe recipe, CancellationToken token)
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

    public async Task<Recipe> GetByIdAsync(Guid id, CancellationToken token) =>
        await WithDetails()
            .FirstOrDefaultAsync(r => r.Id == id, token)
            ?? throw new NotFoundException($"Recipe '{id}' was not found.");

    public async Task<IReadOnlyList<Recipe>> GetAllAsync(Guid ownerId, CancellationToken token) =>
        await ReadOnlyWithDetails()
            .Where(r => r.User.Id == ownerId)
            .OrderBy(r => r.Name)
            .ToListAsync(token);

    public async Task<Recipe?> GetByNameAsync(string name, CancellationToken token) =>
        await WithDetails()
            .FirstOrDefaultAsync(r => r.Name == name, token);

    public async Task<IReadOnlyList<Recipe>> GetByCategoryAsync(Guid ownerId, Guid categoryId, CancellationToken token) =>
        await ReadOnlyWithDetails()
            .Where(r => r.User.Id == ownerId && r.Categories.Any(c => c.Id == categoryId))
            .OrderBy(r => r.Name)
            .ToListAsync(token);

    public async Task<IReadOnlyList<Recipe>> GetByIngredientAsync(Guid ownerId, Guid ingredientId, CancellationToken token) =>
        await ReadOnlyWithDetails()
            .Where(r => r.User.Id == ownerId && r.RecipeIngredients.Any(ri => ri.Ingredient.Id == ingredientId))
            .OrderBy(r => r.Name)
            .ToListAsync(token);

    public async Task DeleteAsync(Recipe recipe, CancellationToken token)
    {
        context.Recipes.Remove(recipe);
        await context.SaveChangesOrTranslateAsync(token);
    }

    public async Task SetFavoriteAsync(Recipe recipe, User user, bool isFavorite, CancellationToken token)
    {
        var favorite = await context.FavoriteRecipes
            .FirstOrDefaultAsync(f => f.User == user && f.Recipe == recipe, token);

        if (isFavorite)
        {
            if (favorite is null)
                context.FavoriteRecipes.Add(new RecipeFavorite(user, recipe));
        }
        else if (favorite is not null)
            context.FavoriteRecipes.Remove(favorite);

        await context.SaveChangesOrTranslateAsync(token);
    }

    public async Task<IReadOnlyList<Recipe>> GetFavoriteRecipesAsync(Guid userId, CancellationToken token) =>
        await ReadOnlyWithDetails()
            .Where(r => context.FavoriteRecipes.Any(f => f.UserId == userId && f.RecipeId == r.Id))
            .OrderBy(r => r.Name)
            .ToListAsync(token);

    private IQueryable<Recipe> WithDetails() =>
        context.Recipes
            .Include(r => r.User)
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.Categories)
                .ThenInclude(c => c.User);

    /// <summary>
    /// Für Listen, die nur in DTOs umgewandelt werden: Da danach nichts geändert wird, müssen die Entitäten nicht
    /// verfolgt werden.
    /// </summary>
    private IQueryable<Recipe> ReadOnlyWithDetails() => WithDetails().AsNoTracking();

    private static string NameConflictMessage(string name) => $"A recipe named '{name}' already exists.";
}
