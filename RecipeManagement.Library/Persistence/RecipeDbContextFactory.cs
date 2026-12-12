using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RecipeManagement.Library.Persistence;

internal class RecipeDbContextFactory
    : IDesignTimeDbContextFactory<RecipeDbContext>
{
    public RecipeDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<RecipeDbContext>()
            .UseSqlite("Data Source=recipes.db")
            .Options;

        return new RecipeDbContext(options);
    }

}
