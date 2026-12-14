using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Services;

[TestFixture]
public class ListMethodsTests : UnitTestBase
{
    [Test]
    public async Task UsersAreListedSortedByUsername()
    {
        // Arrange
        await Users.CreateAsync("z-list-user");
        await Users.CreateAsync("b-list-user");

        // Act
        var users = await Users.GetAllAsync(User.Id);
        var missingRequester = () => Users.GetAllAsync(Guid.NewGuid());

        // Assert
        users.Select(u => u.Username).Should().Equal("admin", "b-list-user", User.Username, "z-list-user");
        await missingRequester.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task IngredientsAreListedGloballySortedByName()
    {
        // Arrange
        var otherUser = await Users.CreateAsync("ingredient-list-user");
        await Ingredients.CreateAsync(otherUser.Id, new CreateIngredientDto { Name = "z-list-ingredient" });
        await Ingredients.CreateAsync(User.Id, new CreateIngredientDto { Name = "a-list-ingredient" });

        // Act
        var ingredients = await Ingredients.GetAllAsync(User.Id);
        var missingRequester = () => Ingredients.GetAllAsync(Guid.NewGuid());

        // Assert
        ingredients.Select(i => i.Name).Should().Equal("a-list-ingredient", Ingredient.Name, "z-list-ingredient");
        await missingRequester.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task CategoriesAreListedPerOwnerSortedByName()
    {
        // Arrange
        var otherUser = await Users.CreateAsync("category-list-user");
        await Categories.CreateAsync(User.Id, new CreateCategoryDto { Name = "z-list-category" });
        await Categories.CreateAsync(User.Id, new CreateCategoryDto { Name = "a-list-category" });
        var otherCategory = await Categories.CreateAsync(otherUser.Id, new CreateCategoryDto { Name = "other-list-category" });

        // Act
        var own = await Categories.GetAllAsync(User.Id);
        var othersForUser = await Categories.GetAllAsync(User.Id, otherUser.Id);
        var missingRequester = () => Categories.GetAllAsync(Guid.NewGuid());
        var missingOwner = () => Categories.GetAllAsync(User.Id, Guid.NewGuid());

        // Assert
        own.Select(c => c.Name).Should().Equal("a-list-category", Category.Name, "z-list-category");
        othersForUser.Should().ContainSingle().Which.Should().BeEquivalentTo(otherCategory);
        await missingRequester.Should().ThrowAsync<NotFoundException>();
        await missingOwner.Should().ThrowAsync<NotFoundException>();
    }
}
