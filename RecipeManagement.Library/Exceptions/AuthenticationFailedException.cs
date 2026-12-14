namespace RecipeManagement.Library.Exceptions;

/// <summary>
/// Wird ausgelöst, wenn Benutzername und Passwort nicht zu einem registrierten Konto passen oder das aktuelle Passwort
/// falsch ist. Bei der Anmeldung lautet die Meldung für einen unbekannten Namen und ein falsches Passwort gleich, damit
/// sich nicht erkennen lässt, welche Benutzernamen existieren.
/// </summary>
public sealed class AuthenticationFailedException(string message) : RecipeManagementException(message);
