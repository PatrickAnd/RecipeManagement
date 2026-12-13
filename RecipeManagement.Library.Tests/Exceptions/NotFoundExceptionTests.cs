using FluentAssertions;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Tests.Exceptions;

[TestFixture]
public class NotFoundExceptionTests
{
    [Test]
    public void PreservesMessageAndIsALibraryException()
    {
        // Arrange
        const string message = "Recipe was not found.";

        // Act
        var exception = new NotFoundException(message);

        // Assert
        exception.Should().BeAssignableTo<RecipeManagementException>();
        exception.Message.Should().Be(message);
    }
}
