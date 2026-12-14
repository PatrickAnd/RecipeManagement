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
        var user = await RegisterAsync("validation-owner");
        var category = await Categories.CreateAsync(user, new CreateCategoryDto { Name = "validation-category" });
        var ingredient = await Ingredients.CreateAsync(user, new CreateIngredientDto { Name = "validation-ingredient" });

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
        var negativeQuantity = () => Recipes.CreateAsync(user, Recipe(null,
            new CreateRecipeIngredientDto { Ingredient = ingredient.Id, Quantity = -1, Unit = UnitDto.Gram }));
        var unknownUnit = () => Recipes.CreateAsync(user, Recipe(null,
            new CreateRecipeIngredientDto { Ingredient = ingredient.Id, Quantity = 1, Unit = (UnitDto)42 }));
        var duplicateIngredient = () => Recipes.CreateAsync(user, Recipe(null,
            new CreateRecipeIngredientDto { Ingredient = ingredient.Id, Quantity = 1, Unit = UnitDto.Gram },
            new CreateRecipeIngredientDto { Ingredient = ingredient.Id, Quantity = 2, Unit = UnitDto.Piece }));
        var blankStep = () => Recipes.CreateAsync(user, Recipe(["Prepare", " "]));
        var nullRecipe = () => Recipes.CreateAsync(user, null!);

        // Assert
        await negativeQuantity.Should().ThrowAsync<ArgumentException>().WithMessage("*greater than zero*");
        await unknownUnit.Should().ThrowAsync<ArgumentException>().WithMessage("*not a known unit*");
        await duplicateIngredient.Should().ThrowAsync<ArgumentException>().WithMessage("*same ingredient*");
        await blankStep.Should().ThrowAsync<ArgumentException>().WithMessage("*Preparation step cannot be blank*");
        await nullRecipe.Should().ThrowAsync<ArgumentNullException>();
        (await Recipes.GetAllAsync(user)).Should().BeEmpty();
    }

    [Test]
    public async Task PublicServicesTrimNamesAndDetectWhitespaceDuplicates()
    {
        // Arrange
        var user = await RegisterAsync("  spaced-owner  ");
        var category = await Categories.CreateAsync(user, new CreateCategoryDto { Name = " spaced-category " });

        // Act
        var duplicateUser = () => Users.CreateAsync(Admin, "spaced-owner", Password);
        var duplicateCategory = () => Categories.CreateAsync(user, new CreateCategoryDto { Name = "spaced-category" });
        var found = await Users.GetByUsernameAsync(user, "spaced-owner ");

        // Assert
        user.Username.Should().Be("spaced-owner");
        category.Name.Should().Be("spaced-category");
        found.Id.Should().Be(user.Id);
        await duplicateUser.Should().ThrowAsync<NameConflictException>();
        await duplicateCategory.Should().ThrowAsync<NameConflictException>();
    }
}
