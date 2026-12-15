namespace RecipeManagement.Library.Domain;

internal static class SystemAccount
{
    internal const string Username = "admin";

    /// <summary>Prüft unabhängig von der Groß- und Kleinschreibung, ob ein Benutzername für das Systemkonto reserviert ist.</summary>
    internal static bool IsReserved(string username) =>
        string.Equals(username, Username, StringComparison.OrdinalIgnoreCase);
}
