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
        var user = await Users.CreateAsync("category-owner");
        var category = await Categories.CreateAsync(user.Id, new CreateCategoryDto
        {
            Name = "Original",
            Description = "Before update"
        });
        var updatedInput = new CreateCategoryDto { Name = "Updated", Description = "After update" };

        // Act
        var updated = await Categories.UpdateAsync(user.Id, category.Id, updatedInput);
        var byId = await Categories.GetAsync(user.Id, category.Id);
        var byName = await Categories.GetByNameAsync(user.Id, updated.Name);
        await Categories.DeleteAsync(user.Id, category.Id);
        var deleted = await Categories.GetByNameAsync(user.Id, updated.Name);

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
        var owner = await Users.CreateAsync("category-owner-a");
        var otherUser = await Users.CreateAsync("category-owner-b");
        var category = await Categories.CreateAsync(owner.Id, new CreateCategoryDto { Name = "SharedName" });
        var otherCategory = await Categories.CreateAsync(owner.Id, new CreateCategoryDto { Name = "OtherName" });

        // Act
        var blankName = () => Categories.CreateAsync(owner.Id, new CreateCategoryDto { Name = " " });
        var missingOwner = () => Categories.CreateAsync(Guid.NewGuid(), new CreateCategoryDto { Name = "MissingOwner" });
        var duplicateName = () => Categories.CreateAsync(otherUser.Id, new CreateCategoryDto { Name = "SHAREDNAME" });
        var conflictingUpdate = () => Categories.UpdateAsync(owner.Id, otherCategory.Id,
            new CreateCategoryDto { Name = category.Name });
        var missingUpdate = () => Categories.UpdateAsync(owner.Id, Guid.NewGuid(),
            new CreateCategoryDto { Name = "Missing" });
        var missingGet = () => Categories.GetAsync(owner.Id, Guid.NewGuid());
        var getForOtherUser = await Categories.GetAsync(otherUser.Id, category.Id);
        var byNameForOtherUser = await Categories.GetByNameAsync(otherUser.Id, category.Name);
        var updateByOtherUser = () => Categories.UpdateAsync(otherUser.Id, category.Id, new CreateCategoryDto { Name = "Taken" });
        var deleteByOtherUser = () => Categories.DeleteAsync(otherUser.Id, category.Id);
        var missingByName = await Categories.GetByNameAsync(owner.Id, "not-present");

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
        var delete = () => Categories.DeleteAsync(setup.User.Id, setup.Category.Id);

        // Assert
        await delete.Should().ThrowAsync<RuleViolationException>()
            .WithMessage("*assigned to one or more recipes*");
    }
}
