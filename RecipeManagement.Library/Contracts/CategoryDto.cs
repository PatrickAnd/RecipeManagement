namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die zurückgegebenen Daten einer Kategorie.</summary>
public class CategoryDto : CreateCategoryDto
{
    /// <summary>Ruft die eindeutige ID der Kategorie ab.</summary>
    public Guid Id { get; internal set; }
}
