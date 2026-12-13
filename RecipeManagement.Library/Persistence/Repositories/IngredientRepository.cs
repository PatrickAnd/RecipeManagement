using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class IngredientRepository(RecipeDbContext context) : IIngredientRepository
{
    public async Task<Ingredient> AddAsync(Ingredient ingredient, CancellationToken token = default)
    {
        context.Ingredients.Add(ingredient);
        await context.SaveChangesOrTranslateAsync(token,
            nameConflictMessage: $"An ingredient named '{ingredient.Name}' already exists.");
        return ingredient;
    }

    public async Task<Ingredient> GetByIdAsync(Guid id, CancellationToken token = default) =>
        await context.Ingredients.FirstOrDefaultAsync(i => i.Id == id, token)
            ?? throw new NotFoundException($"Ingredient '{id}' was not found.");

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
}
