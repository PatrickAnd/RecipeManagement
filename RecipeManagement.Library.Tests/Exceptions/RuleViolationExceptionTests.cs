using FluentAssertions;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Exceptions;

[TestFixture]
public class RuleViolationExceptionTests
{
    [Test]
    public void PreservesMessageAndIsALibraryException()
    {
        // Arrange
        const string message = "Category is in use.";

        // Act
        var exception = new RuleViolationException(message);

        // Assert
        exception.Should().BeAssignableTo<RecipeManagementException>();
        exception.Message.Should().Be(message);
    }

    [Test]
    public void PreservesInnerException()
    {
        // Arrange
        var inner = new Exception("database error");

        // Act
        var exception = new RuleViolationException("message", inner);

        // Assert
        exception.InnerException.Should().BeSameAs(inner);
    }
}
