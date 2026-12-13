namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die zurückgegebenen Daten einer Zutat.</summary>
public sealed record IngredientDto
{
    /// <summary>Ruft die eindeutige ID der Zutat ab.</summary>
    public Guid Id { get; init; }

    /// <summary>Ruft den Namen der Zutat ab.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Ruft die Beschreibung der Zutat ab.</summary>
    public string Description { get; init; } = string.Empty;
}
