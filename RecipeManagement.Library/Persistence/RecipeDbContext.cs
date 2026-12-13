using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence;

internal class RecipeDbContext(DbContextOptions<RecipeDbContext> options) : DbContext(options)
{
    internal const string CaseInsensitive = "NOCASE";

    public DbSet<Recipe> Recipes => Set<Recipe>();

    public DbSet<User> Users => Set<User>();

    public DbSet<Ingredient> Ingredients => Set<Ingredient>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<RecipeFavorite> FavoriteRecipes => Set<RecipeFavorite>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RecipeDbContext).Assembly);
}
