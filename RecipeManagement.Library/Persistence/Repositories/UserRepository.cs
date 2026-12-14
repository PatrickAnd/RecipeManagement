using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class UserRepository(RecipeDbContext context) : IUserRepository
{
    public async Task<User> AddAsync(User user, CancellationToken token = default)
    {
        context.Users.Add(user);
        await context.SaveChangesOrTranslateAsync(token,
            nameConflictMessage: $"Username '{user.Username}' is already in use.");
        return user;
    }

    public async Task<User> GetByIdAsync(Guid id, CancellationToken token = default) =>
        await context.Users.FirstOrDefaultAsync(u => u.Id == id, token)
            ?? throw new NotFoundException($"User '{id}' was not found.");

    public async Task<User> GetByUsernameAsync(string username, CancellationToken token = default) =>
        await context.Users.FirstOrDefaultAsync(u => u.Username == username, token)
            ?? throw new NotFoundException($"User '{username}' was not found.");

    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken token = default) =>
        await context.Users.AsNoTracking().OrderBy(u => u.Username).ToListAsync(token);

    public async Task DeleteAsync(User user, CancellationToken token = default)
    {
        context.Users.Remove(user);
        await context.SaveChangesAsync(token);
    }
}
