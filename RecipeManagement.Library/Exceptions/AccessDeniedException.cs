namespace RecipeManagement.Library.Exceptions;

public sealed class AccessDeniedException(string message) : UnauthorizedAccessException(message);
