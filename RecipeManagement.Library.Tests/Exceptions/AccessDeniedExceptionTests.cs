using FluentAssertions;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Exceptions;

[TestFixture]
public class AccessDeniedExceptionTests
{
    [Test]
    public void PreservesMessageAndIsALibraryException()
    {
        // Arrange
        const string message = "Access denied.";

        // Act
        var exception = new AccessDeniedException(message);

        // Assert
        exception.Should().BeAssignableTo<RecipeManagementException>();
        exception.Message.Should().Be(message);
    }
}
