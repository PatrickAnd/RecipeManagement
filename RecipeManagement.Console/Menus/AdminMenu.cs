using RecipeManagement.Console.Interaction;
using RecipeManagement.Library;

namespace RecipeManagement.Console.Menus;

/// <summary>Menü der Benutzerverwaltung: Benutzer anlegen und löschen.</summary>
internal sealed class AdminMenu(IUserService users, ConsolePrompt prompt, Session session)
{
    public static IReadOnlyList<MenuAction<AdminMenu>> Actions { get; } =
    [
        new("Benutzer hinzufügen", "Benutzer konnte nicht angelegt werden", menu => menu.CreateUserAsync()),
        new("Benutzer löschen", "Benutzer konnte nicht gelöscht werden", menu => menu.DeleteUserAsync())
    ];

    private async Task CreateUserAsync()
    {
        var username = prompt.ReadText("Neuer Benutzername: ");
        var user = await users.CreateAsync(username);
        prompt.WriteLine($"Benutzer '{user.Username}' wurde angelegt.");
    }

    private async Task DeleteUserAsync()
    {
        var all = await users.GetAllAsync(session.UserId);
        var target = prompt.Choose(all, "Zu löschenden Benutzer", u => u.Username);
        if (target is null)
            return;

        await users.DeleteAsync(session.UserId, target.Id);
        prompt.WriteLine($"Benutzer '{target.Username}' wurde gelöscht.");

        if (target.Id == session.UserId)
        {
            prompt.WriteLine("Das eigene Benutzerkonto wurde gelöscht. Die Anwendung wird beendet.");
            session.End();
        }
    }
}
