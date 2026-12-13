using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class CategoryRepository(RecipeDbContext context) : ICategoryRepository
{
    public async Task<Category> AddAsync(Category category, CancellationToken token = default)
    {
        if (await NameExistsAsync(category.Name, token: token))
            throw new NameConflictException($"A category named '{category.Name}' already exists.");

        context.Categories.Add(category);
        await context.SaveChangesAsync(token);
        return category;
    }

    public async Task<Category> UpdateAsync(Category existingCategory, Category updatedCategory, CancellationToken token = default)
    {
        if (await NameExistsAsync(updatedCategory.Name, existingCategory.Id, token))
            throw new NameConflictException($"A category named '{updatedCategory.Name}' already exists.");

        existingCategory.UpdateFrom(updatedCategory);
        await context.SaveChangesAsync(token);
        return existingCategory;
    }

    public async Task<Category> GetByIdAsync(Guid id, Guid userId, CancellationToken token = default) =>
        await context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.User.Id == userId, token)
            ?? throw new KeyNotFoundException($"Category '{id}' was not found for this user.");

    public async Task<ICollection<Category>> GetByIdsAsync(Guid userId, ICollection<Guid> ids, CancellationToken token = default) =>
        await context.Categories.Where(c => ids.Contains(c.Id) && c.User.Id == userId)
            .ToListAsync(token);

    public async Task<Category?> GetByNameAsync(string name, CancellationToken token = default) =>
        await context.Categories.Include(r => r.User).FirstOrDefaultAsync(c => c.Name == name, token);

    private async Task<bool> NameExistsAsync(string name, Guid? excludingId = null, CancellationToken token = default) =>
        await context.Categories.AnyAsync(c => c.Name == name && (!excludingId.HasValue || c.Id != excludingId.Value), token);

    public async Task DeleteAsync(Category category, CancellationToken token = default)
    {
        context.Categories.Remove(category);
        await context.SaveChangesAsync(token);
    }

    public async Task<bool> IsInUseAsync(Guid categoryId, CancellationToken token = default) =>
        await context.Recipes.AnyAsync(r => r.Categories.Any(c => c.Id == categoryId), token);
}
