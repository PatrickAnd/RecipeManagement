using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Persistence.EntityConfigurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.Id)
            .ValueGeneratedOnAdd();

        builder.Property(u => u.Username)
            .HasMaxLength(FieldLimits.UsernameMaxLength)
            .UseCollation(RecipeDbContext.CaseInsensitive);

        builder.HasIndex(u => u.Username)
            .IsUnique();
    }
}
