using FluentAssertions;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Persistence.Repositories;

[TestFixture]
public class CategoryRepositoryTests : UnitTestBase
{
    [Test]
    public async Task AddGetByIdsGetByNameUpdateAndDeleteCategories()
    {
        // Arrange
        var category = new Category(Guid.NewGuid(), await UserRepository.GetByIdAsync(User.Id, CancellationToken.None),
            "repository-category", "Before");
        var another = new Category(Guid.NewGuid(), await UserRepository.GetByIdAsync(User.Id, CancellationToken.None),
            "another-category", "");

        // Act
        var added = await CategoryRepository.AddAsync(category, CancellationToken.None);
        await CategoryRepository.AddAsync(another, CancellationToken.None);
        var byId = await CategoryRepository.GetByIdAsync(category.Id, User.Id, CancellationToken.None);
        var byIds = await CategoryRepository.GetByIdsAsync(User.Id, [category.Id, another.Id, Guid.NewGuid()], CancellationToken.None);
        var byName = await CategoryRepository.GetByNameAsync(category.Name, CancellationToken.None);
        var updated = await CategoryRepository.UpdateAsync(category,
            new Category(category.Id, category.User, "repository-category", "After"), CancellationToken.None);
        await CategoryRepository.DeleteAsync(another, CancellationToken.None);
        var deleted = await CategoryRepository.GetByNameAsync(another.Name, CancellationToken.None);

        // Assert
        added.Id.Should().Be(category.Id);
        byId.Name.Should().Be("repository-category");
        byIds.Should().HaveCount(2);
        byName.Should().NotBeNull();
        updated.Description.Should().Be("After");
        deleted.Should().BeNull();
    }

    [Test]
    public async Task DetectCategoryNameConflictsAndRejectMissingOrWrongOwnerIds()
    {
        // Arrange
        var owner = await UserRepository.GetByIdAsync(User.Id, CancellationToken.None);
        var existing = await CategoryRepository.AddAsync(new Category(Guid.NewGuid(), owner, "conflict-category", ""));
        var other = await CategoryRepository.AddAsync(new Category(Guid.NewGuid(), owner, "other-category", ""));

        // Act
        var duplicateAdd = () => CategoryRepository.AddAsync(new Category(Guid.NewGuid(), owner, "CONFLICT-CATEGORY", ""));
        // A failed save discards tracked entities, so the update loads its category again.
        var duplicateUpdate = async () => await CategoryRepository.UpdateAsync(
            await CategoryRepository.GetByIdAsync(other.Id, User.Id, CancellationToken.None),
            new Category(other.Id, owner, existing.Name, ""));
        var missingId = () => CategoryRepository.GetByIdAsync(Guid.NewGuid(), User.Id, CancellationToken.None);
        var wrongOwner = () => CategoryRepository.GetByIdAsync(existing.Id, Guid.NewGuid(), CancellationToken.None);
        var missingName = await CategoryRepository.GetByNameAsync("missing-category", CancellationToken.None);

        // Assert
        await duplicateAdd.Should().ThrowAsync<NameConflictException>();
        await duplicateUpdate.Should().ThrowAsync<NameConflictException>();
        await missingId.Should().ThrowAsync<KeyNotFoundException>();
        await wrongOwner.Should().ThrowAsync<KeyNotFoundException>();
        missingName.Should().BeNull();
    }

    [Test]
    public async Task DeleteAsyncRejectsCategoryAssignedToRecipeAndKeepsIt()
    {
        // Arrange
        var unused = await CategoryRepository.AddAsync(new Category(Guid.NewGuid(),
            await UserRepository.GetByIdAsync(User.Id, CancellationToken.None), "unused", ""));
        await CreateRecipeAsync(User.Id, "category-use-recipe", Category.Id, Ingredient.Id);
        var used = await CategoryRepository.GetByIdAsync(Category.Id, User.Id, CancellationToken.None);

        // Act
        var deleteUsed = () => CategoryRepository.DeleteAsync(used, CancellationToken.None);
        await CategoryRepository.DeleteAsync(unused, CancellationToken.None);

        // Assert
        await deleteUsed.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*assigned to one or more recipes*");
        (await CategoryRepository.GetByIdAsync(Category.Id, User.Id, CancellationToken.None)).Should().NotBeNull();
        (await CategoryRepository.GetByNameAsync("unused", CancellationToken.None)).Should().BeNull();
    }
}
