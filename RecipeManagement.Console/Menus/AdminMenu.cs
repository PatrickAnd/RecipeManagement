using RecipeManagement.Console.Interaction;
using RecipeManagement.Library;

namespace RecipeManagement.Console.Menus;

internal sealed class AdminMenu(IUserService users, Session session)
{
    public static IReadOnlyList<MenuAction<AdminMenu>> Actions { get; } =
    [
        new("Benutzer hinzufügen", "Benutzer konnte nicht angelegt werden", menu => menu.CreateUserAsync()),
        new("Benutzer löschen", "Benutzer konnte nicht gelöscht werden", menu => menu.DeleteUserAsync()),
        new("Eigenes Passwort ändern", "Passwort konnte nicht geändert werden", menu => menu.ChangePasswordAsync())
    ];

    private async Task CreateUserAsync()
    {
        var username = ConsolePrompt.ReadText("Neuer Benutzername: ");
        var password = ConsolePrompt.ReadPassword("Passwort: ");
        var user = await users.CreateAsync(session.User, username, password);
        ConsolePrompt.WriteLine($"Benutzer '{user.Username}' wurde angelegt.");
    }

    private async Task DeleteUserAsync()
    {
        var all = await users.GetAllAsync(session.User);
        var target = ConsolePrompt.Choose(all, "Zu löschenden Benutzer", u => u.Username);
        if (target is null)
            return;

        await users.DeleteAsync(session.User, target.Id);
        ConsolePrompt.WriteLine($"Benutzer '{target.Username}' wurde gelöscht.");

        if (target.Id == session.User.Id)
        {
            ConsolePrompt.WriteLine("Das eigene Benutzerkonto wurde gelöscht. Die Anwendung wird beendet.");
            session.End();
        }
    }

    private async Task ChangePasswordAsync()
    {
        var currentPassword = ConsolePrompt.ReadPassword("Aktuelles Passwort: ");
        var newPassword = ConsolePrompt.ReadPassword("Neues Passwort: ");
        await users.ChangePasswordAsync(session.User, currentPassword, newPassword);
        ConsolePrompt.WriteLine("Das Passwort wurde geändert.");
    }
}
