namespace RecipeManagement.Library.Exceptions;

/// <summary>Wird ausgelöst, wenn der Zugriff auf ein Rezept oder eine Kategorie verweigert wird.</summary>
public sealed class AccessDeniedException(string message) : UnauthorizedAccessException(message);
