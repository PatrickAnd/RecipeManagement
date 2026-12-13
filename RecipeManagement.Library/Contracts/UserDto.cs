namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die zurückgegebenen Daten eines Benutzers.</summary>
public sealed record UserDto
{
    /// <summary>Ruft die eindeutige ID des Benutzers ab.</summary>
    public Guid Id { get; init; }

    /// <summary>Ruft den Benutzernamen ab.</summary>
    public string Username { get; init; } = string.Empty;
}
