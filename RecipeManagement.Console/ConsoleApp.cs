using Microsoft.Extensions.DependencyInjection;
using RecipeManagement.Console.Interaction;
using RecipeManagement.Console.Menus;
using RecipeManagement.Library;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Console;

/// <summary>Initialisiert die Datenbank, meldet den Benutzer an und zeigt das Hauptmenü.</summary>
internal sealed class ConsoleApp(IServiceScopeFactory scopes, ConsolePrompt prompt, Menu menu, Session session)
{
    public async Task RunAsync()
    {
        await using (var scope = scopes.CreateAsyncScope())
            await scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>().InitializeAsync();

        prompt.WriteLine("Rezeptverwaltung – Konsole");
        if (!await LogInAsync())
            return;

        await menu.ShowAsync("Bereich", "Beenden",
        [
            new MenuItem("Zutaten", () => menu.ShowAsync("Zutatenoption", IngredientMenu.Actions)),
            new MenuItem("Kategorien", () => menu.ShowAsync("Kategorienoption", CategoryMenu.Actions)),
            new MenuItem("Rezepte", () => menu.ShowAsync("Rezeptoption", RecipeMenu.Actions)),
            new MenuItem("Admin", () => menu.ShowAsync("Adminoption", AdminMenu.Actions))
        ]);
    }

    private async Task<bool> LogInAsync()
    {
        var username = prompt.ReadText("Benutzername: ");

        await using var scope = scopes.CreateAsyncScope();
        try
        {
            session.LogIn(await scope.ServiceProvider.GetRequiredService<IUserService>().GetByUsernameAsync(username));
        }
        catch (NotFoundException)
        {
            prompt.WriteLine($"Benutzer '{username}' ist nicht registriert. Zugriff verweigert.");
            return false;
        }

        prompt.WriteLine($"Angemeldet als {session.User.Username}");
        return true;
    }
}
