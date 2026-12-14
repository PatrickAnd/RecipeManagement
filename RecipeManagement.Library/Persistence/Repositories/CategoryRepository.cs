using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class CategoryRepository(RecipeDbContext context) : ICategoryRepository
{
    public async Task<Category> AddAsync(Category category, CancellationToken token = default)
    {
        context.Categories.Add(category);
        await context.SaveChangesOrTranslateAsync(token, nameConflictMessage: NameConflictMessage(category.Name));
        return category;
    }

    public async Task<Category> UpdateAsync(Category existingCategory, Category updatedCategory, CancellationToken token = default)
    {
        existingCategory.UpdateFrom(updatedCategory);
        await context.SaveChangesOrTranslateAsync(token, nameConflictMessage: NameConflictMessage(updatedCategory.Name));
        return existingCategory;
    }

    public async Task<Category> GetByIdAsync(Guid id, Guid userId, CancellationToken token = default) =>
        await context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.User.Id == userId, token)
            ?? throw new NotFoundException($"Category '{id}' was not found for this user.");

    public async Task<ICollection<Category>> GetByIdsAsync(Guid userId, ICollection<Guid> ids, CancellationToken token = default) =>
        await context.Categories.Where(c => ids.Contains(c.Id) && c.User.Id == userId)
            .ToListAsync(token);

    public async Task<Category?> GetByNameAsync(string name, CancellationToken token = default) =>
        await context.Categories.Include(r => r.User).FirstOrDefaultAsync(c => c.Name == name, token);

    public async Task<IReadOnlyList<Category>> GetAllAsync(Guid ownerId, CancellationToken token = default) =>
        await context.Categories.AsNoTracking()
            .Where(c => c.User.Id == ownerId)
            .OrderBy(c => c.Name)
            .ToListAsync(token);

    public async Task<bool> ExistsAsync(Guid id, CancellationToken token = default) =>
        await context.Categories.AnyAsync(c => c.Id == id, token);

    public async Task DeleteAsync(Category category, CancellationToken token = default)
    {
        // The check gives the normal case a clear error, because EF rejects the delete itself when the category's
        // recipe links are already tracked. The foreign key catches a recipe that another context assigns meanwhile.
        if (await context.Recipes.AnyAsync(r => r.Categories.Any(c => c.Id == category.Id), token))
            throw new RuleViolationException(InUseMessage(category.Name));

        context.Categories.Remove(category);
        await context.SaveChangesOrTranslateAsync(token, inUseMessage: InUseMessage(category.Name));
    }

    private static string InUseMessage(string name) =>
        $"Category '{name}' is assigned to one or more recipes and cannot be deleted.";

    private static string NameConflictMessage(string name) => $"A category named '{name}' already exists.";
}
