namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die Eingabedaten zum Erstellen oder Ändern eines Rezepts.</summary>
public class CreateRecipeDto : RecipeBaseDto
{
    /// <summary>Ruft die Zutaten, Mengen und Einheiten des Rezepts ab.</summary>
    public IReadOnlyList<CreateRecipeIngredientDto> RecipeIngredients { get; init; } = [];

    /// <summary>Ruft die IDs der Kategorien des Rezepts ab.</summary>
    public IReadOnlyList<Guid> Categories { get; init; } = [];
}
