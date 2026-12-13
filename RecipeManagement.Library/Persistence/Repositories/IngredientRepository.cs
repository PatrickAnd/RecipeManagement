using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class IngredientRepository(RecipeDbContext context) : IIngredientRepository
{
    public async Task<Ingredient> AddAsync(Ingredient ingredient, CancellationToken cancellationToken = default)
    {
        if (await NameExistsAsync(ingredient.Name, cancellationToken))
            throw new NameConflictException($"An ingredient named '{ingredient.Name}' already exists.");

        context.Ingredients.Add(ingredient);
        await context.SaveChangesAsync(cancellationToken);
        return ingredient;
    }

    public async Task<Ingredient> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.Ingredients.FirstOrDefaultAsync(i => i.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException($"Ingredient '{id}' was not found.");

    public async Task<ICollection<Ingredient>> GetByIdsAsync(ICollection<Guid> ids, CancellationToken cancellationToken = default) =>
        await context.Ingredients.Where(i => ids.Contains(i.Id)).ToListAsync(cancellationToken);

    public async Task<Ingredient?> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
        await context.Ingredients.FirstOrDefaultAsync(i => i.Name == name, cancellationToken);

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ingredient = await GetByIdAsync(id, cancellationToken);
        context.Ingredients.Remove(ingredient);
        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<bool> NameExistsAsync(string name, CancellationToken cancellationToken = default) =>
        await context.Ingredients.AnyAsync(i => i.Name == name, cancellationToken);
}
