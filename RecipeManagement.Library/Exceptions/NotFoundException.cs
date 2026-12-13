namespace RecipeManagement.Library.Exceptions;

/// <summary>Wird ausgelöst, wenn ein Benutzer, Rezept, eine Kategorie oder Zutat nicht gefunden wurde oder dem Benutzer nicht gehört.</summary>
public sealed class NotFoundException(string message) : RecipeManagementException(message);
