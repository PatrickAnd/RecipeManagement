using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

/// <summary>Stellt Vorgänge zum Anlegen, Abrufen und Löschen von Benutzern bereit.</summary>
public interface IUserService
{
    /// <summary>Legt einen Benutzer mit dem angegebenen Benutzernamen an.</summary>
    /// <exception cref="ArgumentException">Der Benutzername ist leer oder besteht nur aus Leerraum.</exception>
    /// <exception cref="Exceptions.NameConflictException">Der Benutzername ist bereits vergeben.</exception>
    Task<UserDto> CreateAsync(string username, CancellationToken cancellationToken = default);

    /// <summary>Löscht den Benutzer mit der angegebenen ID.</summary>
    /// <exception cref="KeyNotFoundException">Ein Benutzer mit dieser ID wurde nicht gefunden.</exception>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Ruft einen Benutzer anhand seiner ID ab.</summary>
    /// <exception cref="KeyNotFoundException">Ein Benutzer mit dieser ID wurde nicht gefunden.</exception>
    Task<UserDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Ruft einen Benutzer anhand seines Benutzernamens ab.</summary>
    /// <exception cref="KeyNotFoundException">Ein Benutzer mit diesem Namen wurde nicht gefunden.</exception>
    Task<UserDto> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
}
