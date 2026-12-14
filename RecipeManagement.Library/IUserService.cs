using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

/// <summary>Stellt Vorgänge zum Anlegen, Abrufen und Löschen von Benutzern bereit.</summary>
public interface IUserService
{
    /// <summary>Legt einen Benutzer mit dem angegebenen Benutzernamen an.</summary>
    /// <param name="username">Name des anzulegenden Benutzers.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="ArgumentNullException"><paramref name="username"/> ist <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Der Benutzername ist leer oder länger als 50 Zeichen.</exception>
    /// <exception cref="Exceptions.NameConflictException">Der Benutzername ist bereits vergeben.</exception>
    Task<UserDto> CreateAsync(string username, CancellationToken token = default);

    /// <summary>Löscht den angegebenen Benutzer, wenn das anfragende Benutzerkonto registriert ist.</summary>
    /// <param name="userId">ID des registrierten Benutzerkontos, das die Löschung anfordert.</param>
    /// <param name="targetUserId">ID des zu löschenden Kontos.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Das anfragende oder das zu löschende Benutzerkonto wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.RuleViolationException">
    /// Das angegebene Konto ist ein geschütztes Systemkonto, oder es hat Kategorien angelegt, die Rezepte anderer Benutzer verwenden.
    /// </exception>
    Task DeleteAsync(Guid userId, Guid targetUserId, CancellationToken token = default);

    /// <summary>Ruft einen Benutzer anhand seiner ID ab.</summary>
    /// <param name="id">ID des abzurufenden Benutzers.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Ein Benutzer mit dieser ID wurde nicht gefunden.</exception>
    Task<UserDto> GetAsync(Guid id, CancellationToken token = default);

    /// <summary>Ruft alle Benutzer ab, sortiert nach Benutzername.</summary>
    /// <param name="userId">ID des registrierten Benutzerkontos, das den Zugriff anfragt.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Das anfragende Benutzerkonto wurde nicht gefunden.</exception>
    Task<IReadOnlyList<UserDto>> GetAllAsync(Guid userId, CancellationToken token = default);

    /// <summary>Ruft einen Benutzer anhand seines Benutzernamens ab.</summary>
    /// <param name="username">Benutzername des abzurufenden Kontos.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="ArgumentNullException"><paramref name="username"/> ist <see langword="null"/>.</exception>
    /// <exception cref="Exceptions.NotFoundException">Ein Benutzer mit diesem Namen wurde nicht gefunden.</exception>
    Task<UserDto> GetByUsernameAsync(string username, CancellationToken token = default);
}
