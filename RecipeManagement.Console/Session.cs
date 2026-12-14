using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Console;

/// <summary>Hält das angemeldete Benutzerkonto und ob die Anwendung beendet werden soll.</summary>
internal sealed class Session
{
    private UserDto? _user;

    public UserDto User => _user ?? throw new InvalidOperationException("No user is logged in.");

    public Guid UserId => User.Id;

    public bool HasEnded { get; private set; }

    public void LogIn(UserDto user) => _user = user;

    public void End() => HasEnded = true;
}
