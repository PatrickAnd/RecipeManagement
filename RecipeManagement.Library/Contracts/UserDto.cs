namespace RecipeManagement.Library.Contracts;

/// <summary>Enthält die zurückgegebenen Daten eines Benutzers.</summary>
public class UserDto
{
    /// <summary>Ruft die eindeutige ID des Benutzers ab.</summary>
    public Guid Id { get; internal set; }

    /// <summary>Ruft den Benutzernamen ab.</summary>
    public string Username { get; internal set; } = string.Empty;
}
