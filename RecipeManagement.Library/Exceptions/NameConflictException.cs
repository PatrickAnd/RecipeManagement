namespace RecipeManagement.Library.Exceptions;

/// <summary>Wird ausgelöst, wenn ein global eindeutiger Name bereits vergeben ist.</summary>
public sealed class NameConflictException(string message, Exception? innerException = null)
    : RecipeManagementException(message, innerException);
