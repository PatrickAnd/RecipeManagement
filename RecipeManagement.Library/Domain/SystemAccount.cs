namespace RecipeManagement.Library.Domain;

internal static class SystemAccount
{
    /// <summary>
    /// Benutzername des Systemkontos. Über <see cref="IUserService.CreateAsync"/> kann dieser Name nicht registriert werden.
    /// </summary>
    internal const string Username = "admin";

    /// <summary>Prüft unabhängig von der Groß- und Kleinschreibung, ob ein Benutzername für das Systemkonto reserviert ist.</summary>
    internal static bool IsReserved(string username) =>
        string.Equals(username, Username, StringComparison.OrdinalIgnoreCase);
}
