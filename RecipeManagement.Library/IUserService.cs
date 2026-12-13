using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

/// <summary>Stellt Vorgänge zum Anlegen, Abrufen und Löschen von Benutzern bereit.</summary>
public interface IUserService
{
    /// <summary>Legt einen Benutzer mit dem angegebenen Benutzernamen an.</summary>
    /// <param name="username">Name des anzulegenden Benutzers.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="ArgumentException">Der Benutzername ist leer oder besteht nur aus Leerraum.</exception>
    /// <exception cref="Exceptions.NameConflictException">Der Benutzername ist bereits vergeben.</exception>
    Task<UserDto> CreateAsync(string username, CancellationToken token = default);

    /// <summary>Löscht den Benutzer mit der angegebenen ID.</summary>
    /// <param name="id">ID des zu löschenden Benutzers.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="KeyNotFoundException">Ein Benutzer mit dieser ID wurde nicht gefunden.</exception>
    Task DeleteAsync(Guid id, CancellationToken token = default);

    /// <summary>Ruft einen Benutzer anhand seiner ID ab.</summary>
    /// <param name="id">ID des abzurufenden Benutzers.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="KeyNotFoundException">Ein Benutzer mit dieser ID wurde nicht gefunden.</exception>
    Task<UserDto> GetAsync(Guid id, CancellationToken token = default);

    /// <summary>Ruft einen Benutzer anhand seines Benutzernamens ab.</summary>
    /// <param name="username">Benutzername des abzurufenden Kontos.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="KeyNotFoundException">Ein Benutzer mit diesem Namen wurde nicht gefunden.</exception>
    Task<UserDto> GetByUsernameAsync(string username, CancellationToken token = default);
}
