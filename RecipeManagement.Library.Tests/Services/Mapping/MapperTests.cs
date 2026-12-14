using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Services.Mapping;

namespace RecipeManagement.Library.Tests.Services.Mapping;

[TestFixture]
public class MapperTests : UnitTestBase
{
    [TestCase(UnitDto.Gram)]
    [TestCase(UnitDto.Kilogram)]
    [TestCase(UnitDto.Milliliter)]
    [TestCase(UnitDto.Liter)]
    [TestCase(UnitDto.Teaspoon)]
    [TestCase(UnitDto.Tablespoon)]
    [TestCase(UnitDto.Piece)]
    public async Task ToDomainAndToDtoMapEverySupportedUnit(UnitDto unit)
    {
        // Arrange
        var input = new CreateRecipeDto
        {
            Name = "mapped-recipe",
            Description = "Mapped description",
            PreparationSteps = ["Prepare"],
            Categories = [Category.Id],
            RecipeIngredients = [new CreateRecipeIngredientDto { Ingredient = Ingredient.Id, Quantity = 2, Unit = unit }]
        };
        var domainUser = await UserRepository.GetByIdAsync(User.Id, CancellationToken.None);
        var domainCategory = await CategoryRepository.GetByIdAsync(Category.Id, CancellationToken.None);
        var domainIngredient = (await IngredientRepository.GetByIdsAsync([Ingredient.Id], CancellationToken.None)).Single();

        // Act
        var domainRecipe = Mapper.ToDomain(input, domainUser, [domainCategory], [domainIngredient]);
        var recipeDto = Mapper.ToDto(domainRecipe);
        var userDto = Mapper.ToDto(domainUser);
        var categoryDto = Mapper.ToDto(domainCategory);
        var ingredientDto = Mapper.ToDto(domainIngredient);

        // Assert
        recipeDto.Name.Should().Be(input.Name);
        recipeDto.Description.Should().Be(input.Description);
        recipeDto.PreparationSteps.Should().Equal("Prepare");
        recipeDto.RecipeIngredients.Should().ContainSingle().Which.Unit.Should().Be(unit);
        recipeDto.RecipeIngredients.Single().Ingredient.Name.Should().Be(Ingredient.Name);
        recipeDto.Categories.Should().ContainSingle().Which.Name.Should().Be(Category.Name);
        userDto.Id.Should().Be(User.Id);
        userDto.Username.Should().Be(User.Username);
        categoryDto.Name.Should().Be(Category.Name);
        ingredientDto.Name.Should().Be(Ingredient.Name);
    }

    [Test]
    public void ToDomainAndToDtoRejectUnknownUnits()
    {
        // Arrange
        var invalidUnitDto = (UnitDto)999;
        var recipe = new Recipe(Guid.NewGuid(), new User("mapper-user", "password-hash"), "mapper-recipe", "",
            [], [new RecipeIngredient(new Ingredient("mapper-ingredient", ""), 0, (Unit)999)], []);
        var input = new CreateRecipeDto
        {
            Name = "invalid-unit",
            PreparationSteps = ["Step"],
            RecipeIngredients = [new CreateRecipeIngredientDto { Ingredient = Ingredient.Id, Unit = invalidUnitDto }],
            Categories = [Category.Id]
        };
        var domainUser = new User(User.Username, "password-hash");
        var domainCategory = Context.Categories.Single(category => category.Id == Category.Id);
        var domainIngredient = Context.Ingredients.Single(ingredient => ingredient.Id == Ingredient.Id);

        // Act
        var mappingToDomain = () => Mapper.ToDomain(input, domainUser, [domainCategory], [domainIngredient]);
        var mappingToDto = () => Mapper.ToDto(recipe);

        // Assert
        mappingToDomain.Should().Throw<ArgumentOutOfRangeException>();
        mappingToDto.Should().Throw<ArgumentOutOfRangeException>();
    }
}
