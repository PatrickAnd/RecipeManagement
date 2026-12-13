using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class RecipeRepository(RecipeDbContext context) : IRecipeRepository
{
    public async Task<Recipe> AddAsync(Recipe recipe, CancellationToken token = default)
    {
        if (await NameExistsAsync(recipe.Name, recipe.Id, token))
            throw new NameConflictException($"A recipe named '{recipe.Name}' already exists.");

        context.Recipes.Add(recipe);
        await context.SaveChangesAsync(token);
        return recipe;
    }

    public async Task<Recipe> UpdateAsync(Recipe existingRecipe, Recipe updatedRecipe, CancellationToken token)
    {
        if (await NameExistsAsync(updatedRecipe.Name, existingRecipe.Id, token))
            throw new NameConflictException($"A recipe named '{updatedRecipe.Name}' already exists.");

        existingRecipe.UpdateFrom(updatedRecipe);
        await context.SaveChangesAsync(token);
        return existingRecipe;
    }

    public async Task<Recipe> GetByIdAsync(Guid id, Guid userId, CancellationToken token = default) =>
        await context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.Categories)
            .FirstOrDefaultAsync(r => r.Id == id && r.User.Id == userId, token)
            ?? throw new KeyNotFoundException($"Recipe '{id}' was not found for this user.");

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

    public async Task<IEnumerable<Recipe>> GetFavoriteRecipesAsync(User user, CancellationToken token = default) =>
        await context.FavoriteRecipes
            .Include(f => f.Recipe)
                .ThenInclude(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
            .Include(f => f.Recipe)
                .ThenInclude(r => r.Categories)
            .Where(f => f.User == user)
            .Select(f => f.Recipe)
            .ToListAsync(token);

    private async Task<bool> NameExistsAsync(string name, Guid ownId, CancellationToken token = default) =>
        await context.Recipes.AnyAsync(r => r.Name == name && r.Id != ownId, token);
}
