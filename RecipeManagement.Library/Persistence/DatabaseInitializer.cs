using Microsoft.EntityFrameworkCore;

namespace RecipeManagement.Library.Persistence;

internal class DatabaseInitializer(RecipeDbContext context) : IDatabaseInitializer
{
    /// <inheritdoc />
    public async Task InitializeAsync(CancellationToken cancellationToken = default) =>
        await context.Database.MigrateAsync(cancellationToken);
}
