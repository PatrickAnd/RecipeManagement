namespace RecipeManagement.Library.Exceptions;

public sealed class NameConflictException(string message) : InvalidOperationException(message);
