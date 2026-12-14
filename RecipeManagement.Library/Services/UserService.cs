using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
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
        if (SystemAccount.IsReserved(normalizedUsername))
            throw new RuleViolationException($"Username '{normalizedUsername}' is reserved for the system account.");

        var createdUser = await repository.AddAsync(new(normalizedUsername), token);
        return Mapper.ToDto(createdUser);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid userId, Guid targetUserId, CancellationToken token = default)
    {
        await repository.GetByIdAsync(userId, token);
        var user = await repository.GetByIdAsync(targetUserId, token);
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
    public async Task<IReadOnlyList<UserDto>> GetAllAsync(Guid userId, CancellationToken token = default)
    {
        await repository.GetByIdAsync(userId, token);
        var users = await repository.GetAllAsync(token);
        return [.. users.Select(Mapper.ToDto)];
    }

    /// <inheritdoc />
    public async Task<UserDto> GetByUsernameAsync(string username, CancellationToken token = default)
    {
        var name = TextRules.Lookup(username, nameof(username));
        var user = await repository.GetByUsernameAsync(name, token)
            ?? throw new NotFoundException($"User '{name}' was not found.");
        return Mapper.ToDto(user);
    }
}
