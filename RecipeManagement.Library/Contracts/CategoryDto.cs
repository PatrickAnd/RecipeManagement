namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die zurückgegebenen Daten einer Kategorie.</summary>
public sealed record CategoryDto
{
    /// <summary>Ruft die eindeutige ID der Kategorie ab.</summary>
    public Guid Id { get; init; }

    /// <summary>Ruft den Namen der Kategorie ab.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Ruft die Beschreibung der Kategorie ab.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Ruft den Benutzer ab, der die Kategorie angelegt hat und sie ändern und löschen darf.</summary>
    public UserDto Owner { get; init; } = null!;
}
