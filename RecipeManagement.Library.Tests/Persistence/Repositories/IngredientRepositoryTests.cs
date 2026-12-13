using FluentAssertions;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Persistence.Repositories;

[TestFixture]
public class IngredientRepositoryTests : UnitTestBase
{
    [Test]
    public async Task AddFindByIdAndNameAndListByIds()
    {
        // Arrange
        var ingredient = new Ingredient { Name = "repository-ingredient", Description = "Details" };
        var another = new Ingredient { Name = "another-ingredient" };

        // Act
        var added = await IngredientRepository.AddAsync(ingredient, CancellationToken.None);
        var addedAnother = await IngredientRepository.AddAsync(another, CancellationToken.None);
        var byId = await IngredientRepository.GetByIdAsync(added.Id, CancellationToken.None);
        var byIds = await IngredientRepository.GetByIdsAsync([added.Id, addedAnother.Id, Guid.NewGuid()], CancellationToken.None);
        var byName = await IngredientRepository.GetByNameAsync(ingredient.Name, CancellationToken.None);
        var missingName = await IngredientRepository.GetByNameAsync("unknown", CancellationToken.None);

        // Assert
        byId.Name.Should().Be(ingredient.Name);
        byIds.Should().HaveCount(2);
        byName.Should().NotBeNull();
        missingName.Should().BeNull();
    }

    [Test]
    public async Task RejectDuplicateNamesMissingIdsAndDeleteIngredient()
    {
        // Arrange
        var ingredient = await IngredientRepository.AddAsync(new Ingredient { Name = "deletable-ingredient" }, CancellationToken.None);
        await IngredientRepository.AddAsync(new Ingredient { Name = "unique-ingredient" }, CancellationToken.None);

        // Act
        var duplicate = () => IngredientRepository.AddAsync(new Ingredient { Name = "UNIQUE-INGREDIENT" }, CancellationToken.None);
        var missing = () => IngredientRepository.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);
        await IngredientRepository.DeleteAsync(ingredient.Id, CancellationToken.None);
        var deleted = () => IngredientRepository.GetByIdAsync(ingredient.Id, CancellationToken.None);

        // Assert
        await duplicate.Should().ThrowAsync<NameConflictException>();
        await missing.Should().ThrowAsync<KeyNotFoundException>();
        await deleted.Should().ThrowAsync<KeyNotFoundException>();
    }
}
