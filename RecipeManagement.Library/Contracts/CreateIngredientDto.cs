namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die Eingabedaten zum Erstellen einer Zutat.</summary>
public class CreateIngredientDto
{
    /// <summary>Ruft den Namen der Zutat ab oder legt ihn fest.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Ruft die Beschreibung der Zutat ab oder legt sie fest.</summary>
    public string Description { get; set; } = string.Empty;
}
