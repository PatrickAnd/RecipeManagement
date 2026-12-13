namespace RecipeManagement.Library;

/// <summary>Stellt die Initialisierung der Bibliotheksdatenbank bereit.</summary>
public interface IDatabaseInitializer
{
    /// <summary>Wendet ausstehende Datenbankmigrationen an.</summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
