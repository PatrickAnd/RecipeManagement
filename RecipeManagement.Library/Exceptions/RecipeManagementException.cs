namespace RecipeManagement.Library.Exceptions;

/// <summary>
/// Basisklasse aller fachlichen Ausnahmen der Bibliothek. Aufrufer können damit alle erwarteten Fehler gemeinsam
/// abfangen; andere Ausnahmen weisen auf einen Programm- oder Infrastrukturfehler hin.
/// </summary>
public abstract class RecipeManagementException(string message, Exception? innerException = null)
    : Exception(message, innerException);
