using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Persistence.Repositories;

namespace RecipeManagement.Library.Services;

internal static class UserRepositoryExtensions
{
    /// <summary>
    /// Lädt das Konto des angemeldeten Benutzers. Wurde es seit der Anmeldung gelöscht, wird
    /// <see cref="Exceptions.NotFoundException"/> ausgelöst.
    /// </summary>
    public static async Task<User> GetRegisteredAsync(this IUserRepository users, AuthenticatedUser user,
        CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(user);
        return await users.GetByIdAsync(user.Id, token);
    }

    /// <summary>
    /// Gibt die ID des Kontos zurück, dessen Rezepte gelesen werden; ohne <paramref name="ownerId"/> das eigene. Ein
    /// unbekanntes Konto führt zu <see cref="Exceptions.NotFoundException"/>.
    /// </summary>
    public static async Task<Guid> ResolveOwnerIdAsync(this IUserRepository users, AuthenticatedUser user, Guid? ownerId,
        CancellationToken token)
    {
        await users.GetRegisteredAsync(user, token);
        if (ownerId is null || ownerId == user.Id)
            return user.Id;

        var owner = await users.GetByIdAsync(ownerId.Value, token);
        return owner.Id;
    }
}
