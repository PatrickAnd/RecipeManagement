using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Services;

[TestFixture]
public class InputNormalizationTests : UnitTestBase
{
    [Test]
    public async Task CreateAsyncStoresTrimmedNames()
    {
        // Act
        var user = await Users.CreateAsync(Admin, "  trimmed-user  ", Password);
        var category = await Categories.CreateAsync(User, new CreateCategoryDto { Name = " trimmed-category " });
        var ingredient = await Ingredients.CreateAsync(User, new CreateIngredientDto { Name = " trimmed-ingredient " });
        var recipe = await Recipes.CreateAsync(User, BuildRecipe("  trimmed-recipe ", category.Id, ingredient.Id));

        // Assert
        user.Username.Should().Be("trimmed-user");
        category.Name.Should().Be("trimmed-category");
        ingredient.Name.Should().Be("trimmed-ingredient");
        recipe.Name.Should().Be("trimmed-recipe");
    }

    [Test]
    public async Task NamesThatOnlyDifferBySurroundingWhitespaceConflict()
    {
        // Arrange
        await CreateRecipeAsync(User, "Soup", Category.Id, Ingredient.Id);

        // Act
        var recipe = () => Recipes.CreateAsync(User, BuildRecipe("Soup ", Category.Id, Ingredient.Id));
        var category = () => Categories.CreateAsync(User, new CreateCategoryDto { Name = $" {Category.Name}" });
        var ingredient = () => Ingredients.CreateAsync(User, new CreateIngredientDto { Name = $"{Ingredient.Name}  " });
        var user = () => Users.CreateAsync(Admin, $" {User.Username} ", Password);

        // Assert
        await recipe.Should().ThrowAsync<NameConflictException>();
        await category.Should().ThrowAsync<NameConflictException>();
        await ingredient.Should().ThrowAsync<NameConflictException>();
        await user.Should().ThrowAsync<NameConflictException>();
    }

    [Test]
    public async Task LookupsIgnoreSurroundingWhitespace()
    {
        // Arrange
        var recipe = await CreateRecipeAsync(User, "lookup-soup", Category.Id, Ingredient.Id);

        // Act
        var recipeByName = await Recipes.GetByNameAsync(User, " lookup-soup ");
        var categoryByName = await Categories.GetByNameAsync(User, $" {Category.Name} ");
        var ingredientByName = await Ingredients.GetByNameAsync(User, $" {Ingredient.Name} ");
        var userByName = await Users.GetByUsernameAsync(User, $" {User.Username} ");

        // Assert
        recipeByName!.Id.Should().Be(recipe.Id);
        categoryByName!.Id.Should().Be(Category.Id);
        ingredientByName!.Id.Should().Be(Ingredient.Id);
        userByName.Id.Should().Be(User.Id);
    }

    [Test]
    public async Task LookupsRejectNullNames()
    {
        // Act
        var recipe = () => Recipes.GetByNameAsync(User, null!);
        var category = () => Categories.GetByNameAsync(User, null!);
        var ingredient = () => Ingredients.GetByNameAsync(User, null!);
        var user = () => Users.GetByUsernameAsync(User, null!);

        // Assert
        await recipe.Should().ThrowAsync<ArgumentNullException>().WithParameterName("name");
        await category.Should().ThrowAsync<ArgumentNullException>().WithParameterName("name");
        await ingredient.Should().ThrowAsync<ArgumentNullException>().WithParameterName("name");
        await user.Should().ThrowAsync<ArgumentNullException>().WithParameterName("username");
    }

    [Test]
    public async Task NullInputReportsTheServiceParameterName()
    {
        // Act
        var createRecipe = () => Recipes.CreateAsync(User, null!);
        var updateRecipe = () => Recipes.UpdateAsync(User, Guid.NewGuid(), null!);
        var createCategory = () => Categories.CreateAsync(User, null!);
        var updateCategory = () => Categories.UpdateAsync(User, Category.Id, null!);
        var createIngredient = () => Ingredients.CreateAsync(User, null!);
        var createUser = () => Users.CreateAsync(Admin, null!, Password);

        // Assert
        await createRecipe.Should().ThrowAsync<ArgumentNullException>().WithParameterName("recipe");
        await updateRecipe.Should().ThrowAsync<ArgumentNullException>().WithParameterName("recipe");
        await createCategory.Should().ThrowAsync<ArgumentNullException>().WithParameterName("category");
        await updateCategory.Should().ThrowAsync<ArgumentNullException>().WithParameterName("category");
        await createIngredient.Should().ThrowAsync<ArgumentNullException>().WithParameterName("ingredient");
        await createUser.Should().ThrowAsync<ArgumentNullException>().WithParameterName("username");
    }

    [Test]
    public async Task UnknownReferencesReportTheServiceParameterName()
    {
        // Act
        var missingCategory = () => Recipes.CreateAsync(User, BuildRecipe("unknown-category", Guid.NewGuid(), Ingredient.Id));
        var missingIngredient = () => Recipes.CreateAsync(User, BuildRecipe("unknown-ingredient", Category.Id, Guid.NewGuid()));

        // Assert
        await missingCategory.Should().ThrowAsync<ArgumentException>().WithParameterName("recipe");
        await missingIngredient.Should().ThrowAsync<ArgumentException>().WithParameterName("recipe");
    }

    [Test]
    public async Task InvalidRecipeIsRejectedBeforeAnythingIsSaved()
    {
        // Arrange
        var input = new CreateRecipeDto
        {
            Name = "zero-quantity",
            PreparationSteps = ["Prepare"],
            Categories = [Category.Id],
            RecipeIngredients = [new CreateRecipeIngredientDto { Ingredient = Ingredient.Id, Quantity = 0, Unit = UnitDto.Gram }]
        };

        // Act
        var act = () => Recipes.CreateAsync(User, input);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>().WithMessage("*greater than zero*");
        (await Recipes.GetByNameAsync(User, "zero-quantity")).Should().BeNull();
    }
}
