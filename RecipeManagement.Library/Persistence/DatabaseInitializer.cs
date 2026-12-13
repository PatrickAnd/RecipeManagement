using Microsoft.EntityFrameworkCore;

namespace RecipeManagement.Library.Persistence;

internal class DatabaseInitializer(RecipeDbContext context) : IDatabaseInitializer
{
    /// <inheritdoc />
    public async Task InitializeAsync(CancellationToken token = default) =>
        await context.Database.MigrateAsync(token);
}
