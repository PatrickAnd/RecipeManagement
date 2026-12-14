using Microsoft.Extensions.DependencyInjection;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Console.Interaction;

/// <summary>Ein Menüeintrag, der beim Auswählen <see cref="RunAsync"/> ausführt.</summary>
internal sealed record MenuItem(string Label, Func<Task> RunAsync);

/// <summary>Ein Menüeintrag, der eine Aktion der Menüklasse <typeparamref name="TMenu"/> ausführt.</summary>
internal sealed record MenuAction<TMenu>(string Label, string FailureMessage, Func<TMenu, Task> RunAsync);

/// <summary>
/// Zeigt Menüs an und führt jede gewählte Aktion in einem eigenen DI-Scope aus. Erwartete Fehler der Bibliothek werden
/// mit der Fehlermeldung des Eintrags angezeigt. Das Ende der Eingabe gilt als „Zurück“.
/// </summary>
internal sealed class Menu(ConsolePrompt prompt, IServiceScopeFactory scopes, Session session)
{
    public Task ShowAsync<TMenu>(string title, IReadOnlyList<MenuAction<TMenu>> actions) where TMenu : notnull =>
        ShowAsync(title, "Zurück zum Hauptmenü",
            [.. actions.Select(action => new MenuItem(action.Label, () => RunInScopeAsync(action)))]);

    public async Task ShowAsync(string title, string backLabel, IReadOnlyList<MenuItem> items)
    {
        while (!session.HasEnded)
        {
            prompt.WriteLine();
            for (var index = 0; index < items.Count; index++)
                prompt.WriteLine($"{index + 1}. {items[index].Label}");
            prompt.WriteLine($"0. {backLabel}");

            var choice = prompt.ReadLine($"{title} auswählen: ");
            if (choice is null or "0")
                return;

            if (prompt.TryParseIndex(choice, items.Count, out var chosen))
                await items[chosen].RunAsync();
            else
                prompt.WriteLine("Bitte eine angezeigte Option auswählen.");
        }
    }

    private async Task RunInScopeAsync<TMenu>(MenuAction<TMenu> action) where TMenu : notnull
    {
        await using var scope = scopes.CreateAsyncScope();
        try
        {
            await action.RunAsync(scope.ServiceProvider.GetRequiredService<TMenu>());
        }
        catch (Exception exception) when (exception is RecipeManagementException or ArgumentException)
        {
            prompt.WriteLine($"{action.FailureMessage}: {exception.Message}");
        }
    }
}
