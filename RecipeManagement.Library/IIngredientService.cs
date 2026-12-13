using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library;

/// <summary>
/// Stellt Vorgänge zum Anlegen und Abrufen global verfügbarer Zutaten bereit.
/// Die Benutzer-ID dient dabei ausschließlich zur Prüfung, ob das Konto gültig ist.
/// </summary>
public interface IIngredientService
{
    /// <summary>Legt eine globale Zutat an. Die Benutzer-ID wird zur Zugriffsvalidierung benötigt.</summary>
    /// <param name="userId">ID eines vorhandenen Benutzerkontos.</param>
    /// <param name="ingredient">Daten der anzulegenden Zutat.</param>
    /// <param name="cancellationToken">Token zum Abbrechen des Vorgangs.</param>
    /// <returns>Die angelegte Zutat einschließlich ihrer ID.</returns>
    /// <exception cref="ArgumentException">Der Zutatenname ist leer oder besteht nur aus Leerraum.</exception>
    /// <exception cref="KeyNotFoundException">Das Benutzerkonto wurde nicht gefunden.</exception>
    /// <exception cref="Exceptions.NameConflictException">Eine Zutat mit diesem Namen ist bereits vorhanden.</exception>
    Task<IngredientDto> CreateAsync(Guid userId, CreateIngredientDto ingredient, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ruft eine globale Zutat anhand ihres Namens ab. Die Benutzer-ID wird ausschließlich zur Prüfung eines gültigen Kontos benötigt.
    /// </summary>
    /// <param name="userId">ID eines vorhandenen Benutzerkontos.</param>
    /// <param name="name">Name der gesuchten Zutat.</param>
    /// <param name="cancellationToken">Token zum Abbrechen des Vorgangs.</param>
    /// <returns>Die gefundene Zutat oder <see langword="null"/>, wenn keine Zutat mit diesem Namen existiert.</returns>
    /// <exception cref="KeyNotFoundException">Das Benutzerkonto wurde nicht gefunden.</exception>
    Task<IngredientDto?> GetByNameAsync(Guid userId, string name, CancellationToken cancellationToken = default);
}
