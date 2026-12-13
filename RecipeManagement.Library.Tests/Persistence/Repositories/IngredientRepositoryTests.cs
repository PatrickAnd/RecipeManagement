using FluentAssertions;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Persistence.Repositories;

[TestFixture]
public class IngredientRepositoryTests : UnitTestBase
{
    [Test]
    public async Task AddFindByNameAndListByIds()
    {
        // Arrange
        var ingredient = new Ingredient("repository-ingredient", "Details");
        var another = new Ingredient("another-ingredient", "");

        // Act
        var added = await IngredientRepository.AddAsync(ingredient, CancellationToken.None);
        var addedAnother = await IngredientRepository.AddAsync(another, CancellationToken.None);
        var byIds = await IngredientRepository.GetByIdsAsync([added.Id, addedAnother.Id, Guid.NewGuid()], CancellationToken.None);
        var byName = await IngredientRepository.GetByNameAsync(ingredient.Name, CancellationToken.None);
        var missingName = await IngredientRepository.GetByNameAsync("unknown", CancellationToken.None);

        // Assert
        byIds.Select(i => i.Name).Should().BeEquivalentTo([ingredient.Name, another.Name]);
        byName.Should().NotBeNull();
        missingName.Should().BeNull();
    }

    [Test]
    public async Task RejectDuplicateNamesIgnoringCase()
    {
        // Arrange
        await IngredientRepository.AddAsync(new Ingredient("unique-ingredient", ""), CancellationToken.None);

        // Act
        var duplicate = () => IngredientRepository.AddAsync(new Ingredient("UNIQUE-INGREDIENT", ""), CancellationToken.None);

        // Assert
        await duplicate.Should().ThrowAsync<NameConflictException>();
    }
}
