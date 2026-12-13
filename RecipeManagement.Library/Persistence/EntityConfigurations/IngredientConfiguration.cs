using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.EntityConfigurations;

internal sealed class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.Property(i => i.Id)
            .ValueGeneratedOnAdd();

        builder.Property(i => i.Name)
            .HasMaxLength(FieldLimits.NameMaxLength)
            .UseCollation(RecipeDbContext.CaseInsensitive);

        builder.HasIndex(i => i.Name)
            .IsUnique();

        builder.Property(i => i.Description)
            .HasMaxLength(FieldLimits.DescriptionMaxLength);
    }
}
