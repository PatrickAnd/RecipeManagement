using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class CategoryRepository(RecipeDbContext context) : ICategoryRepository
{
    public async Task<Category> AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        if (await NameExistsAsync(category.Name, cancellationToken: cancellationToken))
            throw new NameConflictException($"A category named '{category.Name}' already exists.");

        context.Categories.Add(category);
        await context.SaveChangesAsync(cancellationToken);
        return category;
    }

    public async Task<Category> UpdateAsync(Category existingCategory, Category updatedCategory, CancellationToken cancellationToken = default)
    {
        if (await NameExistsAsync(updatedCategory.Name, existingCategory.Id, cancellationToken))
            throw new NameConflictException($"A category named '{updatedCategory.Name}' already exists.");

        existingCategory.UpdateFrom(updatedCategory);
        await context.SaveChangesAsync(cancellationToken);
        return existingCategory;
    }

    public async Task<Category> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default) =>
        await context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.User.Id == userId, cancellationToken)
            ?? throw new KeyNotFoundException($"Category '{id}' was not found for this user.");

    public async Task<ICollection<Category>> GetByIdsAsync(Guid userId, ICollection<Guid> ids, CancellationToken cancellationToken = default) =>
        await context.Categories.Where(c => ids.Contains(c.Id) && c.User.Id == userId)
            .ToListAsync(cancellationToken);

    public async Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
        await context.Categories.Include(r => r.User).FirstOrDefaultAsync(c => c.Name == name, cancellationToken);

    private async Task<bool> NameExistsAsync(string name, Guid? excludingId = null, CancellationToken cancellationToken = default) =>
        await context.Categories.AnyAsync(c => c.Name == name && (!excludingId.HasValue || c.Id != excludingId.Value), cancellationToken);

    public async Task DeleteAsync(Category category, CancellationToken cancellationToken = default)
    {
        context.Categories.Remove(category);
        await context.SaveChangesAsync(cancellationToken);
    }
}
