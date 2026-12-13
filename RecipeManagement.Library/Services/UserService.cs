using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;
using RecipeManagement.Library.Services.Validation;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Services;

internal class UserService(IUserRepository repository, IUsernameValidator usernameValidator) : IUserService
{
    /// <inheritdoc />
    public async Task<UserDto> CreateAsync(string username, CancellationToken token = default)
    {
        var normalizedUsername = usernameValidator.Normalize(username);
        var createdUser = await repository.AddAsync(new(normalizedUsername), token);
        return Mapper.ToDto(createdUser);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid userId, string username, CancellationToken token = default)
    {
        var targetUsername = TextRules.Lookup(username, nameof(username));
        await repository.GetByIdAsync(userId, token);
        var user = await repository.GetByUsernameAsync(targetUsername, token);
        if (user.IsSystemAccount)
            throw new RuleViolationException("Cannot delete system account.");

        await repository.DeleteAsync(user, token);
    }

    /// <inheritdoc />
    public async Task<UserDto> GetAsync(Guid id, CancellationToken token = default)
    {
        var user = await repository.GetByIdAsync(id, token);
        return Mapper.ToDto(user);
    }

    /// <inheritdoc />
    public async Task<UserDto> GetByUsernameAsync(string username, CancellationToken token = default)
    {
        var user = await repository.GetByUsernameAsync(TextRules.Lookup(username, nameof(username)), token);
        return Mapper.ToDto(user);
    }
}
