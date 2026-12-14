using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.IntegrationTests;

[TestFixture]
public class CategoryServiceTests : IntegrationTestBase
{
    [Test]
    public async Task CreateReadUpdateAndDeleteCategory()
    {
        // Arrange
        var user = await RegisterAsync("category-owner");
        var category = await Categories.CreateAsync(user, new CreateCategoryDto
        {
            Name = "Original",
            Description = "Before update"
        });
        var updatedInput = new CreateCategoryDto { Name = "Updated", Description = "After update" };

        // Act
        var updated = await Categories.UpdateAsync(user, category.Id, updatedInput);
        var byId = await Categories.GetAsync(user, category.Id);
        var byName = await Categories.GetByNameAsync(user, updated.Name);
        await Categories.DeleteAsync(user, category.Id);
        var deleted = await Categories.GetByNameAsync(user, updated.Name);

        // Assert
        updated.Name.Should().Be("Updated");
        updated.Description.Should().Be("After update");
        byId.Should().BeEquivalentTo(updated);
        byName.Should().BeEquivalentTo(updated);
        deleted.Should().BeNull();
    }

    [Test]
    public async Task EnforceNamesOwnershipAndExistence()
    {
        // Arrange
        var deletedUser = await CreateDeletedUserAsync();
        var owner = await RegisterAsync("category-owner-a");
        var otherUser = await RegisterAsync("category-owner-b");
        var category = await Categories.CreateAsync(owner, new CreateCategoryDto { Name = "SharedName" });
        var otherCategory = await Categories.CreateAsync(owner, new CreateCategoryDto { Name = "OtherName" });

        // Act
        var blankName = () => Categories.CreateAsync(owner, new CreateCategoryDto { Name = " " });
        var missingOwner = () => Categories.CreateAsync(deletedUser, new CreateCategoryDto { Name = "MissingOwner" });
        var duplicateName = () => Categories.CreateAsync(otherUser, new CreateCategoryDto { Name = "SHAREDNAME" });
        var conflictingUpdate = () => Categories.UpdateAsync(owner, otherCategory.Id,
            new CreateCategoryDto { Name = category.Name });
        var missingUpdate = () => Categories.UpdateAsync(owner, Guid.NewGuid(),
            new CreateCategoryDto { Name = "Missing" });
        var missingGet = () => Categories.GetAsync(owner, Guid.NewGuid());
        var getForOtherUser = await Categories.GetAsync(otherUser, category.Id);
        var byNameForOtherUser = await Categories.GetByNameAsync(otherUser, category.Name);
        var updateByOtherUser = () => Categories.UpdateAsync(otherUser, category.Id, new CreateCategoryDto { Name = "Taken" });
        var deleteByOtherUser = () => Categories.DeleteAsync(otherUser, category.Id);
        var missingByName = await Categories.GetByNameAsync(owner, "not-present");

        // Assert
        await blankName.Should().ThrowAsync<ArgumentException>();
        await missingOwner.Should().ThrowAsync<NotFoundException>();
        await duplicateName.Should().ThrowAsync<NameConflictException>();
        await conflictingUpdate.Should().ThrowAsync<NameConflictException>();
        await missingUpdate.Should().ThrowAsync<NotFoundException>();
        await missingGet.Should().ThrowAsync<NotFoundException>();
        getForOtherUser.Should().BeEquivalentTo(category);
        byNameForOtherUser.Should().BeEquivalentTo(category);
        await updateByOtherUser.Should().ThrowAsync<AccessDeniedException>();
        await deleteByOtherUser.Should().ThrowAsync<AccessDeniedException>();
        missingByName.Should().BeNull();
    }

    [Test]
    public async Task RejectDeletingCategoryAssignedToRecipe()
    {
        // Arrange
        var setup = await CreateRecipeAsync("category-in-use-owner", "category-in-use-recipe");

        // Act
        var delete = () => Categories.DeleteAsync(setup.User, setup.Category.Id);

        // Assert
        await delete.Should().ThrowAsync<RuleViolationException>()
            .WithMessage("*assigned to one or more recipes*");
    }
}
