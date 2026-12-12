using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal class UserRepository(RecipeDbContext context) : IUserRepository
{
    public async Task<User> AddAsync(User user, CancellationToken cancellationToken = default)
    {
        if (await UsernameExistsAsync(user.Username, cancellationToken))
            throw new InvalidOperationException($"Username '{user.Username}' is already in use.");

        context.Users.Add(user);
        await context.SaveChangesAsync(cancellationToken);
        return user;
    }

    public async Task<User> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.Users.FirstAsync(u => u.Id == id, cancellationToken);

    public async Task<User> GetByUsernameAsync(string username, CancellationToken cancellationToken = default) =>
        await context.Users.FirstAsync(u => u.Username == username, cancellationToken);

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await context.Users.FirstAsync(u => u.Id == id, cancellationToken);
        context.Users.Remove(user);
        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default) =>
        await context.Users.AnyAsync(r => r.Username == username, cancellationToken);
}
