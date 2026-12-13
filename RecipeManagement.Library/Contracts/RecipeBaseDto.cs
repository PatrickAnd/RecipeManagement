namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die gemeinsamen Daten eines Rezepts.</summary>
public abstract class RecipeBaseDto
{
    /// <summary>Ruft den Namen des Rezepts ab oder legt ihn fest.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Ruft die Beschreibung des Rezepts ab oder legt sie fest.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Ruft die geordneten Zubereitungsschritte des Rezepts ab.</summary>
    public IReadOnlyList<string> PreparationSteps { get; init; } = [];
}
