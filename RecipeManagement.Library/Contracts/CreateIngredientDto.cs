namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die Eingabedaten zum Erstellen einer Zutat.</summary>
public sealed record CreateIngredientDto
{
    /// <summary>Ruft den Namen der Zutat ab.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Ruft die Beschreibung der Zutat ab.</summary>
    public string Description { get; init; } = string.Empty;
}
