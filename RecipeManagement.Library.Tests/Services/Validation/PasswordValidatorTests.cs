using FluentAssertions;
using RecipeManagement.Library.Services.Validation;

namespace RecipeManagement.Library.Tests.Services.Validation;

[TestFixture]
public class PasswordValidatorTests
{
    private readonly PasswordValidator _validator = new();

    [Test]
    public void NormalizeKeepsThePasswordUnchanged()
    {
        // Act
        var result = _validator.Normalize("  spaced password  ");

        // Assert
        result.Should().Be("  spaced password  ");
    }

    [Test]
    public void NormalizeAcceptsMinimumAndMaximumLength()
    {
        // Act
        var shortest = _validator.Normalize(new string('x', 8));
        var longest = _validator.Normalize(new string('x', 128));

        // Assert
        shortest.Should().HaveLength(8);
        longest.Should().HaveLength(128);
    }

    [Test]
    public void NormalizeRejectsNullPasswordAndReportsArgumentName()
    {
        // Arrange
        string password = null!;

        // Act
        var act = () => _validator.Normalize(password);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("password");
    }

    [TestCase("", "*blank*")]
    [TestCase("        ", "*blank*")]
    [TestCase("seven77", "*at least 8*")]
    public void NormalizeRejectsBlankOrShortPassword(string password, string expectedMessage)
    {
        // Act
        var act = () => _validator.Normalize(password);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage(expectedMessage).WithParameterName("password");
    }

    [Test]
    public void NormalizeRejectsTooLongPassword()
    {
        // Arrange
        var password = new string('x', 129);

        // Act
        var act = () => _validator.Normalize(password);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("*longer than 128*").WithParameterName("password");
    }
}
