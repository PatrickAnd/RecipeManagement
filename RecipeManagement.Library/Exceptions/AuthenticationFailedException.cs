namespace RecipeManagement.Library.Exceptions;

/// <summary>
/// Wird ausgelöst, wenn Benutzername und Passwort nicht zu einem registrierten Konto passen oder
/// das aktuelle Passwort falsch ist.
/// </summary>
public sealed class AuthenticationFailedException(string message) : RecipeManagementException(message);
