using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.Repositories;

internal interface IUserRepository
{
    Task<User> AddAsync(User user, CancellationToken cancellationToken);

    Task<User> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<User> GetByUsernameAsync(string username, CancellationToken cancellationToken);

    Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
