using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Logging;
using RecipeManagement.Library.Services.Security;
using RecipeManagement.Library.Services.Validation;

namespace RecipeManagement.Library.Persistence;

internal class DatabaseInitializer(RecipeDbContext context,
    IPasswordValidator passwordValidator,
    IPasswordHasher passwordHasher,
    ILogger<DatabaseInitializer> logger) : IDatabaseInitializer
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
            await context.SaveChangesAsync(token);
            Log.SystemAccountCreated(logger, adminAccount.Id);
            return;
        }

        if (!adminAccount.IsSystemAccount)
            adminAccount.MarkAsSystemAccount();

        var needsPassword = !adminAccount.HasPassword;
        if (needsPassword)
            adminAccount.ChangePasswordHash(HashAdminPassword(adminPassword));

        await context.SaveChangesAsync(token);
        if (needsPassword)
            Log.SystemAccountPasswordSet(logger, adminAccount.Id);
    }

    private async Task<User?> MigrateAndFindAdminAsync(CancellationToken token)
    {
        var pending = (await context.Database.GetPendingMigrationsAsync(token)).ToList();
        await context.Database.MigrateAsync(token);
        if (pending.Count > 0)
            Log.MigrationsApplied(logger, pending.Count, pending);

        return await context.Users.FirstOrDefaultAsync(user => user.Username == SystemAccount.Username, token);
    }

    private string HashAdminPassword(string? adminPassword) =>
        adminPassword is null
            ? throw new InvalidOperationException("The system account needs an initial password, but none was given.")
            : passwordHasher.Hash(passwordValidator.Normalize(adminPassword));
}
