using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.EntityConfigurations;

internal sealed class RecipeFavoriteConfiguration : IEntityTypeConfiguration<RecipeFavorite>
{
    public void Configure(EntityTypeBuilder<RecipeFavorite> builder)
    {
        builder.Property(f => f.Id)
            .ValueGeneratedOnAdd();

        builder.HasIndex(f => new { f.UserId, f.RecipeId })
            .IsUnique();
    }
}
