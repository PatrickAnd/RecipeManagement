using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

/// <summary>Stellt Vorgänge zum Anlegen, Ändern, Abrufen und Löschen von Rezepten bereit.</summary>
public interface IRecipeService
{
    /// <summary>Legt für den angegebenen Benutzer ein Rezept an.</summary>
    /// <param name="userId">ID des Benutzerkontos, dem das Rezept zugeordnet wird.</param>
    /// <param name="recipe">Daten des anzulegenden Rezepts.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="ArgumentNullException"><paramref name="recipe"/> ist <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// Rezeptdaten sind ungültig (siehe README, Abschnitt Eingabevalidierung), eine Zutat kommt mehrfach vor
    /// oder eine Zutat beziehungsweise Kategorie fehlt oder gehört nicht zum Benutzer.
    /// </exception>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.NameConflictException">Ein Rezept mit diesem Namen ist bereits vorhanden.</exception>
    Task<RecipeDto> CreateAsync(Guid userId, CreateRecipeDto recipe, CancellationToken token = default);

    /// <summary>Ändert das angegebene Rezept des Benutzers.</summary>
    /// <param name="userId">ID des Benutzerkontos, dem das Rezept zugeordnet ist.</param>
    /// <param name="recipeId">ID des zu ändernden Rezepts.</param>
    /// <param name="recipe">Neue Daten des Rezepts.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="ArgumentNullException"><paramref name="recipe"/> ist <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// Rezeptdaten sind ungültig (siehe README, Abschnitt Eingabevalidierung), eine Zutat kommt mehrfach vor
    /// oder eine Zutat beziehungsweise Kategorie fehlt oder gehört nicht zum Benutzer.
    /// </exception>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto oder das eigene Rezept wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.NameConflictException">Ein Rezept mit diesem Namen ist bereits vorhanden.</exception>
    Task<RecipeDto> UpdateAsync(Guid userId, Guid recipeId, CreateRecipeDto recipe, CancellationToken token = default);

    /// <summary>Löscht das angegebene Rezept des Benutzers.</summary>
    /// <param name="userId">ID des Benutzerkontos, dem das Rezept zugeordnet ist.</param>
    /// <param name="recipeId">ID des zu löschenden Rezepts.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Das Rezept wurde nicht gefunden oder gehört nicht zum Benutzer.</exception>
    Task DeleteAsync(Guid userId, Guid recipeId, CancellationToken token = default);

    /// <summary>Ruft ein Rezept anhand seiner ID ab.</summary>
    /// <param name="userId">ID des Benutzerkontos, das den Zugriff anfragt.</param>
    /// <param name="recipeId">ID des abzurufenden Rezepts.</param>
    /// <param name="ownerUsername">
    /// Optionaler Benutzername des Kontos, dessen Rezept abgerufen wird. Ohne Angabe wird das validierte Benutzerkonto verwendet.
    /// </param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">
    /// Das validierte Benutzerkonto, das angegebene Kontoinhaber-Konto oder das Rezept wurde nicht gefunden.
    /// </exception>
    Task<RecipeDto> GetByIdAsync(Guid userId, Guid recipeId, string? ownerUsername = null, CancellationToken token = default);

    /// <summary>Ruft alle Rezepte des validierten Benutzerkontos oder des angegebenen Kontoinhabers ab.</summary>
    /// <param name="userId">ID des Benutzerkontos, das den Zugriff anfragt.</param>
    /// <param name="ownerUsername">
    /// Optionaler Benutzername des Kontos, dessen Rezepte abgerufen werden. Ohne Angabe wird das validierte Benutzerkonto verwendet.
    /// </param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="Exceptions.NotFoundException">Das validierte Benutzerkonto oder das angegebene Kontoinhaber-Konto wurde nicht gefunden.</exception>
    Task<IReadOnlyList<RecipeDto>> GetAllAsync(Guid userId, string? ownerUsername = null, CancellationToken token = default);

    /// <summary>
    /// Ruft ein Rezept anhand seines global eindeutigen Namens ab, unabhängig davon, welchem Benutzerkonto es gehört.
    /// </summary>
    /// <param name="userId">ID des Benutzerkontos, das den Zugriff anfragt.</param>
    /// <param name="name">Name des gesuchten Rezepts.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <returns>Das Rezept oder <see langword="null"/>, wenn kein Rezept mit diesem Namen existiert.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> ist <see langword="null"/>.</exception>
    /// <exception cref="Exceptions.NotFoundException">Das anfragende Benutzerkonto wurde nicht gefunden.</exception>
    Task<RecipeDto?> GetByNameAsync(Guid userId, string name, CancellationToken token = default);

    /// <summary>Ruft Rezepte ab, die der angegebenen Kategorie des validierten Kontos oder eines anderen Kontos zugeordnet sind.</summary>
    /// <param name="userId">ID des Benutzerkontos, das den Zugriff anfragt.</param>
    /// <param name="categoryName">Name der Kategorie, nach der gefiltert wird.</param>
    /// <param name="ownerUsername">
    /// Optionaler Benutzername des Kontos, dessen Rezepte durchsucht werden. Ohne Angabe wird das validierte Benutzerkonto verwendet.
    /// </param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <returns>Die passenden Rezepte oder eine leere Liste, wenn keine Rezepte der Kategorie zugeordnet sind.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="categoryName"/> ist <see langword="null"/>.</exception>
    /// <exception cref="Exceptions.NotFoundException">
    /// Das validierte Benutzerkonto, das angegebene Kontoinhaber-Konto oder eine diesem Konto nicht zugeordnete Kategorie wurde nicht gefunden.
    /// </exception>
    Task<IReadOnlyList<RecipeDto>> GetByCategoryAsync(
        Guid userId,
        string categoryName,
        string? ownerUsername = null,
        CancellationToken token = default);

    /// <summary>Ruft Rezepte des validierten Kontos oder eines angegebenen Kontos ab, die eine Zutat enthalten.</summary>
    /// <param name="userId">ID des Benutzerkontos, das den Zugriff anfragt.</param>
    /// <param name="ingredientName">Name der global verfügbaren Zutat, nach der gefiltert wird.</param>
    /// <param name="ownerUsername">
    /// Optionaler Benutzername des Kontos, dessen Rezepte durchsucht werden. Ohne Angabe wird das validierte Benutzerkonto verwendet.
    /// </param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <returns>Die passenden Rezepte oder eine leere Liste, wenn keine Rezepte die Zutat enthalten.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="ingredientName"/> ist <see langword="null"/>.</exception>
    /// <exception cref="Exceptions.NotFoundException">
    /// Das validierte Benutzerkonto, das angegebene Kontoinhaber-Konto oder die Zutat wurde nicht gefunden.
    /// </exception>
    Task<IReadOnlyList<RecipeDto>> GetByIngredientAsync(
        Guid userId,
        string ingredientName,
        string? ownerUsername = null,
        CancellationToken token = default);

    /// <summary>Schaltet den Favoritenstatus eines Rezepts für den angegebenen Benutzer um.</summary>
    /// <param name="userId">ID des Benutzerkontos, dessen Favoritenstatus geändert wird.</param>
    /// <param name="recipe">Name des Rezepts, dessen Favoritenstatus umgeschaltet wird.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <exception cref="ArgumentNullException"><paramref name="recipe"/> ist <see langword="null"/>.</exception>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto oder das Rezept wurde nicht gefunden.</exception>
    Task FavoriteRecipeAsync(Guid userId, string recipe, CancellationToken token = default);

    /// <summary>Ruft die Favoriten des angegebenen Benutzers ab.</summary>
    /// <param name="userId">ID des Benutzerkontos, dessen Favoriten abgerufen werden.</param>
    /// <param name="token">Token zum Abbrechen des Vorgangs.</param>
    /// <returns>Die Favoriten des Benutzers oder eine leere Liste, wenn keine Favoriten vorhanden sind.</returns>
    /// <exception cref="Exceptions.NotFoundException">Das Benutzerkonto wurde nicht gefunden.</exception>
    Task<IReadOnlyList<RecipeDto>> GetFavoriteRecipesAsync(Guid userId, CancellationToken token = default);
}
