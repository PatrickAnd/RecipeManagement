namespace RecipeManagement.Library;

/// <summary>Stellt die Initialisierung der Bibliotheksdatenbank bereit.</summary>
public interface IDatabaseInitializer
{
    /// <summary>
    /// Wendet ausstehende Datenbankmigrationen an und gibt zurück, ob das Systemkonto <c>admin</c> noch ein Passwort
    /// braucht. Das ist der Fall, wenn das Konto noch nicht existiert oder noch kein Passwort hat; dann muss
    /// <see cref="InitializeAsync"/> mit einem Passwort aufgerufen werden.
    /// </summary>
    /// <param name="token">Token zum Abbrechen der Prüfung.</param>
    Task<bool> RequiresAdminPasswordAsync(CancellationToken token = default);

    /// <summary>
    /// Wendet ausstehende Datenbankmigrationen an und richtet das geschützte Systemkonto <c>admin</c> ein. Braucht das
    /// Konto ein Passwort (siehe <see cref="RequiresAdminPasswordAsync"/>), erhält es <paramref name="adminPassword"/>;
    /// sonst wird <paramref name="adminPassword"/> ignoriert und ein vorhandenes Passwort nie überschrieben.
    /// </summary>
    /// <param name="adminPassword">Anfangspasswort des Systemkontos; nur bei der Ersteinrichtung erforderlich.</param>
    /// <param name="token">Token zum Abbrechen der Initialisierung.</param>
    /// <exception cref="InvalidOperationException">
    /// Das Systemkonto braucht ein Passwort, aber <paramref name="adminPassword"/> ist <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Das Systemkonto braucht ein Passwort, aber <paramref name="adminPassword"/> erfüllt die Passwortregeln nicht.
    /// </exception>
    Task InitializeAsync(string? adminPassword = null, CancellationToken token = default);
}
