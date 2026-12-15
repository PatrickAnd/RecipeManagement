namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die zurückgegebenen Daten eines Rezepts.</summary>
public sealed record RecipeDto
{
    /// <summary>Ruft die eindeutige ID des Rezepts ab.</summary>
    public Guid Id { get; init; }

    /// <summary>Ruft den Namen des Rezepts ab.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Ruft die Beschreibung des Rezepts ab.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Ruft die geordneten Zubereitungsschritte des Rezepts ab.</summary>
    public IReadOnlyList<string> PreparationSteps { get; init; } = [];

    /// <summary>Ruft die Zutaten mit Mengen und Einheiten des Rezepts ab.</summary>
    public IReadOnlyList<RecipeIngredientDto> RecipeIngredients { get; init; } = [];

    /// <summary>Ruft die Kategorien des Rezepts ab.</summary>
    public IReadOnlyList<CategoryDto> Categories { get; init; } = [];

    /// <summary>Ruft den Benutzer ab, der das Rezept angelegt hat und es ändern und löschen darf.</summary>
    public UserDto Owner { get; init; } = null!;
}
