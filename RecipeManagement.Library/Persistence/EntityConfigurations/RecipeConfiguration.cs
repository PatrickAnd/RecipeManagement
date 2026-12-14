using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.EntityConfigurations;

internal sealed class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    /// <summary>
    /// Zubereitungsschritte liegen als JSON-Liste in einer Spalte, damit ihre Reihenfolge erhalten bleibt. Eine
    /// verwendete Kategorie kann nicht gelöscht werden (<c>Restrict</c>); das Löschen eines Rezepts entfernt seine
    /// Kategoriezuordnungen (<c>Cascade</c>).
    /// </summary>
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.Property(r => r.Id)
            .ValueGeneratedOnAdd();

        builder.Property(r => r.Name)
            .HasMaxLength(FieldLimits.NameMaxLength)
            .UseCollation(RecipeDbContext.CaseInsensitive);

        builder.HasIndex(r => r.Name)
            .IsUnique();

        builder.Property(r => r.Description)
            .HasMaxLength(FieldLimits.DescriptionMaxLength);

        builder.PrimitiveCollection(r => r.PreparationSteps)
            .ElementType()
            .HasMaxLength(FieldLimits.PreparationStepMaxLength);

        builder.HasOne(r => r.User)
            .WithMany(u => u.Recipes)
            .IsRequired();

        builder.HasMany(r => r.Categories)
            .WithMany()
            .UsingEntity<CategoryRecipe>(
                right => right.HasOne(join => join.Category)
                    .WithMany()
                    .HasForeignKey(join => join.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict),
                left => left.HasOne(join => join.Recipe)
                    .WithMany()
                    .HasForeignKey(join => join.RecipeId)
                    .OnDelete(DeleteBehavior.Cascade));
    }
}
