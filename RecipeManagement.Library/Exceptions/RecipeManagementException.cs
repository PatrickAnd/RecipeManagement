namespace RecipeManagement.Library.Exceptions;

/// <summary> Basisklasse aller fachlichen Ausnahmen der Bibliothek. </summary>
public abstract class RecipeManagementException(string message, Exception? innerException = null)
    : Exception(message, innerException);
