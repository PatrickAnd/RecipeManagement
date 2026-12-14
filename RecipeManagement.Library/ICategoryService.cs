using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

/// <summary>
/// Stellt Vorgänge zum Anlegen, Ändern, Abrufen und Löschen von Kategorien bereit. Kategorien sind systemweit
/// eindeutig und für alle Benutzer sichtbar; jeder Benutzer kann sie seinen Rezepten zuordnen. Ändern und löschen
/// darf eine Kategorie nur das Benutzerkonto, das sie angelegt hat.
/// </summary>
public interface ICategoryService
{
    /// <summary>Legt eine Kategorie an; das anfragende Benutzerkonto wird ihr Eigentümer.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, das die Kategorie anlegt.</param>
    /// <param name="category">Daten der anzulegenden Kategorie.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="ArgumentNullException"><paramref name="category"/> ist <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// Der Kategoriename ist leer oder länger als 100 Zeichen, oder die Beschreibung ist länger als 2000 Zeichen.
    /// </exception>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.NameConflictException">Eine Kategorie mit diesem Namen ist bereits vorhanden.</exception>
    Task<CategoryDto> CreateAsync(AuthenticatedUser user, CreateCategoryDto category, CancellationToken token = default);

    /// <summary>Ändert eine selbst angelegte Kategorie. Die Änderung wirkt auch auf Rezepte anderer Benutzer, die sie verwenden.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, das die Kategorie angelegt hat.</param>
    /// <param name="categoryId">ID der zu ändernden Kategorie.</param>
    /// <param name="category">Neue Daten der Kategorie.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="ArgumentNullException"><paramref name="category"/> ist <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// Der Kategoriename ist leer oder länger als 100 Zeichen, oder die Beschreibung ist länger als 2000 Zeichen.
    /// </exception>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto oder die Kategorie wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.AccessDeniedException">Die Kategorie wurde von einem anderen Benutzer angelegt.</exception>
    /// <exception cref="Exceptions.NameConflictException">Eine Kategorie mit diesem Namen ist bereits vorhanden.</exception>
    Task<CategoryDto> UpdateAsync(AuthenticatedUser user, Guid categoryId, CreateCategoryDto category, CancellationToken token = default);

    /// <summary>Löscht eine selbst angelegte Kategorie, die von keinem Rezept verwendet wird.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, das die Kategorie angelegt hat.</param>
    /// <param name="categoryId">ID der zu löschenden Kategorie.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto oder die Kategorie wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.AccessDeniedException">Die Kategorie wurde von einem anderen Benutzer angelegt.</exception>
    /// <exception cref="Exceptions.RuleViolationException">
    /// Die Kategorie wird von mindestens einem Rezept verwendet, auch von einem Rezept eines anderen Benutzers.
    /// </exception>
    Task DeleteAsync(AuthenticatedUser user, Guid categoryId, CancellationToken token = default);

    /// <summary>Ruft eine Kategorie anhand ihrer ID ab.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, das den Zugriff anfragt.</param>
    /// <param name="categoryId">ID der abzurufenden Kategorie.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto oder die Kategorie wurde nicht gefunden.</exception>
    Task<CategoryDto> GetAsync(AuthenticatedUser user, Guid categoryId, CancellationToken token = default);

    /// <summary>Ruft eine Kategorie anhand ihres systemweit eindeutigen Namens ab.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, das den Zugriff anfragt.</param>
    /// <param name="name">Name der gesuchten Kategorie.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <returns>Die Kategorie oder <see langword="null"/>, wenn keine Kategorie mit diesem Namen existiert.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> ist <see langword="null"/>.</exception>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto wurde nicht gefunden.</exception>
    Task<CategoryDto?> GetByNameAsync(AuthenticatedUser user, string name, CancellationToken token = default);

    /// <summary>Ruft alle Kategorien ab, sortiert nach Name.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, das den Zugriff anfragt.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto wurde nicht gefunden.</exception>
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(AuthenticatedUser user, CancellationToken token = default);
}
