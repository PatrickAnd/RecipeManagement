namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die Eingabedaten einer Zutat in einem Rezept.</summary>
public class CreateRecipeIngredientDto : RecipeIngredientBaseDto
{
    /// <summary>Ruft die ID der Zutat ab.</summary>
    public Guid Ingredient { get; init; }
}
