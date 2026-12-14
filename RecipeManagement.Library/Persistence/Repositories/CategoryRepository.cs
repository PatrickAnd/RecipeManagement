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

    public async Task<Category> GetByIdAsync(Guid id, CancellationToken token = default) =>
        await context.Categories.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == id, token)
            ?? throw new NotFoundException($"Category '{id}' was not found.");

    public async Task<ICollection<Category>> GetByIdsAsync(ICollection<Guid> ids, CancellationToken token = default) =>
        await context.Categories.Where(c => ids.Contains(c.Id)).ToListAsync(token);

    public async Task<Category?> GetByNameAsync(string name, CancellationToken token = default) =>
        await context.Categories.Include(r => r.User).FirstOrDefaultAsync(c => c.Name == name, token);

    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken token = default) =>
        await context.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(token);

    public async Task<bool> ExistsAsync(Guid id, CancellationToken token = default) =>
        await context.Categories.AnyAsync(c => c.Id == id, token);

    /// <summary>
    /// Löscht die Kategorie, wenn kein Rezept sie verwendet. Die Prüfung vorab liefert im Normalfall eine verständliche
    /// Meldung, weil EF das Löschen sonst selbst ablehnt, sobald die Rezeptzuordnungen der Kategorie geladen sind. Der
    /// Fremdschlüssel fängt ein Rezept ab, das ein anderer Kontext zwischenzeitlich zuordnet.
    /// </summary>
    public async Task DeleteAsync(Category category, CancellationToken token = default)
    {
        if (await context.Recipes.AnyAsync(r => r.Categories.Any(c => c.Id == category.Id), token))
            throw new RuleViolationException(InUseMessage(category.Name));

        context.Categories.Remove(category);
        await context.SaveChangesOrTranslateAsync(token, inUseMessage: InUseMessage(category.Name));
    }

    private static string InUseMessage(string name) =>
        $"Category '{name}' is assigned to one or more recipes and cannot be deleted.";

    private static string NameConflictMessage(string name) => $"A category named '{name}' already exists.";
}
