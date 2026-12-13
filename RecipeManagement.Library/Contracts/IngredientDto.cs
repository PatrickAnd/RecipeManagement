namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die Eingabe- oder Ergebnisdaten einer Zutat.</summary>
public class IngredientDto : CreateIngredientDto
{
    /// <summary>Ruft die eindeutige ID der Zutat ab.</summary>
    public Guid Id { get; internal set; }
}
