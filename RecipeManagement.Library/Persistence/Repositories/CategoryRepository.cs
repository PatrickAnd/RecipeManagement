using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class CategoryRepository(RecipeDbContext context) : ICategoryRepository
{
    public async Task<Category> AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        if (await NameExistsAsync(category.Name, cancellationToken: cancellationToken))
            throw new InvalidOperationException($"A category named '{category.Name}' already exists.");

        context.Categories.Add(category);
        await context.SaveChangesAsync(cancellationToken);
        return category;
    }

    public async Task<Category> UpdateAsync(Category existingCategory, Category updatedCategory, CancellationToken cancellationToken = default)
    {
        if (await NameExistsAsync(updatedCategory.Name, existingCategory.Id, cancellationToken))
            throw new InvalidOperationException($"A category named '{updatedCategory.Name}' already exists.");

        existingCategory.UpdateFrom(updatedCategory);
        await context.SaveChangesAsync(cancellationToken);
        return existingCategory;
    }

    public async Task<Category> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default) =>
        await context.Categories.FirstAsync(c => c.Id == id && c.User.Id == userId, cancellationToken);

    public async Task<ICollection<Category>> GetByIdsAsync(Guid userId, ICollection<Guid> ids, CancellationToken cancellationToken = default) =>
        await context.Categories.Where(c => ids.Contains(c.Id) && c.User.Id == userId)
            .ToListAsync(cancellationToken);

    public async Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
        await context.Categories.Include(r => r.User).FirstOrDefaultAsync(c => c.Name == name, cancellationToken);

    private async Task<bool> NameExistsAsync(string name, Guid? excludingId = null, CancellationToken cancellationToken = default) =>
        await context.Categories.AnyAsync(c => c.Name == name && (!excludingId.HasValue || c.Id != excludingId.Value), cancellationToken);

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await context.Categories.FirstAsync(c => c.Id == id, cancellationToken);
        context.Categories.Remove(category);
        await context.SaveChangesAsync(cancellationToken);
    }
}
