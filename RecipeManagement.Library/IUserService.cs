using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

public interface IUserService
{
    Task<UserDto> CreateAsync(string username, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<UserDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<UserDto> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
}
