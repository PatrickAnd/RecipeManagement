namespace RecipeManagement.Library.Contracts;

/// <summary>
/// Nachweis einer erfolgreichen Anmeldung. Instanzen erzeugt nur <see cref="IUserService.AuthenticateAsync"/>; alle
/// Vorgänge eines angemeldeten Kontos erwarten diesen Typ statt einer frei wählbaren Benutzer-ID. Wer eine ID kennt,
/// etwa aus <see cref="IUserService.GetAllAsync"/>, kann damit also nicht im Namen dieses Kontos handeln.
/// </summary>
public sealed class AuthenticatedUser
{
    internal AuthenticatedUser(Guid id, string username)
    {
        Id = id;
        Username = username;
    }

    /// <summary>Ruft die ID des angemeldeten Benutzers ab.</summary>
    public Guid Id { get; }

    /// <summary>Ruft den Benutzernamen des angemeldeten Benutzers ab.</summary>
    public string Username { get; }
}
