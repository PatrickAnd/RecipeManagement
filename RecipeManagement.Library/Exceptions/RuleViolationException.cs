namespace RecipeManagement.Library.Exceptions;

/// <summary>
/// Wird ausgelöst, wenn eine Geschäftsregel die Aktion verbietet, 
/// zum Beispiel beim Löschen einer verwendeten Kategorie oder des Systemkontos.
/// </summary>
public sealed class RuleViolationException(string message, Exception? innerException = null)
    : RecipeManagementException(message, innerException);
