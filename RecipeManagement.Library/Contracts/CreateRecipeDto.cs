namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die Eingabedaten zum Erstellen oder Ändern eines Rezepts.</summary>
public sealed record CreateRecipeDto
{
    /// <summary>Ruft den Namen des Rezepts ab.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Ruft die Beschreibung des Rezepts ab.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Ruft die geordneten Zubereitungsschritte des Rezepts ab.</summary>
    public IReadOnlyList<string> PreparationSteps { get; init; } = [];

    /// <summary>Ruft die Zutaten, Mengen und Einheiten des Rezepts ab.</summary>
    /// <remarks>Jede Zutat darf nur einmal vorkommen; andernfalls wird eine <see cref="ArgumentException"/> ausgelöst.</remarks>
    public IReadOnlyList<CreateRecipeIngredientDto> RecipeIngredients { get; init; } = [];

    /// <summary>Ruft die IDs der Kategorien des Rezepts ab.</summary>
    /// <remarks>Mehrfach angegebene IDs werden zusammengeführt; das Rezept ist jeder Kategorie nur einmal zugeordnet.</remarks>
    public IReadOnlyList<Guid> Categories { get; init; } = [];
}
