using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;

namespace RecipeManagement.Library.Services;

internal class UserService(IUserRepository repository) : IUserService
{
    /// <inheritdoc />
    public async Task<UserDto> CreateAsync(string username, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be blank.", nameof(username));

        var createdUser = await repository.AddAsync(new(username), cancellationToken);
        return Mapper.ToDto(createdUser);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        await repository.DeleteAsync(id, cancellationToken);

    /// <inheritdoc />
    public async Task<UserDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var recipe = await repository.GetByIdAsync(id, cancellationToken);
        return Mapper.ToDto(recipe);
    }

    /// <inheritdoc />
    public async Task<UserDto> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var user = await repository.GetByUsernameAsync(username, cancellationToken);
        return Mapper.ToDto(user);
    }
}
