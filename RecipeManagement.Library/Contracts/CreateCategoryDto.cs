namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die Eingabedaten zum Erstellen oder Ändern einer Kategorie.</summary>
public class CreateCategoryDto
{
    /// <summary>Ruft den Namen der Kategorie ab oder legt ihn fest.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Ruft die Beschreibung der Kategorie ab oder legt sie fest.</summary>
    public string Description { get; set; } = string.Empty;
}
