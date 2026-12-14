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
        await Users.CreateAsync(Admin, "z-list-user", Password);
        await Users.CreateAsync(Admin, "b-list-user", Password);

        // Act
        var users = await Users.GetAllAsync(User);
        var missingRequester = () => Users.GetAllAsync(LogIn(Guid.NewGuid()));

        // Assert
        users.Select(u => u.Username).Should().Equal("admin", "b-list-user", User.Username, "z-list-user");
        await missingRequester.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task IngredientsAreListedGloballySortedByName()
    {
        // Arrange
        var otherUser = await Users.CreateAsync(Admin, "ingredient-list-user", Password);
        await Ingredients.CreateAsync(LogIn(otherUser), new CreateIngredientDto { Name = "z-list-ingredient" });
        await Ingredients.CreateAsync(User, new CreateIngredientDto { Name = "a-list-ingredient" });

        // Act
        var ingredients = await Ingredients.GetAllAsync(User);
        var missingRequester = () => Ingredients.GetAllAsync(LogIn(Guid.NewGuid()));

        // Assert
        ingredients.Select(i => i.Name).Should().Equal("a-list-ingredient", Ingredient.Name, "z-list-ingredient");
        await missingRequester.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task CategoriesOfAllUsersAreListedSortedByName()
    {
        // Arrange
        var otherUser = await Users.CreateAsync(Admin, "category-list-user", Password);
        await Categories.CreateAsync(LogIn(otherUser), new CreateCategoryDto { Name = "z-list-category" });
        await Categories.CreateAsync(User, new CreateCategoryDto { Name = "a-list-category" });

        // Act
        var categories = await Categories.GetAllAsync(LogIn(otherUser));
        var missingRequester = () => Categories.GetAllAsync(LogIn(Guid.NewGuid()));

        // Assert
        categories.Select(c => c.Name).Should().Equal("a-list-category", Category.Name, "z-list-category");
        await missingRequester.Should().ThrowAsync<NotFoundException>();
    }
}
