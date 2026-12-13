using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.IntegrationTests;

[TestFixture]
public class InputValidationTests : IntegrationTestBase
{
    [Test]
    public async Task PublicServicesRejectInvalidRecipeInput()
    {
        // Arrange
        var user = await Users.CreateAsync("validation-owner");
        var category = await Categories.CreateAsync(user.Id, new CreateCategoryDto { Name = "validation-category" });
        var ingredient = await Ingredients.CreateAsync(user.Id, new CreateIngredientDto { Name = "validation-ingredient" });

        CreateRecipeDto Recipe(IReadOnlyList<string>? steps = null, params CreateRecipeIngredientDto[] ingredients) => new()
        {
            Name = "validation-recipe",
            PreparationSteps = steps ?? ["Prepare"],
            Categories = [category.Id],
            RecipeIngredients = ingredients.Length > 0
                ? ingredients
                : [new CreateRecipeIngredientDto { Ingredient = ingredient.Id, Quantity = 1, Unit = UnitDto.Gram }]
        };

        // Act
        var negativeQuantity = () => Recipes.CreateAsync(user.Id, Recipe(null,
            new CreateRecipeIngredientDto { Ingredient = ingredient.Id, Quantity = -1, Unit = UnitDto.Gram }));
        var unknownUnit = () => Recipes.CreateAsync(user.Id, Recipe(null,
            new CreateRecipeIngredientDto { Ingredient = ingredient.Id, Quantity = 1, Unit = (UnitDto)42 }));
        var duplicateIngredient = () => Recipes.CreateAsync(user.Id, Recipe(null,
            new CreateRecipeIngredientDto { Ingredient = ingredient.Id, Quantity = 1, Unit = UnitDto.Gram },
            new CreateRecipeIngredientDto { Ingredient = ingredient.Id, Quantity = 2, Unit = UnitDto.Piece }));
        var blankStep = () => Recipes.CreateAsync(user.Id, Recipe(["Prepare", " "]));
        var nullRecipe = () => Recipes.CreateAsync(user.Id, null!);

        // Assert
        await negativeQuantity.Should().ThrowAsync<ArgumentException>().WithMessage("*greater than zero*");
        await unknownUnit.Should().ThrowAsync<ArgumentException>().WithMessage("*not a known unit*");
        await duplicateIngredient.Should().ThrowAsync<ArgumentException>().WithMessage("*same ingredient*");
        await blankStep.Should().ThrowAsync<ArgumentException>().WithMessage("*Preparation step cannot be blank*");
        await nullRecipe.Should().ThrowAsync<ArgumentNullException>();
        (await Recipes.GetAllAsync(user.Id)).Should().BeEmpty();
    }

    [Test]
    public async Task PublicServicesTrimNamesAndDetectWhitespaceDuplicates()
    {
        // Arrange
        var user = await Users.CreateAsync("  spaced-owner  ");
        var category = await Categories.CreateAsync(user.Id, new CreateCategoryDto { Name = " spaced-category " });

        // Act
        var duplicateUser = () => Users.CreateAsync("spaced-owner");
        var duplicateCategory = () => Categories.CreateAsync(user.Id, new CreateCategoryDto { Name = "spaced-category" });
        var found = await Users.GetByUsernameAsync("spaced-owner ");

        // Assert
        user.Username.Should().Be("spaced-owner");
        category.Name.Should().Be("spaced-category");
        found.Id.Should().Be(user.Id);
        await duplicateUser.Should().ThrowAsync<NameConflictException>();
        await duplicateCategory.Should().ThrowAsync<NameConflictException>();
    }
}
