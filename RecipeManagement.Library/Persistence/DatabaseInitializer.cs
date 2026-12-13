using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence;

internal class DatabaseInitializer(RecipeDbContext context) : IDatabaseInitializer
{
    private const string AdminAccount = "admin";

    /// <inheritdoc />
    public async Task InitializeAsync(CancellationToken token = default)
    {
        await context.Database.MigrateAsync(token);

        var adminAccount = await context.Users.FirstOrDefaultAsync(user => user.Username == AdminAccount, token);

        if (adminAccount == null)
        {
            var newAdminAccount = new User(AdminAccount);
            newAdminAccount.MarkAsSystemAccount();
            context.Users.Add(newAdminAccount);
            await context.SaveChangesAsync(token);
        }
        else if(!adminAccount.IsSystemAccount)
        {
            adminAccount.MarkAsSystemAccount();
            await context.SaveChangesAsync(token);
        }
    }
}
