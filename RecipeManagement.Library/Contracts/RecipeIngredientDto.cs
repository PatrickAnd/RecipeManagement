namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die zurückgegebenen Daten einer Rezeptzutat.</summary>
public class RecipeIngredientDto : RecipeIngredientBaseDto
{
    /// <summary>Ruft die Zutat mit ihren Daten ab.</summary>
    public IngredientDto Ingredient { get; init; } = null!;
}
