using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class UserRepository(RecipeDbContext context) : IUserRepository
{
    public async Task<User> AddAsync(User user, CancellationToken token)
    {
        context.Users.Add(user);
        await context.SaveChangesOrTranslateAsync(token,
            nameConflictMessage: $"Username '{user.Username}' is already in use.");
        return user;
    }

    public async Task<User> GetByIdAsync(Guid id, CancellationToken token) =>
        await context.Users.FirstOrDefaultAsync(u => u.Id == id, token)
            ?? throw new NotFoundException($"User '{id}' was not found.");

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken token) =>
        await context.Users.FirstOrDefaultAsync(u => u.Username == username, token);

    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken token) =>
        await context.Users.AsNoTracking().OrderBy(u => u.Username).ToListAsync(token);

    public async Task UpdateAsync(User user, CancellationToken token) =>
        await context.SaveChangesOrTranslateAsync(token);

    /// <summary>
    /// Löscht das Konto mit seinen Rezepten und Kategorien. Die eigenen Rezepte werden zuerst gelöscht, weil ihre
    /// Kategoriezuordnungen sonst das Löschen der eigenen Kategorien blockieren (<c>RESTRICT</c>). Eine Transaktion
    /// verhindert ein halb gelöschtes Konto.
    /// </summary>
    public async Task DeleteAsync(User user, CancellationToken token)
    {
        if (await context.Recipes.AnyAsync(r => r.User.Id != user.Id && r.Categories.Any(c => c.User.Id == user.Id), token))
            throw new RuleViolationException(InUseMessage(user.Username));

        await using var transaction = await context.Database.BeginTransactionAsync(token);
        var recipes = await context.Recipes.Where(r => r.User.Id == user.Id).ToListAsync(token);
        context.Recipes.RemoveRange(recipes);
        await context.SaveChangesOrTranslateAsync(token);

        context.Users.Remove(user);
        await context.SaveChangesOrTranslateAsync(token, inUseMessage: InUseMessage(user.Username));
        await transaction.CommitAsync(token);
    }

    private static string InUseMessage(string username) =>
        $"User '{username}' created categories that other users' recipes use and cannot be deleted.";
}
