using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

/// <summary>Stellt Vorgänge zum Anlegen, Anmelden, Abrufen und Löschen von Benutzern bereit.</summary>
public interface IUserService
{
    /// <summary>Legt einen Benutzer mit dem angegebenen Benutzernamen und Passwort an.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto.</param>
    /// <param name="username">Name des anzulegenden Benutzers.</param>
    /// <param name="password">Passwort des Benutzers. Gespeichert wird nur ein gesalzener Hash.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="user"/>, <paramref name="username"/> oder <paramref name="password"/> ist
    /// <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Der Benutzername ist leer oder länger als 50 Zeichen, oder das Passwort ist leer, kürzer als 8 oder länger als
    /// 128 Zeichen.
    /// </exception>
    /// <exception cref="Exceptions.NotFoundException">Das anfragende Benutzerkonto wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.RuleViolationException">Der Benutzername ist für das Systemkonto reserviert.</exception>
    /// <exception cref="Exceptions.NameConflictException">Der Benutzername ist bereits vergeben.</exception>
    Task<UserDto> CreateAsync(AuthenticatedUser user, string username, string password, CancellationToken token = default);

    /// <summary>Meldet einen Benutzer mit Benutzername und Passwort an.</summary>
    /// <param name="username">Benutzername des Kontos.</param>
    /// <param name="password">Passwort des Kontos.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <returns>
    /// Den Anmeldenachweis, den alle Vorgänge eines angemeldeten Kontos erwarten. Nur diese Methode erzeugt ihn.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="username"/> oder <paramref name="password"/> ist <see langword="null"/>.
    /// </exception>
    /// <exception cref="Exceptions.AuthenticationFailedException">
    /// Der Benutzer existiert nicht oder das Passwort ist falsch. Beide Fälle liefern dieselbe Meldung.
    /// </exception>
    Task<AuthenticatedUser> AuthenticateAsync(string username, string password, CancellationToken token = default);

    /// <summary>Ändert das Passwort des angegebenen Benutzers.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, dessen Passwort geändert wird.</param>
    /// <param name="currentPassword">Aktuelles Passwort zur Bestätigung.</param>
    /// <param name="newPassword">Neues Passwort.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="ArgumentNullException">Eines der Passwörter ist <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Das neue Passwort ist leer, kürzer als 8 oder länger als 128 Zeichen.</exception>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.AuthenticationFailedException">Das aktuelle Passwort ist falsch.</exception>
    Task ChangePasswordAsync(AuthenticatedUser user, string currentPassword, string newPassword, CancellationToken token = default);

    /// <summary>Löscht den angegebenen Benutzer, wenn das anfragende Benutzerkonto registriert ist.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, das die Löschung anfordert.</param>
    /// <param name="targetUserId">ID des zu löschenden Kontos.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Das anfragende oder das zu löschende Benutzerkonto wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.RuleViolationException">
    /// Das angegebene Konto ist ein geschütztes Systemkonto, oder es hat Kategorien angelegt, die Rezepte anderer Benutzer verwenden.
    /// </exception>
    Task DeleteAsync(AuthenticatedUser user, Guid targetUserId, CancellationToken token = default);

    /// <summary>Ruft alle Benutzer ab, sortiert nach Benutzername.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, das den Zugriff anfragt.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Das anfragende Benutzerkonto wurde nicht gefunden.</exception>
    Task<IReadOnlyList<UserDto>> GetAllAsync(AuthenticatedUser user, CancellationToken token = default);

    /// <summary>Ruft einen Benutzer anhand seines Benutzernamens ab.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto.</param>
    /// <param name="username">Benutzername des abzurufenden Kontos.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="user"/> oder <paramref name="username"/> ist <see langword="null"/>.
    /// </exception>
    /// <exception cref="Exceptions.NotFoundException">
    /// Das anfragende Benutzerkonto oder ein Benutzer mit diesem Namen wurde nicht gefunden.
    /// </exception>
    Task<UserDto> GetByUsernameAsync(AuthenticatedUser user, string username, CancellationToken token = default);
}
