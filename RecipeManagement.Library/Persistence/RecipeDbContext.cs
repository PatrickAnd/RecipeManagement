using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence;

internal class RecipeDbContext(DbContextOptions<RecipeDbContext> options) : DbContext(options)
{
    private const string CaseInsensitive = "NOCASE";

    public DbSet<Recipe> Recipes => Set<Recipe>();

    public DbSet<User> Users => Set<User>();

    public DbSet<Ingredient> Ingredients => Set<Ingredient>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<RecipeFavorite> FavoriteRecipes => Set<RecipeFavorite>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .Property(r => r.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<User>()
            .Property(u => u.Username)
            .UseCollation(CaseInsensitive);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<Recipe>()
            .Property(r => r.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<Recipe>()
            .Property(r => r.Name)
            .UseCollation(CaseInsensitive);

        modelBuilder.Entity<RecipeFavorite>()
            .Property(r => r.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<RecipeFavorite>()
            .HasIndex(f => new { f.UserId, f.RecipeId })
            .IsUnique();

        modelBuilder.Entity<Recipe>()
            .HasIndex(r => r.Name)
            .IsUnique();

        modelBuilder.Entity<Ingredient>()
            .Property(r => r.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<Ingredient>()
            .Property(i => i.Name)
            .UseCollation(CaseInsensitive);

        modelBuilder.Entity<Ingredient>()
            .HasIndex(i => i.Name)
            .IsUnique();

        modelBuilder.Entity<RecipeIngredient>()
            .Property(r => r.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<Category>()
            .Property(r => r.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<Category>()
            .Property(c => c.Name)
            .UseCollation(CaseInsensitive);

        modelBuilder.Entity<Category>()
            .HasIndex(c => c.Name)
            .IsUnique();

        modelBuilder.Entity<Recipe>()
            .HasOne(r => r.User)
            .WithMany(u => u.Recipes)
            .IsRequired();

        modelBuilder.Entity<Category>()
            .HasOne(r => r.User)
            .WithMany(u => u.Categories)
            .IsRequired();

        modelBuilder.Entity<RecipeIngredient>()
            .HasOne(ri => ri.Ingredient)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        modelBuilder.Entity<RecipeIngredient>()
            .HasOne<Recipe>()
            .WithMany(r => r.RecipeIngredients)
            .IsRequired();

        modelBuilder.Entity<Recipe>()
            .HasMany(r => r.Categories)
            .WithMany()
            .UsingEntity<CategoryRecipe>(
                right => right.HasOne(join => join.Category)
                    .WithMany()
                    .HasForeignKey(join => join.CategoriesId)
                    .OnDelete(DeleteBehavior.Restrict),
                left => left.HasOne(join => join.Recipe)
                    .WithMany()
                    .HasForeignKey(join => join.RecipeId)
                    .OnDelete(DeleteBehavior.Cascade));
    }



}
