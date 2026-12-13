using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Services;

[TestFixture]
public class CategoryServiceTests : UnitTestBase
{
    [Test]
    public async Task CreateUpdateGetAndDeleteUnusedCategory()
    {
        // Arrange
        var category = await Categories.CreateAsync(User.Id, new CreateCategoryDto
        {
            Name = "temporary-category",
            Description = "Before"
        });

        // Act
        var updated = await Categories.UpdateAsync(User.Id, category.Id,
            new CreateCategoryDto { Name = category.Name, Description = "After" });
        var byId = await Categories.GetAsync(User.Id, category.Id);
        var byName = await Categories.GetByNameAsync(User.Id, category.Name);
        var missingByName = await Categories.GetByNameAsync(User.Id, "absent-category");
        await Categories.DeleteAsync(User.Id, category.Id);
        var deleted = await Categories.GetByNameAsync(User.Id, category.Name);

        // Assert
        updated.Description.Should().Be("After");
        byId.Should().BeEquivalentTo(updated);
        byName.Should().BeEquivalentTo(updated);
        missingByName.Should().BeNull();
        deleted.Should().BeNull();
    }

    [Test]
    public async Task CreateUpdateGetAndDeleteValidateNamesOwnershipAndUsage()
    {
        // Arrange
        var otherUser = await Users.CreateAsync("other-category-owner");
        var otherCategory = await Categories.CreateAsync(User.Id, new CreateCategoryDto { Name = "existing-category" });
        await CreateRecipeAsync(User.Id, "category-use-recipe", Category.Id, Ingredient.Id);

        // Act
        var blankName = () => Categories.CreateAsync(User.Id, new CreateCategoryDto { Name = " " });
        var missingOwner = () => Categories.CreateAsync(Guid.NewGuid(), new CreateCategoryDto { Name = "orphan" });
        var duplicateName = () => Categories.CreateAsync(otherUser.Id, new CreateCategoryDto { Name = Category.Name });
        var conflictingUpdate = () => Categories.UpdateAsync(User.Id, otherCategory.Id,
            new CreateCategoryDto { Name = Category.Name });
        var missingUpdate = () => Categories.UpdateAsync(User.Id, Guid.NewGuid(), new CreateCategoryDto { Name = "missing" });
        var missingGet = () => Categories.GetAsync(User.Id, Guid.NewGuid());
        var wrongOwnerGet = () => Categories.GetAsync(otherUser.Id, otherCategory.Id);
        var forbiddenNameLookup = () => Categories.GetByNameAsync(otherUser.Id, Category.Name);
        var deletingInUse = () => Categories.DeleteAsync(User.Id, Category.Id);

        // Assert
        await blankName.Should().ThrowAsync<ArgumentException>();
        await missingOwner.Should().ThrowAsync<KeyNotFoundException>();
        await duplicateName.Should().ThrowAsync<NameConflictException>();
        await conflictingUpdate.Should().ThrowAsync<NameConflictException>();
        await missingUpdate.Should().ThrowAsync<KeyNotFoundException>();
        await missingGet.Should().ThrowAsync<KeyNotFoundException>();
        await wrongOwnerGet.Should().ThrowAsync<KeyNotFoundException>();
        await forbiddenNameLookup.Should().ThrowAsync<AccessDeniedException>();
        await deletingInUse.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*assigned to one or more recipes*");
    }
}
