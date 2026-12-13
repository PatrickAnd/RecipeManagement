using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class UserDtoTests
{
    [Test]
    public void StoresIdAndUsername()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var dto = new UserDto { Id = id, Username = "cook" };

        // Assert
        dto.Id.Should().Be(id);
        dto.Username.Should().Be("cook");
    }
}
