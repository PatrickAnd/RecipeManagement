using FluentAssertions;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Exceptions;

[TestFixture]
public class NameConflictExceptionTests
{
    [Test]
    public void PreservesMessageAndInvalidOperationSemantics()
    {
        // Arrange
        const string message = "Name already exists.";

        // Act
        var exception = new NameConflictException(message);

        // Assert
        exception.Should().BeAssignableTo<InvalidOperationException>();
        exception.Message.Should().Be(message);
    }
}
