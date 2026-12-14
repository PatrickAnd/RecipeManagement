using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class IngredientRepository(RecipeDbContext context) : IIngredientRepository
{
    public async Task<Ingredient> AddAsync(Ingredient ingredient, CancellationToken token)
    {
        context.Ingredients.Add(ingredient);
        await context.SaveChangesOrTranslateAsync(token,
            nameConflictMessage: $"An ingredient named '{ingredient.Name}' already exists.");
        return ingredient;
    }

    public async Task<IReadOnlyList<Ingredient>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken token) =>
        await context.Ingredients.Where(i => ids.Contains(i.Id)).ToListAsync(token);

    public async Task<Ingredient?> GetByNameAsync(string name, CancellationToken token) =>
        await context.Ingredients.FirstOrDefaultAsync(i => i.Name == name, token);

    public async Task<IReadOnlyList<Ingredient>> GetAllAsync(CancellationToken token) =>
        await context.Ingredients.AsNoTracking().OrderBy(i => i.Name).ToListAsync(token);

    public async Task<bool> ExistsAsync(Guid id, CancellationToken token) =>
        await context.Ingredients.AnyAsync(i => i.Id == id, token);
}
