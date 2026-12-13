using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.EntityConfigurations;

internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        builder.Property(c => c.Name)
            .HasMaxLength(FieldLimits.NameMaxLength)
            .UseCollation(RecipeDbContext.CaseInsensitive);

        builder.HasIndex(c => c.Name)
            .IsUnique();

        builder.Property(c => c.Description)
            .HasMaxLength(FieldLimits.DescriptionMaxLength);

        builder.HasOne(c => c.User)
            .WithMany(u => u.Categories)
            .IsRequired();
    }
}
