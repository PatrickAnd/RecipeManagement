using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence;

internal class RecipeDbContext(DbContextOptions<RecipeDbContext> options) : DbContext(options)
{
    public DbSet<Recipe> Recipes => Set<Recipe>();

    public DbSet<User> Users => Set<User>();

    public DbSet<Ingredient> Ingredients => Set<Ingredient>();

    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .Property(r => r.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<Recipe>()
            .Property(r => r.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<Ingredient>()
            .Property(r => r.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<RecipeIngredient>()
            .Property(r => r.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<Category>()
            .Property(r => r.Id)
            .ValueGeneratedOnAdd();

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
            .IsRequired();

        modelBuilder.Entity<RecipeIngredient>()
            .HasOne<Recipe>()
            .WithMany(r => r.RecipeIngredients)
            .IsRequired();

        modelBuilder.Entity<Recipe>()
            .HasMany(r => r.Categories)
            .WithMany();
    }
}
