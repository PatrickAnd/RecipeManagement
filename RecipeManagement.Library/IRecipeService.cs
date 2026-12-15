using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

/// <summary>Stellt Vorgänge zum Anlegen, Ändern, Abrufen und Löschen von Rezepten bereit.</summary>
public interface IRecipeService
{
    /// <summary>Legt für den angegebenen Benutzer ein Rezept an.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, dem das Rezept zugeordnet wird.</param>
    /// <param name="recipe">Daten des anzulegenden Rezepts.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="ArgumentNullException"><paramref name="recipe"/> ist <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// Rezeptdaten sind ungültig (siehe README, Abschnitt Eingabevalidierung), eine Zutat kommt mehrfach vor
    /// oder eine Zutat beziehungsweise Kategorie fehlt.
    /// </exception>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.NameConflictException">Ein Rezept mit diesem Namen ist bereits vorhanden.</exception>
    Task<RecipeDto> CreateAsync(AuthenticatedUser user, CreateRecipeDto recipe, CancellationToken token = default);

    /// <summary>Ändert ein selbst angelegtes Rezept.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, das das Rezept angelegt hat.</param>
    /// <param name="recipeId">ID des zu ändernden Rezepts.</param>
    /// <param name="recipe">Neue Daten des Rezepts.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="ArgumentNullException"><paramref name="recipe"/> ist <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// Rezeptdaten sind ungültig (siehe README, Abschnitt Eingabevalidierung), eine Zutat kommt mehrfach vor
    /// oder eine Zutat beziehungsweise Kategorie fehlt.
    /// </exception>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto oder das Rezept wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.AccessDeniedException">Das Rezept wurde von einem anderen Benutzer angelegt.</exception>
    /// <exception cref="Exceptions.NameConflictException">Ein Rezept mit diesem Namen ist bereits vorhanden.</exception>
    Task<RecipeDto> UpdateAsync(AuthenticatedUser user, Guid recipeId, CreateRecipeDto recipe, CancellationToken token = default);

    /// <summary>Löscht ein selbst angelegtes Rezept.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, das das Rezept angelegt hat.</param>
    /// <param name="recipeId">ID des zu löschenden Rezepts.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto oder das Rezept wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.AccessDeniedException">Das Rezept wurde von einem anderen Benutzer angelegt.</exception>
    Task DeleteAsync(AuthenticatedUser user, Guid recipeId, CancellationToken token = default);

    /// <summary>Ruft ein Rezept anhand seiner ID ab, unabhängig davon, welchem Benutzerkonto es gehört.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, das den Zugriff anfragt.</param>
    /// <param name="recipeId">ID des abzurufenden Rezepts.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Das anfragende Benutzerkonto oder das Rezept wurde nicht gefunden.</exception>
    Task<RecipeDto> GetByIdAsync(AuthenticatedUser user, Guid recipeId, CancellationToken token = default);

    /// <summary>Ruft alle Rezepte des anfragenden oder des angegebenen Benutzerkontos ab, sortiert nach Name.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, das den Zugriff anfragt.</param>
    /// <param name="ownerId">
    /// Optionale ID des Kontos, dessen Rezepte abgerufen werden. Ohne Angabe wird das anfragende Benutzerkonto verwendet.
    /// </param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Das anfragende oder das angegebene Benutzerkonto wurde nicht gefunden.</exception>
    Task<IReadOnlyList<RecipeDto>> GetAllAsync(AuthenticatedUser user, Guid? ownerId = null, CancellationToken token = default);

    /// <summary>
    /// Ruft ein Rezept anhand seines global eindeutigen Namens ab, unabhängig davon, welchem Benutzerkonto es gehört.
    /// </summary>
    /// <param name="user">Angemeldetes Benutzerkonto, das den Zugriff anfragt.</param>
    /// <param name="name">Name des gesuchten Rezepts.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <returns>Das Rezept oder <see langword="null"/>, wenn kein Rezept mit diesem Namen existiert.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> ist <see langword="null"/>.</exception>
    /// <exception cref="Exceptions.NotFoundException">Das anfragende Benutzerkonto wurde nicht gefunden.</exception>
    Task<RecipeDto?> GetByNameAsync(AuthenticatedUser user, string name, CancellationToken token = default);

    /// <summary>Ruft die Rezepte des anfragenden oder des angegebenen Kontos ab, die einer Kategorie zugeordnet sind, sortiert nach Name.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, das den Zugriff anfragt.</param>
    /// <param name="categoryId">ID der Kategorie, nach der gefiltert wird.</param>
    /// <param name="ownerId">
    /// Optionale ID des Kontos, dessen Rezepte abgerufen werden. Ohne Angabe wird das anfragende Benutzerkonto verwendet.
    /// </param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <returns>Die passenden Rezepte oder eine leere Liste, wenn keine Rezepte der Kategorie zugeordnet sind.</returns>
    /// <exception cref="Exceptions.NotFoundException">
    /// Das anfragende oder das angegebene Benutzerkonto oder die Kategorie wurde nicht gefunden.
    /// </exception>
    Task<IReadOnlyList<RecipeDto>> GetByCategoryAsync(AuthenticatedUser user, Guid categoryId, Guid? ownerId = null,
        CancellationToken token = default);

    /// <summary>Ruft die Rezepte des anfragenden oder des angegebenen Kontos ab, die eine Zutat enthalten, sortiert nach Name.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, das den Zugriff anfragt.</param>
    /// <param name="ingredientId">ID der global verfügbaren Zutat, nach der gefiltert wird.</param>
    /// <param name="ownerId">
    /// Optionale ID des Kontos, dessen Rezepte abgerufen werden. Ohne Angabe wird das anfragende Benutzerkonto verwendet.
    /// </param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <returns>Die passenden Rezepte oder eine leere Liste, wenn keine Rezepte die Zutat enthalten.</returns>
    /// <exception cref="Exceptions.NotFoundException">
    /// Das anfragende oder das angegebene Benutzerkonto oder die Zutat wurde nicht gefunden.
    /// </exception>
    Task<IReadOnlyList<RecipeDto>> GetByIngredientAsync(AuthenticatedUser user, Guid ingredientId, Guid? ownerId = null,
        CancellationToken token = default);

    /// <summary>
    /// Markiert ein Rezept als Favorit des angegebenen Benutzers. Ist es bereits ein Favorit, ändert sich nichts.
    /// </summary>
    /// <param name="user">Angemeldetes Benutzerkonto, dessen Favoriten geändert werden.</param>
    /// <param name="recipeId">ID des Rezepts, das als Favorit markiert wird.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto oder das Rezept wurde nicht gefunden.</exception>
    Task MarkFavoriteAsync(AuthenticatedUser user, Guid recipeId, CancellationToken token = default);

    /// <summary>
    /// Entfernt ein Rezept aus den Favoriten des angegebenen Benutzers. Ist es kein Favorit, ändert sich nichts.
    /// </summary>
    /// <param name="user">Angemeldetes Benutzerkonto, dessen Favoriten geändert werden.</param>
    /// <param name="recipeId">ID des Rezepts, das aus den Favoriten entfernt wird.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto oder das Rezept wurde nicht gefunden.</exception>
    Task UnmarkFavoriteAsync(AuthenticatedUser user, Guid recipeId, CancellationToken token = default);

    /// <summary>Ruft die Favoriten des angegebenen Benutzers ab.</summary>
    /// <param name="user">Angemeldetes Benutzerkonto, dessen Favoriten abgerufen werden.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <returns>Die Favoriten des Benutzers oder eine leere Liste, wenn keine Favoriten vorhanden sind.</returns>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto wurde nicht gefunden.</exception>
    Task<IReadOnlyList<RecipeDto>> GetFavoriteRecipesAsync(AuthenticatedUser user, CancellationToken token = default);
}
