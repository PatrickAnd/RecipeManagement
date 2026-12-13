using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class CreateCategoryDtoTests
{
    [Test]
    public void StoresCategoryNameAndDescription()
    {
        // Arrange
        var dto = new CreateCategoryDto();

        // Act
        dto.Name = "Dinner";
        dto.Description = "Evening meals";

        // Assert
        dto.Name.Should().Be("Dinner");
        dto.Description.Should().Be("Evening meals");
    }
}
