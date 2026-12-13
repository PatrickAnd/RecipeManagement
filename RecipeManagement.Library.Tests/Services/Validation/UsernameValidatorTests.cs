using FluentAssertions;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Services.Validation;

namespace RecipeManagement.Library.Tests.Services.Validation;

[TestFixture]
public class UsernameValidatorTests
{
    private readonly UsernameValidator _validator = new();

    [Test]
    public void NormalizeTrimsUsername()
    {
        // Act
        var result = _validator.Normalize("  alice ");

        // Assert
        result.Should().Be("alice");
    }

    [Test]
    public void NormalizeRejectsNullUsernameAndReportsArgumentName()
    {
        // Arrange
        string username = null!;

        // Act
        var act = () => _validator.Normalize(username);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("username");
    }

    [TestCase("")]
    [TestCase("   ")]
    public void NormalizeRejectsBlankUsername(string username)
    {
        // Act
        var act = () => _validator.Normalize(username);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Username cannot be blank.*")
            .WithParameterName("username");
    }

    [Test]
    public void NormalizeEnforcesLengthLimit()
    {
        // Act
        var atLimit = _validator.Normalize(new string('a', FieldLimits.UsernameMaxLength));
        var tooLong = () => _validator.Normalize(new string('a', FieldLimits.UsernameMaxLength + 1));

        // Assert
        atLimit.Should().HaveLength(FieldLimits.UsernameMaxLength);
        tooLong.Should().Throw<ArgumentException>().WithMessage("Username cannot be longer than 50 characters.*");
    }
}
