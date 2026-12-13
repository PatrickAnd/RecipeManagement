using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Services.Validation;

namespace RecipeManagement.Library.Tests.Services.Validation;

[TestFixture]
public class RecipeInputValidatorTests
{
    private readonly RecipeInputValidator _validator = new();

    [Test]
    public void NormalizeTrimsTextAndKeepsReferences()
    {
        // Arrange
        var input = BuildInput(name: "  Soup  ", description: "  Hot  ", steps: ["  Boil  ", "Serve "]);

        // Act
        var result = _validator.Normalize(input);

        // Assert
        result.Name.Should().Be("Soup");
        result.Description.Should().Be("Hot");
        result.PreparationSteps.Should().Equal("Boil", "Serve");
        result.RecipeIngredients.Should().BeEquivalentTo(input.RecipeIngredients);
        result.Categories.Should().Equal(input.Categories);
        input.Name.Should().Be("  Soup  ", "the caller's input must not be changed");
    }

    [Test]
    public void NormalizeTreatsNullDescriptionAsEmpty()
    {
        // Arrange
        var input = BuildInput(description: null!);

        // Act
        var result = _validator.Normalize(input);

        // Assert
        result.Description.Should().BeEmpty();
    }

    [Test]
    public void NormalizeRejectsNullInputAndReportsArgumentName()
    {
        // Arrange
        CreateRecipeDto recipe = null!;

        // Act
        var act = () => _validator.Normalize(recipe);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("recipe");
    }

    [TestCase("")]
    [TestCase("   ")]
    public void NormalizeRejectsBlankName(string name)
    {
        // Act
        var act = () => _validator.Normalize(BuildInput(name: name));

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Recipe name cannot be blank.*");
    }

    [Test]
    public void NormalizeRejectsNameLongerThanLimit()
    {
        // Act
        var act = () => _validator.Normalize(BuildInput(name: new string('a', FieldLimits.NameMaxLength + 1)));

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Recipe name cannot be longer than 100 characters.*");
    }

    [Test]
    public void NormalizeAcceptsNameAtLimitAfterTrimming()
    {
        // Arrange
        var name = new string('a', FieldLimits.NameMaxLength);

        // Act
        var result = _validator.Normalize(BuildInput(name: $"  {name}  "));

        // Assert
        result.Name.Should().Be(name);
    }

    [Test]
    public void NormalizeRejectsDescriptionLongerThanLimit()
    {
        // Act
        var act = () => _validator.Normalize(
            BuildInput(description: new string('a', FieldLimits.DescriptionMaxLength + 1)));

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Recipe description cannot be longer than*");
    }

    [Test]
    public void NormalizeRejectsMissingPreparationSteps()
    {
        // Act
        var empty = () => _validator.Normalize(BuildInput(steps: []));
        var missing = () => _validator.Normalize(new CreateRecipeDto
        {
            Name = "Soup", PreparationSteps = null!, RecipeIngredients = [Ingredient()], Categories = [Guid.NewGuid()]
        });

        // Assert
        empty.Should().Throw<ArgumentException>().WithMessage("*at least one preparation step*");
        missing.Should().Throw<ArgumentException>().WithMessage("*at least one preparation step*");
    }

    [TestCase("")]
    [TestCase("   ")]
    public void NormalizeRejectsBlankPreparationStep(string step)
    {
        // Act
        var act = () => _validator.Normalize(BuildInput(steps: ["Boil", step]));

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Preparation step cannot be blank.*");
    }

    [Test]
    public void NormalizeRejectsPreparationStepLongerThanLimit()
    {
        // Act
        var act = () => _validator.Normalize(
            BuildInput(steps: [new string('a', FieldLimits.PreparationStepMaxLength + 1)]));

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Preparation step cannot be longer than*");
    }

    [Test]
    public void NormalizeRejectsMissingIngredients()
    {
        // Act
        var empty = () => _validator.Normalize(BuildInput(ingredients: []));
        var missing = () => _validator.Normalize(new CreateRecipeDto
        {
            Name = "Soup", PreparationSteps = ["Boil"], RecipeIngredients = null!, Categories = [Guid.NewGuid()]
        });

        // Assert
        empty.Should().Throw<ArgumentException>().WithMessage("*at least one ingredient*");
        missing.Should().Throw<ArgumentException>().WithMessage("*at least one ingredient*");
    }

    [Test]
    public void NormalizeRejectsNullIngredientEntry()
    {
        // Act
        var act = () => _validator.Normalize(BuildInput(ingredients: [null!]));

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("*null entries*");
    }

    [TestCase(0)]
    [TestCase(-5)]
    public void NormalizeRejectsQuantityNotGreaterThanZero(decimal quantity)
    {
        // Act
        var act = () => _validator.Normalize(BuildInput(ingredients: [Ingredient(quantity: quantity)]));

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Ingredient quantity must be greater than zero.*");
    }

    [Test]
    public void NormalizeAcceptsSmallPositiveQuantity()
    {
        // Act
        var act = () => _validator.Normalize(BuildInput(ingredients: [Ingredient(quantity: 0.01m)]));

        // Assert
        act.Should().NotThrow();
    }

    [Test]
    public void NormalizeRejectsUnknownUnit()
    {
        // Act
        var act = () => _validator.Normalize(BuildInput(ingredients: [Ingredient(unit: (UnitDto)99)]));

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Unit '99' is not a known unit.*");
    }

    [Test]
    public void NormalizeRejectsSameIngredientTwice()
    {
        // Arrange
        var ingredientId = Guid.NewGuid();

        // Act
        var act = () => _validator.Normalize(BuildInput(ingredients:
        [
            Ingredient(ingredientId, unit: UnitDto.Gram),
            Ingredient(ingredientId, unit: UnitDto.Kilogram)
        ]));

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("*same ingredient more than once*");
    }

    [Test]
    public void NormalizeRejectsMissingCategories()
    {
        // Act
        var empty = () => _validator.Normalize(BuildInput(categories: []));
        var missing = () => _validator.Normalize(new CreateRecipeDto
        {
            Name = "Soup", PreparationSteps = ["Boil"], RecipeIngredients = [Ingredient()], Categories = null!
        });

        // Assert
        empty.Should().Throw<ArgumentException>().WithMessage("*at least one category*");
        missing.Should().Throw<ArgumentException>().WithMessage("*at least one category*");
    }

    private static CreateRecipeIngredientDto Ingredient(Guid? id = null, decimal quantity = 1, UnitDto unit = UnitDto.Gram) =>
        new() { Ingredient = id ?? Guid.NewGuid(), Quantity = quantity, Unit = unit };

    private static CreateRecipeDto BuildInput(
        string name = "Soup",
        string description = "Description",
        IReadOnlyList<string>? steps = null,
        IReadOnlyList<CreateRecipeIngredientDto>? ingredients = null,
        IReadOnlyList<Guid>? categories = null) =>
        new()
        {
            Name = name,
            Description = description,
            PreparationSteps = steps ?? ["Boil"],
            RecipeIngredients = ingredients ?? [Ingredient()],
            Categories = categories ?? [Guid.NewGuid()]
        };
}
