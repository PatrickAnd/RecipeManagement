using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

/// <summary>Stellt Vorgänge zum Anlegen, Ändern, Abrufen und Löschen von Kategorien bereit.</summary>
public interface ICategoryService
{
    /// <summary>Legt für den angegebenen Benutzer eine Kategorie an.</summary>
    /// <param name="userId">ID des Benutzerkontos, dem die Kategorie zugeordnet wird.</param>
    /// <param name="category">Daten der anzulegenden Kategorie.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="ArgumentNullException"><paramref name="category"/> ist <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// Der Kategoriename ist leer oder länger als 100 Zeichen, oder die Beschreibung ist länger als 2000 Zeichen.
    /// </exception>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.NameConflictException">Eine Kategorie mit diesem Namen ist bereits vorhanden.</exception>
    Task<CategoryDto> CreateAsync(Guid userId, CreateCategoryDto category, CancellationToken token = default);

    /// <summary>Ändert die angegebene Kategorie des Benutzers.</summary>
    /// <param name="userId">ID des Benutzerkontos, dem die Kategorie zugeordnet ist.</param>
    /// <param name="categoryId">ID der zu ändernden Kategorie.</param>
    /// <param name="category">Neue Daten der Kategorie.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="ArgumentNullException"><paramref name="category"/> ist <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// Der Kategoriename ist leer oder länger als 100 Zeichen, oder die Beschreibung ist länger als 2000 Zeichen.
    /// </exception>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto oder die eigene Kategorie wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.NameConflictException">Eine Kategorie mit diesem Namen ist bereits vorhanden.</exception>
    Task<CategoryDto> UpdateAsync(Guid userId, Guid categoryId, CreateCategoryDto category, CancellationToken token = default);

    /// <summary>Löscht die angegebene Kategorie des Benutzers.</summary>
    /// <param name="userId">ID des Benutzerkontos, dem die Kategorie zugeordnet ist.</param>
    /// <param name="categoryId">ID der zu löschenden Kategorie.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Die Kategorie wurde nicht gefunden oder gehört nicht zum Benutzer.</exception>
    /// <exception cref="Exceptions.RuleViolationException">Die Kategorie wird von mindestens einem Rezept verwendet.</exception>
    Task DeleteAsync(Guid userId, Guid categoryId, CancellationToken token = default);

    /// <summary>Ruft eine Kategorie anhand ihrer ID für den angegebenen Benutzer ab.</summary>
    /// <param name="userId">ID des Benutzerkontos, dem die Kategorie zugeordnet ist.</param>
    /// <param name="categoryId">ID der abzurufenden Kategorie.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Die Kategorie wurde nicht gefunden oder gehört nicht zum Benutzer.</exception>
    Task<CategoryDto> GetAsync(Guid userId, Guid categoryId, CancellationToken token = default);

    /// <summary>Ruft eine Kategorie anhand ihres Namens für den angegebenen Benutzer ab.</summary>
    /// <param name="userId">ID des Benutzerkontos, dem die Kategorie zugeordnet ist.</param>
    /// <param name="name">Name der gesuchten Kategorie.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <returns>Die Kategorie oder <see langword="null"/>, wenn keine Kategorie mit diesem Namen existiert.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> ist <see langword="null"/>.</exception>
    /// <exception cref="Exceptions.AccessDeniedException">Eine Kategorie mit diesem Namen existiert, gehört aber einem anderen Benutzer.</exception>
    Task<CategoryDto?> GetByNameAsync(Guid userId, string name, CancellationToken token = default);

    /// <summary>Ruft alle Kategorien des anfragenden oder des angegebenen Benutzerkontos ab, sortiert nach Name.</summary>
    /// <param name="userId">ID des Benutzerkontos, das den Zugriff anfragt.</param>
    /// <param name="ownerId">
    /// Optionale ID des Kontos, dessen Kategorien abgerufen werden. Ohne Angabe wird das anfragende Benutzerkonto verwendet.
    /// </param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Das anfragende oder das angegebene Benutzerkonto wurde nicht gefunden.</exception>
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(Guid userId, Guid? ownerId = null, CancellationToken token = default);
}
