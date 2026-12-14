using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;
using RecipeManagement.Library.Services.Security;
using RecipeManagement.Library.Services.Validation;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Services;

internal class UserService(
    IUserRepository repository,
    IUsernameValidator usernameValidator,
    IPasswordValidator passwordValidator,
    IPasswordHasher passwordHasher) : IUserService
{
    private const string InvalidCredentialsMessage = "Invalid username or password.";

    /// <inheritdoc />
    public async Task<UserDto> CreateAsync(string username, string password, CancellationToken token = default)
    {
        var normalizedUsername = usernameValidator.Normalize(username);
        var validPassword = passwordValidator.Normalize(password);
        if (SystemAccount.IsReserved(normalizedUsername))
            throw new RuleViolationException($"Username '{normalizedUsername}' is reserved for the system account.");

        var createdUser = await repository.AddAsync(new(normalizedUsername, passwordHasher.Hash(validPassword)), token);
        return Mapper.ToDto(createdUser);
    }

    /// <inheritdoc />
    public async Task<AuthenticatedUser> AuthenticateAsync(string username, string password,
        CancellationToken token = default)
    {
        var name = TextRules.Lookup(username, nameof(username));
        ArgumentNullException.ThrowIfNull(password);

        var user = await repository.GetByUsernameAsync(name, token);
        if (user is null)
        {
            passwordHasher.Hash(password);
            throw new AuthenticationFailedException(InvalidCredentialsMessage);
        }

        if (!passwordHasher.Verify(password, user.PasswordHash))
            throw new AuthenticationFailedException(InvalidCredentialsMessage);

        return Mapper.ToAuthenticatedUser(user);
    }

    /// <inheritdoc />
    public async Task ChangePasswordAsync(AuthenticatedUser user, string currentPassword, string newPassword,
        CancellationToken token = default)
    {
        ArgumentNullException.ThrowIfNull(currentPassword);
        var validPassword = passwordValidator.Normalize(newPassword);

        var account = await repository.GetRegisteredAsync(user, token);
        if (!passwordHasher.Verify(currentPassword, account.PasswordHash))
            throw new AuthenticationFailedException("The current password is incorrect.");

        account.ChangePasswordHash(passwordHasher.Hash(validPassword));
        await repository.UpdateAsync(account, token);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(AuthenticatedUser user, Guid targetUserId, CancellationToken token = default)
    {
        await repository.GetRegisteredAsync(user, token);
        var target = await repository.GetByIdAsync(targetUserId, token);
        if (target.IsSystemAccount)
            throw new RuleViolationException("Cannot delete system account.");

        await repository.DeleteAsync(target, token);
    }

    /// <inheritdoc />
    public async Task<UserDto> GetAsync(Guid id, CancellationToken token = default)
    {
        var user = await repository.GetByIdAsync(id, token);
        return Mapper.ToDto(user);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<UserDto>> GetAllAsync(AuthenticatedUser user, CancellationToken token = default)
    {
        await repository.GetRegisteredAsync(user, token);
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
