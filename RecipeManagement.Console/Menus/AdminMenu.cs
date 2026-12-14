using RecipeManagement.Console.Interaction;
using RecipeManagement.Library;

namespace RecipeManagement.Console.Menus;

internal sealed class AdminMenu(IUserService users, ConsolePrompt prompt, Session session)
{
    public static IReadOnlyList<MenuAction<AdminMenu>> Actions { get; } =
    [
        new("Benutzer hinzufügen", "Benutzer konnte nicht angelegt werden", menu => menu.CreateUserAsync()),
        new("Benutzer löschen", "Benutzer konnte nicht gelöscht werden", menu => menu.DeleteUserAsync()),
        new("Eigenes Passwort ändern", "Passwort konnte nicht geändert werden", menu => menu.ChangePasswordAsync())
    ];

    private async Task CreateUserAsync()
    {
        var username = prompt.ReadText("Neuer Benutzername: ");
        var password = prompt.ReadPassword("Passwort: ");
        var user = await users.CreateAsync(session.User, username, password);
        prompt.WriteLine($"Benutzer '{user.Username}' wurde angelegt.");
    }

    private async Task DeleteUserAsync()
    {
        var all = await users.GetAllAsync(session.User);
        var target = prompt.Choose(all, "Zu löschenden Benutzer", u => u.Username);
        if (target is null)
            return;

        await users.DeleteAsync(session.User, target.Id);
        prompt.WriteLine($"Benutzer '{target.Username}' wurde gelöscht.");

        if (target.Id == session.User.Id)
        {
            prompt.WriteLine("Das eigene Benutzerkonto wurde gelöscht. Die Anwendung wird beendet.");
            session.End();
        }
    }

    private async Task ChangePasswordAsync()
    {
        var currentPassword = prompt.ReadPassword("Aktuelles Passwort: ");
        var newPassword = prompt.ReadPassword("Neues Passwort: ");
        await users.ChangePasswordAsync(session.User, currentPassword, newPassword);
        prompt.WriteLine("Das Passwort wurde geändert.");
    }
}
