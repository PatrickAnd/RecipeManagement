using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class CategoryDtoTests
{
    [Test]
    public void StoresIdNameAndDescription()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var dto = new CategoryDto { Id = id, Name = "Dinner", Description = "Evening meals" };

        // Assert
        dto.Id.Should().Be(id);
        dto.Name.Should().Be("Dinner");
        dto.Description.Should().Be("Evening meals");
    }

    [Test]
    public void ComparesByValueAndCopiesWithWith()
    {
        // Arrange
        var dto = new CategoryDto { Id = Guid.NewGuid(), Name = "Dinner", Description = "Evening meals" };

        // Act
        var same = dto with { };
        var renamed = dto with { Name = "Lunch" };

        // Assert
        same.Should().Be(dto);
        renamed.Should().NotBe(dto);
        dto.Name.Should().Be("Dinner");
    }
}
