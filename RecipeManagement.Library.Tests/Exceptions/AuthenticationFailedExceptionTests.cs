using FluentAssertions;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Exceptions;

[TestFixture]
public class AuthenticationFailedExceptionTests
{
    [Test]
    public void PreservesMessageAndIsALibraryException()
    {
        // Arrange
        const string message = "Invalid username or password.";

        // Act
        var exception = new AuthenticationFailedException(message);

        // Assert
        exception.Should().BeAssignableTo<RecipeManagementException>();
        exception.Message.Should().Be(message);
    }
}
