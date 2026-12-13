namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die Eingabedaten zum Erstellen oder Ändern eines Rezepts.</summary>
public class CreateRecipeDto : RecipeBaseDto
{
    /// <summary>Ruft die Zutaten, Mengen und Einheiten des Rezepts ab.</summary>
    /// <remarks>Jede Zutat darf nur einmal vorkommen; andernfalls wird eine <see cref="ArgumentException"/> ausgelöst.</remarks>
    public IReadOnlyList<CreateRecipeIngredientDto> RecipeIngredients { get; init; } = [];

    /// <summary>Ruft die IDs der Kategorien des Rezepts ab.</summary>
    /// <remarks>Mehrfach angegebene IDs werden zusammengeführt; das Rezept ist jeder Kategorie nur einmal zugeordnet.</remarks>
    public IReadOnlyList<Guid> Categories { get; init; } = [];
}
