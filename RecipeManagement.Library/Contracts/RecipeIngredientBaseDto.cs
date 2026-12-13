namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die gemeinsamen Mengenangaben einer Rezeptzutat.</summary>
public abstract class RecipeIngredientBaseDto
{
    /// <summary>Ruft die Menge der Zutat ab.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Ruft die Einheit der Menge ab.</summary>
    public UnitDto Unit { get; init; }
}
