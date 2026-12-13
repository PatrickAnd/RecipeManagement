using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RecipeManagement.Library.Persistence;

internal class RecipeDbContextFactory : IDesignTimeDbContextFactory<RecipeDbContext>
{
    public RecipeDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<RecipeDbContext>()
            .UseSqlite("Data Source=recipes.db");

        return new RecipeDbContext(builder.Options);
    }

}
