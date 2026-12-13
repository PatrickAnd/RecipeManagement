using FluentAssertions;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Services.Validation;

namespace RecipeManagement.Library.Tests.Services.Validation;

[TestFixture]
public class CategoryInputValidatorTests
{
    private readonly CategoryInputValidator _validator = new();

    [Test]
    public void NormalizeTrimsTextWithoutChangingInput()
    {
        // Arrange
        var input = new CreateCategoryDto { Name = "  Dessert ", Description = " Sweet  " };

        // Act
        var result = _validator.Normalize(input);

        // Assert
        result.Name.Should().Be("Dessert");
        result.Description.Should().Be("Sweet");
        input.Name.Should().Be("  Dessert ");
    }

    [Test]
    public void NormalizeTreatsNullDescriptionAsEmpty()
    {
        // Act
        var result = _validator.Normalize(new CreateCategoryDto { Name = "Dessert", Description = null! });

        // Assert
        result.Description.Should().BeEmpty();
    }

    [Test]
    public void NormalizeRejectsNullInputAndReportsArgumentName()
    {
        // Arrange
        CreateCategoryDto category = null!;

        // Act
        var act = () => _validator.Normalize(category);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("category");
    }

    [TestCase("")]
    [TestCase("   ")]
    [TestCase(null)]
    public void NormalizeRejectsBlankName(string? name)
    {
        // Arrange
        var category = new CreateCategoryDto { Name = name! };

        // Act
        var act = () => _validator.Normalize(category);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Category name cannot be blank.*")
            .WithParameterName("category");
    }

    [Test]
    public void NormalizeRejectsTooLongText()
    {
        // Act
        var longName = () => _validator.Normalize(
            new CreateCategoryDto { Name = new string('a', FieldLimits.NameMaxLength + 1) });
        var longDescription = () => _validator.Normalize(new CreateCategoryDto
        {
            Name = "Dessert",
            Description = new string('a', FieldLimits.DescriptionMaxLength + 1)
        });

        // Assert
        longName.Should().Throw<ArgumentException>().WithMessage("Category name cannot be longer than*");
        longDescription.Should().Throw<ArgumentException>().WithMessage("Category description cannot be longer than*");
    }
}
