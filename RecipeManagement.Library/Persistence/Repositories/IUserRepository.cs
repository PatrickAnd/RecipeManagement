using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal interface IUserRepository
{
    Task<User> AddAsync(User user, CancellationToken token);

    Task<User> GetByIdAsync(Guid id, CancellationToken token);

    Task<User?> GetByUsernameAsync(string username, CancellationToken token);

    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken token);

    Task UpdateAsync(User user, CancellationToken token);

    Task DeleteAsync(User user, CancellationToken token);
}
