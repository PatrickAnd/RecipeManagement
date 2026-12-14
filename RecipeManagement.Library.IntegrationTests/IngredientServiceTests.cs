using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.IntegrationTests;

[TestFixture]
public class IngredientServiceTests : IntegrationTestBase
{
    [Test]
    public async Task CreateAndReadIngredientOrReturnNullWhenMissing()
    {
        // Arrange
        var user = await RegisterAsync("ingredient-owner");
        var input = new CreateIngredientDto { Name = "Flour", Description = "Plain flour" };

        // Act
        var created = await Ingredients.CreateAsync(user, input);
        var found = await Ingredients.GetByNameAsync(user, created.Name);
        var missing = await Ingredients.GetByNameAsync(user, "not-present");

        // Assert
        found.Should().BeEquivalentTo(created);
        missing.Should().BeNull();
    }

    [Test]
    public async Task RejectInvalidUserBlankNameAndDuplicateName()
    {
        // Arrange
        var deletedUser = await CreateDeletedUserAsync();
        var user = await RegisterAsync("ingredient-owner-errors");
        await Ingredients.CreateAsync(user, new CreateIngredientDto { Name = "Salt" });

        // Act
        var blankName = () => Ingredients.CreateAsync(user, new CreateIngredientDto { Name = " " });
        var missingOwner = () => Ingredients.CreateAsync(deletedUser, new CreateIngredientDto { Name = "Pepper" });
        var duplicateName = () => Ingredients.CreateAsync(user, new CreateIngredientDto { Name = "SALT" });
        var invalidUserLookup = () => Ingredients.GetByNameAsync(deletedUser, "Salt");

        // Assert
        await blankName.Should().ThrowAsync<ArgumentException>();
        await missingOwner.Should().ThrowAsync<NotFoundException>();
        await duplicateName.Should().ThrowAsync<NameConflictException>();
        await invalidUserLookup.Should().ThrowAsync<NotFoundException>();
    }
}
