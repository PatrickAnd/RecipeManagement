using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RecipeManagement.Console.Interaction;
using RecipeManagement.Console.Menus;
using RecipeManagement.Library;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Console;

internal sealed class ConsoleApp(IServiceScopeFactory scopes, ConsolePrompt prompt, Menu menu, Session session)
{
    public async Task RunAsync()
    {
        prompt.WriteLine("Rezeptverwaltung – Konsole");
        if (!await InitializeDatabaseAsync() || !await LogInAsync())
            return;

        await menu.ShowAsync("Bereich", "Beenden",
        [
            new MenuItem("Zutaten", () => menu.ShowAsync("Zutatenoption", IngredientMenu.Actions)),
            new MenuItem("Kategorien", () => menu.ShowAsync("Kategorienoption", CategoryMenu.Actions)),
            new MenuItem("Rezepte", () => menu.ShowAsync("Rezeptoption", RecipeMenu.Actions)),
            new MenuItem("Admin", () => menu.ShowAsync("Adminoption", AdminMenu.Actions))
        ]);
    }

    private async Task<bool> InitializeDatabaseAsync()
    {
        await using var scope = scopes.CreateAsyncScope();
        var initializer = scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>();
        try
        {
            if (await initializer.RequiresAdminPasswordAsync())
                return await SetUpAdminAsync(initializer);

            await initializer.InitializeAsync();
            return true;
        }
        catch (Exception exception) when (exception is InvalidOperationException or OptionsValidationException)
        {
            prompt.WriteLine($"Die Datenbank konnte nicht initialisiert werden: {exception.Message}");
            return false;
        }
    }

    /// <summary>
    /// Fragt das Anfangspasswort des Kontos <c>admin</c> ab, bis es zweimal gleich eingegeben wurde und die Bibliothek
    /// es akzeptiert. Eine leere Eingabe bricht die Einrichtung ab.
    /// </summary>
    private async Task<bool> SetUpAdminAsync(IDatabaseInitializer initializer)
    {
        prompt.WriteLine("Ersteinrichtung: Bitte ein Passwort für das Konto 'admin' festlegen.");
        while (true)
        {
            var password = prompt.ReadPassword("Admin-Passwort: ");
            if (password.Length == 0)
            {
                prompt.WriteLine("Die Einrichtung wurde abgebrochen.");
                return false;
            }

            if (prompt.ReadPassword("Passwort wiederholen: ") != password)
            {
                prompt.WriteLine("Die Passwörter stimmen nicht überein.");
                continue;
            }

            try
            {
                await initializer.InitializeAsync(password);
                prompt.WriteLine("Das Konto 'admin' wurde eingerichtet.");
                return true;
            }
            catch (ArgumentException exception)
            {
                prompt.WriteLine($"Das Passwort ist ungültig: {exception.Message}");
            }
        }
    }

    private async Task<bool> LogInAsync()
    {
        var username = prompt.ReadText("Benutzername: ");
        var password = prompt.ReadPassword("Passwort: ");

        await using var scope = scopes.CreateAsyncScope();
        try
        {
            session.LogIn(await scope.ServiceProvider.GetRequiredService<IUserService>()
                .AuthenticateAsync(username, password));
        }
        catch (AuthenticationFailedException exception)
        {
            prompt.WriteLine($"Anmeldung fehlgeschlagen: {exception.Message}");
            return false;
        }

        prompt.WriteLine($"Angemeldet als {session.User.Username}");
        return true;
    }
}
