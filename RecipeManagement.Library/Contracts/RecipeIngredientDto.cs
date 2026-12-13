namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die zurückgegebenen Daten einer Rezeptzutat.</summary>
public sealed record RecipeIngredientDto
{
    /// <summary>Ruft die Zutat mit ihren Daten ab.</summary>
    public IngredientDto Ingredient { get; init; } = null!;

    /// <summary>Ruft die Menge der Zutat ab.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Ruft die Einheit der Menge ab.</summary>
    public UnitDto Unit { get; init; }
}
