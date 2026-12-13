using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class UserRepository(RecipeDbContext context) : IUserRepository
{
    public async Task<User> AddAsync(User user, CancellationToken token = default)
    {
        if (await UsernameExistsAsync(user.Username, token))
            throw new NameConflictException($"Username '{user.Username}' is already in use.");

        context.Users.Add(user);
        await context.SaveChangesAsync(token);
        return user;
    }

    public async Task<User> GetByIdAsync(Guid id, CancellationToken token = default) =>
        await context.Users.FirstOrDefaultAsync(u => u.Id == id, token)
            ?? throw new KeyNotFoundException($"User '{id}' was not found.");

    public async Task<User> GetByUsernameAsync(string username, CancellationToken token = default) =>
        await context.Users.FirstOrDefaultAsync(u => u.Username == username, token)
            ?? throw new KeyNotFoundException($"User '{username}' was not found.");

    public async Task DeleteAsync(User user, CancellationToken token = default)
    {
        context.Users.Remove(user);
        await context.SaveChangesAsync(token);
    }

    private async Task<bool> UsernameExistsAsync(string username, CancellationToken token = default) =>
        await context.Users.AnyAsync(r => r.Username == username, token);
}
