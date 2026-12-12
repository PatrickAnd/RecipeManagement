using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class CategoryRepository(RecipeDbContext context) : ICategoryRepository
{
    public async Task<Category> AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        context.Categories.Add(category);
        await context.SaveChangesAsync(cancellationToken);
        return category;
    }

    public async Task<Category> UpdateAsync(Category existingCategory, Category updatedCategory, CancellationToken cancellationToken = default)
    {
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

    public async Task<bool> NameExistsAsync(string name, CancellationToken cancellationToken = default) =>
        await context.Categories.AnyAsync(c => c.Name == name, cancellationToken);

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await context.Categories.FirstAsync(c => c.Id == id, cancellationToken);
        context.Categories.Remove(category);
        await context.SaveChangesAsync(cancellationToken);
    }
}
