using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RecipeManagement.Console.Interaction;
using RecipeManagement.Console.Menus;
using RecipeManagement.Library;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Console;

internal sealed class ConsoleApp(IServiceScopeFactory scopes, Menu menu, Session session)
{
    public async Task RunAsync()
    {
        ConsolePrompt.WriteLine("Rezeptverwaltung – Konsole");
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
            ConsolePrompt.WriteLine($"Die Datenbank konnte nicht initialisiert werden: {exception.Message}");
            return false;
        }
    }

    /// <summary>Eine leere Eingabe bricht die Einrichtung ab.</summary>
    private static async Task<bool> SetUpAdminAsync(IDatabaseInitializer initializer)
    {
        ConsolePrompt.WriteLine("Ersteinrichtung: Bitte ein Passwort für das Konto 'admin' festlegen.");
        while (true)
        {
            var password = ConsolePrompt.ReadPassword("Admin-Passwort: ");
            if (password.Length == 0)
            {
                ConsolePrompt.WriteLine("Die Einrichtung wurde abgebrochen.");
                return false;
            }

            if (ConsolePrompt.ReadPassword("Passwort wiederholen: ") != password)
            {
                ConsolePrompt.WriteLine("Die Passwörter stimmen nicht überein.");
                continue;
            }

            try
            {
                await initializer.InitializeAsync(password);
                ConsolePrompt.WriteLine("Das Konto 'admin' wurde eingerichtet.");
                return true;
            }
            catch (ArgumentException exception)
            {
                ConsolePrompt.WriteLine($"Das Passwort ist ungültig: {exception.Message}");
            }
        }
    }

    private async Task<bool> LogInAsync()
    {
        var username = ConsolePrompt.ReadText("Benutzername: ");
        var password = ConsolePrompt.ReadPassword("Passwort: ");

        await using var scope = scopes.CreateAsyncScope();
        try
        {
            session.LogIn(await scope.ServiceProvider.GetRequiredService<IUserService>()
                .AuthenticateAsync(username, password));
        }
        catch (AuthenticationFailedException exception)
        {
            ConsolePrompt.WriteLine($"Anmeldung fehlgeschlagen: {exception.Message}");
            return false;
        }

        ConsolePrompt.WriteLine($"Angemeldet als {session.User.Username}");
        return true;
    }
}
