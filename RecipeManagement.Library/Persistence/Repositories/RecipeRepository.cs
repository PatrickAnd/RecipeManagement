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

    public async Task<Recipe> GetByIdAsync(Guid id, Guid userId, CancellationToken token = default) =>
        await context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.Categories)
            .FirstOrDefaultAsync(r => r.Id == id && r.User.Id == userId, token)
            ?? throw new NotFoundException($"Recipe '{id}' was not found for this user.");

    public async Task<IReadOnlyList<Recipe>> GetAllAsync(Guid userId, CancellationToken token = default) =>
        await context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.Categories)
            .Where(r => r.User.Id == userId)
            .ToListAsync(token);

    public async Task<Recipe?> GetByNameAsync(string name, CancellationToken token = default) =>
        await context.Recipes
            .Include(r => r.User)
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.Categories)
            .FirstOrDefaultAsync(r => r.Name == name, token);

    public async Task<IReadOnlyList<Recipe>> GetByCategoryAsync(Guid userId, Category category, CancellationToken token = default) =>
        await context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.Categories)
            .Where(r => r.User.Id == userId && r.Categories.Contains(category))
            .ToListAsync(token);

    public async Task<IReadOnlyList<Recipe>> GetByIngredientAsync(Guid userId, Ingredient ingredient, CancellationToken token = default) =>
        await context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.Categories)
            .Where(r => r.User.Id == userId && r.RecipeIngredients.Any(ri => ri.Ingredient == ingredient))
            .ToListAsync(token);

    public async Task DeleteAsync(Recipe recipe, CancellationToken token = default)
    {
        context.Recipes.Remove(recipe);
        await context.SaveChangesAsync(token);
    }

    public async Task ToggleFavorite(Recipe recipe, User user, CancellationToken token = default)
    {
        var favorite = await context.FavoriteRecipes
            .FirstOrDefaultAsync(f => f.User == user && f.Recipe == recipe, token);

        if (favorite == null)
        {
            var newFavorite = new RecipeFavorite(user, recipe);
            context.FavoriteRecipes.Add(newFavorite);
        }
        else
            context.FavoriteRecipes.Remove(favorite);

        await context.SaveChangesAsync(token);
    }

    public async Task<IReadOnlyList<Recipe>> GetFavoriteRecipesAsync(User user, CancellationToken token = default) =>
        await context.FavoriteRecipes
            .Include(f => f.Recipe)
                .ThenInclude(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
            .Include(f => f.Recipe)
                .ThenInclude(r => r.Categories)
            .Where(f => f.User == user)
            .Select(f => f.Recipe)
            .ToListAsync(token);

    private static string NameConflictMessage(string name) => $"A recipe named '{name}' already exists.";
}
