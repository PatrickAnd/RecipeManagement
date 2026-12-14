using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Services.Security;
using RecipeManagement.Library.Services.Validation;

namespace RecipeManagement.Library.Persistence;

internal class DatabaseInitializer(
    RecipeDbContext context,
    IPasswordValidator passwordValidator,
    IPasswordHasher passwordHasher) : IDatabaseInitializer
{
    /// <inheritdoc />
    public async Task<bool> RequiresAdminPasswordAsync(CancellationToken token = default)
    {
        var adminAccount = await MigrateAndFindAdminAsync(token);
        return adminAccount is not { HasPassword: true };
    }

    /// <inheritdoc />
    public async Task InitializeAsync(string? adminPassword = null, CancellationToken token = default)
    {
        var adminAccount = await MigrateAndFindAdminAsync(token);

        if (adminAccount == null)
        {
            adminAccount = new User(SystemAccount.Username, HashAdminPassword(adminPassword));
            adminAccount.MarkAsSystemAccount();
            context.Users.Add(adminAccount);
        }
        else
        {
            if (!adminAccount.IsSystemAccount)
                adminAccount.MarkAsSystemAccount();

            if (!adminAccount.HasPassword)
                adminAccount.ChangePasswordHash(HashAdminPassword(adminPassword));
        }

        await context.SaveChangesAsync(token);
    }

    private async Task<User?> MigrateAndFindAdminAsync(CancellationToken token)
    {
        await context.Database.MigrateAsync(token);
        return await context.Users.FirstOrDefaultAsync(user => user.Username == SystemAccount.Username, token);
    }

    private string HashAdminPassword(string? adminPassword) =>
        adminPassword is null
            ? throw new InvalidOperationException("The system account needs an initial password, but none was given.")
            : passwordHasher.Hash(passwordValidator.Normalize(adminPassword));
}
