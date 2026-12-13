namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die zurückgegebenen Daten eines Rezepts.</summary>
public class RecipeDto : RecipeBaseDto
{
    /// <summary>Ruft die eindeutige ID des Rezepts ab.</summary>
    public Guid Id { get; internal set; }

    /// <summary>Ruft die Zutaten mit Mengen und Einheiten des Rezepts ab.</summary>
    public IReadOnlyList<RecipeIngredientDto> RecipeIngredients { get; init; } = [];

    /// <summary>Ruft die Kategorien des Rezepts ab.</summary>
    public IReadOnlyList<CategoryDto> Categories { get; init; } = [];
}
