using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class RecipeRepository(RecipeDbContext context) : IRecipeRepository
{
    public async Task<Recipe> AddAsync(Recipe recipe, CancellationToken cancellationToken = default)
    {
        context.Recipes.Add(recipe);
        await context.SaveChangesAsync(cancellationToken);
        return recipe;
    }

    public async Task<Recipe> UpdateAsync(Recipe existingRecipe, Recipe updatedRecipe, CancellationToken cancellationToken)
    {
        existingRecipe.UpdateFrom(updatedRecipe);
        await context.SaveChangesAsync(cancellationToken);
        return existingRecipe;
    }

    public async Task<Recipe> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default) =>
        await context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.Categories)
            .FirstAsync(r => r.Id == id && r.User.Id == userId, cancellationToken);

    public async Task<Recipe?> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
        await context.Recipes
            .Include(r => r.User)
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.Categories)
            .FirstOrDefaultAsync(r => r.Name == name, cancellationToken);

    public async Task<bool> NameExistsAsync(string name, CancellationToken cancellationToken = default) =>
        await context.Recipes.AnyAsync(r => r.Name == name, cancellationToken);

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var recipe = await context.Recipes.FirstAsync(r => r.Id == id, cancellationToken);
        context.Recipes.Remove(recipe);
        await context.SaveChangesAsync(cancellationToken);
    }
}
