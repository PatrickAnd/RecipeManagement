namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die Eingabedaten einer Zutat in einem Rezept.</summary>
public sealed record CreateRecipeIngredientDto
{
    /// <summary>Ruft die ID der Zutat ab.</summary>
    public Guid Ingredient { get; init; }

    /// <summary>Ruft die Menge der Zutat ab.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Ruft die Einheit der Menge ab.</summary>
    public UnitDto Unit { get; init; }
}
