using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;
using RecipeManagement.Library.Persistence;

namespace RecipeManagement.Library.Tests.Persistence;

[TestFixture]
public class SaveChangesExtensionsTests : UnitTestBase
{
    [Test]
    public async Task UniqueViolationIsTranslatedAndPendingChangesAreDiscarded()
    {
        // Arrange
        var user = await UserRepository.GetByIdAsync(User.Id, CancellationToken.None);
        Context.Categories.Add(new Category(Guid.NewGuid(), user, Category.Name, "duplicate"));

        // Act
        var act = () => Context.SaveChangesOrTranslateAsync(CancellationToken.None, nameConflictMessage: "conflict");

        // Assert
        var thrown = await act.Should().ThrowAsync<NameConflictException>().WithMessage("conflict");
        thrown.Which.InnerException.Should().BeOfType<DbUpdateException>();
        Context.ChangeTracker.Entries().Should().BeEmpty();
    }

    [Test]
    public async Task ForeignKeyViolationFromAnotherContextIsTranslated()
    {
        // Arrange: a second context loads the category before the first one assigns it to a recipe,
        // the same situation as a recipe being created between the in-use check and the delete.
        await using var otherContext = CreateSecondContext();
        var category = await otherContext.Categories.SingleAsync(c => c.Id == Category.Id);
        await CreateRecipeAsync(User.Id, "assigned-meanwhile", Category.Id, Ingredient.Id);
        otherContext.Categories.Remove(category);

        // Act
        var act = () => otherContext.SaveChangesOrTranslateAsync(CancellationToken.None, inUseMessage: "in use");

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("in use");
        (await Context.Categories.AnyAsync(c => c.Id == Category.Id)).Should().BeTrue();
    }

    [Test]
    public async Task ViolationWithoutTranslationIsRethrownAndPendingChangesAreDiscarded()
    {
        // Arrange
        var user = await UserRepository.GetByIdAsync(User.Id, CancellationToken.None);
        Context.Categories.Add(new Category(Guid.NewGuid(), user, Category.Name, "duplicate"));

        // Act
        var act = () => Context.SaveChangesOrTranslateAsync(CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DbUpdateException>();
        Context.ChangeTracker.Entries().Should().BeEmpty();
    }

    private RecipeDbContext CreateSecondContext() =>
        new(new DbContextOptionsBuilder<RecipeDbContext>()
            .UseSqlite(Context.Database.GetDbConnection())
            .Options);
}
