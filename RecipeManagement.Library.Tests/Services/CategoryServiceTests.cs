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
        var category = await Categories.CreateAsync(User, new CreateCategoryDto
        {
            Name = "temporary-category",
            Description = "Before"
        });

        // Act
        var updated = await Categories.UpdateAsync(User, category.Id,
            new CreateCategoryDto { Name = category.Name, Description = "After" });
        var byId = await Categories.GetAsync(User, category.Id);
        var byName = await Categories.GetByNameAsync(User, category.Name);
        var missingByName = await Categories.GetByNameAsync(User, "absent-category");
        await Categories.DeleteAsync(User, category.Id);
        var deleted = await Categories.GetByNameAsync(User, category.Name);

        // Assert
        updated.Description.Should().Be("After");
        byId.Should().BeEquivalentTo(updated);
        byName.Should().BeEquivalentTo(updated);
        missingByName.Should().BeNull();
        deleted.Should().BeNull();
    }

    [Test]
    public async Task CreateUpdateGetAndDeleteValidateNamesAndUsage()
    {
        // Arrange
        var otherUser = await Users.CreateAsync(Admin, "other-category-owner", Password);
        var otherCategory = await Categories.CreateAsync(User, new CreateCategoryDto { Name = "existing-category" });
        await CreateRecipeAsync(User, "category-use-recipe", Category.Id, Ingredient.Id);

        // Act
        var blankName = () => Categories.CreateAsync(User, new CreateCategoryDto { Name = " " });
        var missingOwner = () => Categories.CreateAsync(LogIn(Guid.NewGuid()), new CreateCategoryDto { Name = "orphan" });
        var duplicateName = () => Categories.CreateAsync(LogIn(otherUser), new CreateCategoryDto { Name = Category.Name });
        var conflictingUpdate = () => Categories.UpdateAsync(User, otherCategory.Id,
            new CreateCategoryDto { Name = Category.Name });
        var missingUpdate = () => Categories.UpdateAsync(User, Guid.NewGuid(), new CreateCategoryDto { Name = "missing" });
        var missingGet = () => Categories.GetAsync(User, Guid.NewGuid());
        var missingRequesterGet = () => Categories.GetAsync(LogIn(Guid.NewGuid()), Category.Id);
        var missingRequesterByName = () => Categories.GetByNameAsync(LogIn(Guid.NewGuid()), Category.Name);
        var deletingInUse = () => Categories.DeleteAsync(User, Category.Id);

        // Assert
        await blankName.Should().ThrowAsync<ArgumentException>();
        await missingOwner.Should().ThrowAsync<NotFoundException>();
        await duplicateName.Should().ThrowAsync<NameConflictException>();
        await conflictingUpdate.Should().ThrowAsync<NameConflictException>();
        await missingUpdate.Should().ThrowAsync<NotFoundException>();
        await missingGet.Should().ThrowAsync<NotFoundException>();
        await missingRequesterGet.Should().ThrowAsync<NotFoundException>();
        await missingRequesterByName.Should().ThrowAsync<NotFoundException>();
        await deletingInUse.Should().ThrowAsync<RuleViolationException>()
            .WithMessage("*assigned to one or more recipes*");
    }

    [Test]
    public async Task CategoriesAreSharedButOnlyTheirCreatorMayChangeThem()
    {
        // Arrange
        var otherUser = await Users.CreateAsync(Admin, "category-sharing-user", Password);

        // Act
        var readById = await Categories.GetAsync(LogIn(otherUser), Category.Id);
        var readByName = await Categories.GetByNameAsync(LogIn(otherUser), Category.Name);
        var otherUsersRecipe = await CreateRecipeAsync(LogIn(otherUser), "shared-category-recipe", Category.Id, Ingredient.Id);
        var foreignUpdate = () => Categories.UpdateAsync(LogIn(otherUser), Category.Id, new CreateCategoryDto { Name = "taken-over" });
        var foreignDelete = () => Categories.DeleteAsync(LogIn(otherUser), Category.Id);
        var ownerDeleteWhileUsedByOthers = () => Categories.DeleteAsync(User, Category.Id);
        var renamed = await Categories.UpdateAsync(User, Category.Id, new CreateCategoryDto { Name = "renamed-category" });
        var otherUsersRecipeAfterRename = await Recipes.GetByIdAsync(LogIn(otherUser), otherUsersRecipe.Id);

        // Assert
        readById.Should().BeEquivalentTo(Category);
        readByName.Should().BeEquivalentTo(Category);
        otherUsersRecipe.Categories.Should().ContainSingle().Which.Id.Should().Be(Category.Id);
        await foreignUpdate.Should().ThrowAsync<AccessDeniedException>().WithMessage("*user who created it*");
        await foreignDelete.Should().ThrowAsync<AccessDeniedException>().WithMessage("*user who created it*");
        await ownerDeleteWhileUsedByOthers.Should().ThrowAsync<RuleViolationException>()
            .WithMessage("*assigned to one or more recipes*");
        otherUsersRecipeAfterRename.Categories.Should().ContainSingle().Which.Name.Should().Be(renamed.Name);
    }
}
