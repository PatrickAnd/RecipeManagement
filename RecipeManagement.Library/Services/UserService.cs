using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;

namespace RecipeManagement.Library.Services;

internal class UserService(IUserRepository repository) : IUserService
{
    /// <inheritdoc />
    public async Task<UserDto> CreateAsync(string username, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be blank.", nameof(username));

        var createdUser = await repository.AddAsync(new(username), token);
        return Mapper.ToDto(createdUser);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, string username, CancellationToken token = default)
    {
        await repository.GetByIdAsync(id, token);
        var user = await repository.GetByUsernameAsync(username, token);
        if (user.IsSystemAccount)
            throw new InvalidOperationException("Cannot delete system account.");

        await repository.DeleteAsync(user, token);
    }

    /// <inheritdoc />
    public async Task<UserDto> GetAsync(Guid id, CancellationToken token = default)
    {
        var recipe = await repository.GetByIdAsync(id, token);
        return Mapper.ToDto(recipe);
    }

    /// <inheritdoc />
    public async Task<UserDto> GetByUsernameAsync(string username, CancellationToken token = default)
    {
        var user = await repository.GetByUsernameAsync(username, token);
        return Mapper.ToDto(user);
    }
}
