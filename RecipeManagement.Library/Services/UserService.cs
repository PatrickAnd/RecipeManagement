using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;

namespace RecipeManagement.Library.Services;

internal class UserService(IUserRepository repository) : IUserService
{
    public async Task<UserDto> CreateAsync(string username, CancellationToken cancellationToken = default)
    {
        if (await repository.UsernameExistsAsync(username, cancellationToken))
            throw new InvalidOperationException("User already exists.");

        var createdUser = await repository.AddAsync(new(username), cancellationToken);
        return Mapper.ToDto(createdUser);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        await repository.DeleteAsync(id, cancellationToken);

    public async Task<UserDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var recipe = await repository.GetByIdAsync(id, cancellationToken);
        return Mapper.ToDto(recipe);
    }

    public async Task<UserDto> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var user = await repository.GetByUsernameAsync(username, cancellationToken);
        return Mapper.ToDto(user);
    }
}
