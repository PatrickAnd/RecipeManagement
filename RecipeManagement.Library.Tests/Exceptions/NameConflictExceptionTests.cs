using FluentAssertions;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Exceptions;

[TestFixture]
public class NameConflictExceptionTests
{
    [Test]
    public void PreservesMessageAndIsALibraryException()
    {
        // Arrange
        const string message = "Name already exists.";

        // Act
        var exception = new NameConflictException(message);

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
        var exception = new NameConflictException("message", inner);

        // Assert
        exception.InnerException.Should().BeSameAs(inner);
    }
}
