using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

/// <summary>Stellt Vorgänge zum Anlegen, Ändern, Abrufen und Löschen von Rezepten bereit.</summary>
public interface IRecipeService
{
    /// <summary>Legt für den angegebenen Benutzer ein Rezept an.</summary>
    /// <exception cref="ArgumentException">
    /// Rezeptdaten sind ungültig oder eine Zutat beziehungsweise Kategorie fehlt oder gehört nicht zum Benutzer.
    /// </exception>
    /// <exception cref="KeyNotFoundException">Das Benutzerkonto wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.NameConflictException">Ein Rezept mit diesem Namen ist bereits vorhanden.</exception>
    Task<RecipeDto> CreateAsync(Guid userId, CreateRecipeDto recipe, CancellationToken cancellationToken = default);

    /// <summary>Ändert das angegebene Rezept des Benutzers.</summary>
    /// <exception cref="ArgumentException">
    /// Rezeptdaten sind ungültig oder eine Zutat beziehungsweise Kategorie fehlt oder gehört nicht zum Benutzer.
    /// </exception>
    /// <exception cref="KeyNotFoundException">Das Benutzerkonto oder das eigene Rezept wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.NameConflictException">Ein Rezept mit diesem Namen ist bereits vorhanden.</exception>
    Task<RecipeDto> UpdateAsync(Guid userId, Guid recipeId, CreateRecipeDto recipe, CancellationToken cancellationToken = default);

    /// <summary>Löscht das angegebene Rezept des Benutzers.</summary>
    /// <exception cref="KeyNotFoundException">Das Rezept wurde nicht gefunden oder gehört nicht zum Benutzer.</exception>
    Task DeleteAsync(Guid userId, Guid recipeId, CancellationToken cancellationToken = default);

    /// <summary>Ruft ein Rezept anhand seiner ID ab.</summary>
    /// <param name="ownerUsername">
    /// Optionaler Benutzername des Kontos, dessen Rezept abgerufen wird. Ohne Angabe wird das validierte Benutzerkonto verwendet.
    /// </param>
    /// <exception cref="KeyNotFoundException">Das validierte Benutzerkonto, das angegebene Kontoinhaber-Konto oder das Rezept wurde nicht gefunden.</exception>
    Task<RecipeDto> GetByIdAsync(Guid userId, Guid recipeId, string? ownerUsername = null, CancellationToken cancellationToken = default);

    /// <summary>Ruft alle Rezepte des validierten Benutzerkontos oder des angegebenen Kontoinhabers ab.</summary>
    /// <param name="ownerUsername">
    /// Optionaler Benutzername des Kontos, dessen Rezepte abgerufen werden. Ohne Angabe wird das validierte Benutzerkonto verwendet.
    /// </param>
    /// <exception cref="KeyNotFoundException">Das validierte Benutzerkonto oder das angegebene Kontoinhaber-Konto wurde nicht gefunden.</exception>
    Task<IReadOnlyList<RecipeDto>> GetAllAsync(Guid userId, string? ownerUsername = null, CancellationToken cancellationToken = default);

    /// <summary>Ruft ein Rezept anhand seines Namens für den angegebenen Benutzer ab.</summary>
    /// <returns>Das Rezept oder <see langword="null"/>, wenn kein Rezept mit diesem Namen existiert.</returns>
    /// <exception cref="Exceptions.AccessDeniedException">Ein Rezept mit diesem Namen existiert, gehört aber einem anderen Benutzer.</exception>
    Task<RecipeDto?> GetByNameAsync(Guid userId, string name, CancellationToken cancellationToken = default);
}
