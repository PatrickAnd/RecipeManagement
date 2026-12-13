using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class CategoryDtoTests
{
    [Test]
    public void ExtendsCreateCategoryDataWithId()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var dto = new CategoryDto { Id = id, Name = "Dinner", Description = "Evening meals" };

        // Assert
        dto.Should().BeAssignableTo<CreateCategoryDto>();
        dto.Id.Should().Be(id);
        dto.Name.Should().Be("Dinner");
        dto.Description.Should().Be("Evening meals");
    }
}
