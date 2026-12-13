using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class IngredientRepository(RecipeDbContext context) : IIngredientRepository
{
    public async Task<Ingredient> AddAsync(Ingredient ingredient, CancellationToken token = default)
    {
        if (await NameExistsAsync(ingredient.Name, token))
            throw new NameConflictException($"An ingredient named '{ingredient.Name}' already exists.");

        context.Ingredients.Add(ingredient);
        await context.SaveChangesAsync(token);
        return ingredient;
    }

    public async Task<Ingredient> GetByIdAsync(Guid id, CancellationToken token = default) =>
        await context.Ingredients.FirstOrDefaultAsync(i => i.Id == id, token)
            ?? throw new KeyNotFoundException($"Ingredient '{id}' was not found.");

    public async Task<ICollection<Ingredient>> GetByIdsAsync(ICollection<Guid> ids, CancellationToken token = default) =>
        await context.Ingredients.Where(i => ids.Contains(i.Id)).ToListAsync(token);

    public async Task<Ingredient?> GetByNameAsync(string name, CancellationToken token = default) =>
        await context.Ingredients.FirstOrDefaultAsync(i => i.Name == name, token);

    public async Task DeleteAsync(Guid id, CancellationToken token = default)
    {
        var ingredient = await GetByIdAsync(id, token);
        context.Ingredients.Remove(ingredient);
        await context.SaveChangesAsync(token);
    }

    private async Task<bool> NameExistsAsync(string name, CancellationToken token = default) =>
        await context.Ingredients.AnyAsync(i => i.Name == name, token);
}
