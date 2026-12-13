using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class RecipeRepository(RecipeDbContext context) : IRecipeRepository
{
    public async Task<Recipe> AddAsync(Recipe recipe, CancellationToken cancellationToken = default)
    {
        if (await NameExistsAsync(recipe.Name, recipe.Id, cancellationToken))
            throw new NameConflictException($"A recipe named '{recipe.Name}' already exists.");

        context.Recipes.Add(recipe);
        await context.SaveChangesAsync(cancellationToken);
        return recipe;
    }

    public async Task<Recipe> UpdateAsync(Recipe existingRecipe, Recipe updatedRecipe, CancellationToken cancellationToken)
    {
        if (await NameExistsAsync(updatedRecipe.Name, existingRecipe.Id, cancellationToken))
            throw new NameConflictException($"A recipe named '{updatedRecipe.Name}' already exists.");

        existingRecipe.UpdateFrom(updatedRecipe);
        await context.SaveChangesAsync(cancellationToken);
        return existingRecipe;
    }

    public async Task<Recipe> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default) =>
        await context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.Categories)
            .FirstOrDefaultAsync(r => r.Id == id && r.User.Id == userId, cancellationToken)
            ?? throw new KeyNotFoundException($"Recipe '{id}' was not found for this user.");

    public async Task<IReadOnlyList<Recipe>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.Categories)
            .Where(r => r.User.Id == userId)
            .ToListAsync(cancellationToken);

    public async Task<Recipe?> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
        await context.Recipes
            .Include(r => r.User)
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.Categories)
            .FirstOrDefaultAsync(r => r.Name == name, cancellationToken);

    public async Task DeleteAsync(Recipe recipe, CancellationToken cancellationToken = default)
    public async Task<IReadOnlyList<Recipe>> GetByCategoryAsync(Guid userId, string category, CancellationToken token = default) =>
        await context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.Categories)
            .Where(r => r.User.Id == userId && r.Categories.Any(c => c.Name == category))
            .ToListAsync(token);
    {
        context.Recipes.Remove(recipe);
        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<bool> NameExistsAsync(string name, Guid ownId, CancellationToken cancellationToken = default) =>
        await context.Recipes.AnyAsync(r => r.Name == name && r.Id != ownId, cancellationToken);
}
