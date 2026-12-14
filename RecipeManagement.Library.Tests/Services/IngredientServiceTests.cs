using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Services;

[TestFixture]
public class IngredientServiceTests : UnitTestBase
{
    [Test]
    public async Task CreateAndGetByNameReturnIngredientOrNull()
    {
        // Arrange
        var ingredient = await Ingredients.CreateAsync(User,
            new CreateIngredientDto { Name = "temporary-ingredient", Description = "Details" });

        // Act
        var found = await Ingredients.GetByNameAsync(User, ingredient.Name);
        var missing = await Ingredients.GetByNameAsync(User, "unknown-ingredient");

        // Assert
        found.Should().BeEquivalentTo(ingredient);
        missing.Should().BeNull();
    }

    [Test]
    public async Task CreateAndGetByNameValidateInputAndUser()
    {
        // Arrange
        var existing = await Ingredients.CreateAsync(User, new CreateIngredientDto { Name = "duplicate-ingredient" });

        // Act
        var blankName = () => Ingredients.CreateAsync(User, new CreateIngredientDto { Name = " " });
        var missingOwner = () => Ingredients.CreateAsync(LogIn(Guid.NewGuid()), new CreateIngredientDto { Name = "unknown" });
        var duplicateName = () => Ingredients.CreateAsync(User, new CreateIngredientDto { Name = existing.Name });
        var invalidUserLookup = () => Ingredients.GetByNameAsync(LogIn(Guid.NewGuid()), existing.Name);

        // Assert
        await blankName.Should().ThrowAsync<ArgumentException>();
        await missingOwner.Should().ThrowAsync<NotFoundException>();
        await duplicateName.Should().ThrowAsync<NameConflictException>();
        await invalidUserLookup.Should().ThrowAsync<NotFoundException>();
    }
}
