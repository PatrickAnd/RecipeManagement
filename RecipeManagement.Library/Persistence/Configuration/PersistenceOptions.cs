namespace RecipeManagement.Library.Persistence.Configuration;

/// <summary>Enthält die Konfiguration für die Datenbankpersistenz.</summary>
public class PersistenceOptions
{
    /// <summary>Ruft die SQLite-Verbindungszeichenfolge ab oder legt sie fest.</summary>
    public string ConnectionString { get; set; } = string.Empty;
}
