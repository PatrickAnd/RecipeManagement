using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Console;

internal sealed class Session
{
    private AuthenticatedUser? _user;

    public AuthenticatedUser User => _user ?? throw new InvalidOperationException("No user is logged in.");

    public bool HasEnded { get; private set; }

    public void LogIn(AuthenticatedUser user) => _user = user;

    public void End() => HasEnded = true;
}
