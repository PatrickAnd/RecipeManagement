using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Services.Validation;

namespace RecipeManagement.Library.Tests.Services.Validation;

[TestFixture]
public class IngredientInputValidatorTests
{
    private readonly IngredientInputValidator _validator = new();

    [Test]
    public void NormalizeTrimsTextWithoutChangingInput()
    {
        // Arrange
        var input = new CreateIngredientDto { Name = " Salt  ", Description = "  Fine " };

        // Act
        var result = _validator.Normalize(input);

        // Assert
        result.Name.Should().Be("Salt");
        result.Description.Should().Be("Fine");
        input.Name.Should().Be(" Salt  ");
    }

    [Test]
    public void NormalizeRejectsNullInputAndReportsArgumentName()
    {
        // Arrange
        CreateIngredientDto ingredient = null!;

        // Act
        var act = () => _validator.Normalize(ingredient);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("ingredient");
    }

    [TestCase("")]
    [TestCase("   ")]
    [TestCase(null)]
    public void NormalizeRejectsBlankName(string? name)
    {
        // Arrange
        var ingredient = new CreateIngredientDto { Name = name! };

        // Act
        var act = () => _validator.Normalize(ingredient);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Ingredient name cannot be blank.*")
            .WithParameterName("ingredient");
    }

    [Test]
    public void NormalizeRejectsTooLongText()
    {
        // Act
        var longName = () => _validator.Normalize(
            new CreateIngredientDto { Name = new string('a', FieldLimits.NameMaxLength + 1) });
        var longDescription = () => _validator.Normalize(new CreateIngredientDto
        {
            Name = "Salt",
            Description = new string('a', FieldLimits.DescriptionMaxLength + 1)
        });

        // Assert
        longName.Should().Throw<ArgumentException>().WithMessage("Ingredient name cannot be longer than*");
        longDescription.Should().Throw<ArgumentException>().WithMessage("Ingredient description cannot be longer than*");
    }
}
