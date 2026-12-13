namespace RecipeManagement.Library;

/// <summary>Stellt die Initialisierung der Bibliotheksdatenbank bereit.</summary>
public interface IDatabaseInitializer
{
    /// <summary>Wendet ausstehende Datenbankmigrationen an.</summary>
    /// <param name="token">Token zum Abbrechen der Initialisierung.</param>
    Task InitializeAsync(CancellationToken token = default);
}
