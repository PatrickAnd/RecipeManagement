namespace RecipeManagement.Library;

/// <summary>Enthält die Konfiguration der Rezeptverwaltungsbibliothek.</summary>
public class RecipeManagementOptions
{
    /// <summary>Ruft die SQLite-Verbindungszeichenfolge ab oder legt sie fest.</summary>
    public string ConnectionString { get; set; } = string.Empty;
}
