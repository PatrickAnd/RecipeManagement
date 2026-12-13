using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

/// <summary>Stellt Vorgänge zum Anlegen, Ändern, Abrufen und Löschen von Kategorien bereit.</summary>
public interface ICategoryService
{
    /// <summary>Legt für den angegebenen Benutzer eine Kategorie an.</summary>
    /// <exception cref="ArgumentException">Der Kategoriename ist leer oder besteht nur aus Leerraum.</exception>
    /// <exception cref="KeyNotFoundException">Das Benutzerkonto wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.NameConflictException">Eine Kategorie mit diesem Namen ist bereits vorhanden.</exception>
    Task<CategoryDto> CreateAsync(Guid userId, CreateCategoryDto category, CancellationToken cancellationToken = default);

    /// <summary>Ändert die angegebene Kategorie des Benutzers.</summary>
    /// <exception cref="ArgumentException">Der Kategoriename ist leer oder besteht nur aus Leerraum.</exception>
    /// <exception cref="KeyNotFoundException">Das Benutzerkonto oder die eigene Kategorie wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.NameConflictException">Eine Kategorie mit diesem Namen ist bereits vorhanden.</exception>
    Task<CategoryDto> UpdateAsync(Guid userId, Guid categoryId, CreateCategoryDto category, CancellationToken cancellationToken = default);

    /// <summary>Löscht die angegebene Kategorie des Benutzers.</summary>
    /// <exception cref="KeyNotFoundException">Die Kategorie wurde nicht gefunden oder gehört nicht zum Benutzer.</exception>
    Task DeleteAsync(Guid userId, Guid categoryId, CancellationToken cancellationToken = default);

    /// <summary>Ruft eine Kategorie anhand ihrer ID für den angegebenen Benutzer ab.</summary>
    /// <exception cref="KeyNotFoundException">Die Kategorie wurde nicht gefunden oder gehört nicht zum Benutzer.</exception>
    Task<CategoryDto> GetAsync(Guid userId, Guid categoryId, CancellationToken cancellationToken = default);

    /// <summary>Ruft eine Kategorie anhand ihres Namens für den angegebenen Benutzer ab.</summary>
    /// <returns>Die Kategorie oder <see langword="null"/>, wenn keine Kategorie mit diesem Namen existiert.</returns>
    /// <exception cref="Exceptions.AccessDeniedException">Eine Kategorie mit diesem Namen existiert, gehört aber einem anderen Benutzer.</exception>
    Task<CategoryDto?> GetByNameAsync(Guid userId, string name, CancellationToken cancellationToken = default);
}
