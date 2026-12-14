using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class AuthenticatedUserTests
{
    [Test]
    public void HasNoPublicConstructor()
    {
        // Act
        var constructors = typeof(AuthenticatedUser).GetConstructors();

        // Assert
        constructors.Should().BeEmpty();
    }

    [Test]
    public void PropertiesCannotBeChanged()
    {
        // Act
        var writable = typeof(AuthenticatedUser).GetProperties().Where(property => property.CanWrite);

        // Assert
        writable.Should().BeEmpty();
    }
}
