namespace RecipeManagement.Library.Services.Security;

internal interface IPasswordHasher
{
    /// <summary>Erzeugt einen Hash mit zufälligem Salt. Derselbe Klartext ergibt daher jedes Mal einen anderen Hash.</summary>
    string Hash(string password);

    /// <summary>
    /// Prüft, ob <paramref name="password"/> zu <paramref name="passwordHash"/> passt. Ein leerer oder ungültiger Hash
    /// passt zu keinem Passwort.
    /// </summary>
    bool Verify(string password, string passwordHash);
}
