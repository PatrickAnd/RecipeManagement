using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.EntityConfigurations;

internal sealed class RecipeIngredientConfiguration : IEntityTypeConfiguration<RecipeIngredient>
{
    public void Configure(EntityTypeBuilder<RecipeIngredient> builder)
    {
        builder.Property(ri => ri.Id)
            .ValueGeneratedOnAdd();

        builder.HasOne(ri => ri.Ingredient)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne<Recipe>()
            .WithMany(r => r.RecipeIngredients)
            .IsRequired();
    }
}
