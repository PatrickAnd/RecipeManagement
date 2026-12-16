using Microsoft.Extensions.DependencyInjection;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Console.Interaction;

internal sealed record MenuItem(string Label, Func<Task> RunAsync);

internal sealed record MenuAction<TMenu>(string Label, string FailureMessage, Func<TMenu, Task> RunAsync);

/// <summary>Führt jede Aktion in einem eigenen DI-Scope aus; das Ende der Eingabe gilt als „Zurück“.</summary>
internal sealed class Menu(IServiceScopeFactory scopes, Session session)
{
    public Task ShowAsync<TMenu>(string title, IReadOnlyList<MenuAction<TMenu>> actions) where TMenu : notnull =>
        ShowAsync(title, "Zurück zum Hauptmenü",
            [.. actions.Select(action => new MenuItem(action.Label, () => RunInScopeAsync(action)))]);

    public async Task ShowAsync(string title, string backLabel, IReadOnlyList<MenuItem> items)
    {
        while (!session.HasEnded)
        {
            ConsolePrompt.WriteLine();
            for (var index = 0; index < items.Count; index++)
                ConsolePrompt.WriteLine($"{index + 1}. {items[index].Label}");
            ConsolePrompt.WriteLine($"0. {backLabel}");

            var choice = ConsolePrompt.ReadLine($"{title} auswählen: ");
            if (choice is null or "0")
                return;

            if (ConsolePrompt.TryParseIndex(choice, items.Count, out var chosen))
                await items[chosen].RunAsync();
            else
                ConsolePrompt.WriteLine("Bitte eine angezeigte Option auswählen.");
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
            ConsolePrompt.WriteLine($"{action.FailureMessage}: {exception.Message}");
        }
    }
}
