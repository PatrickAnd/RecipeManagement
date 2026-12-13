namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die Eingabedaten zum Erstellen oder Ändern einer Kategorie.</summary>
public sealed record CreateCategoryDto
{
    /// <summary>Ruft den Namen der Kategorie ab.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Ruft die Beschreibung der Kategorie ab.</summary>
    public string Description { get; init; } = string.Empty;
}
