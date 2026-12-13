using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class CreateCategoryDtoTests
{
    [Test]
    public void StoresCategoryNameAndDescription()
    {
        // Act
        var dto = new CreateCategoryDto { Name = "Dinner", Description = "Evening meals" };

        // Assert
        dto.Name.Should().Be("Dinner");
        dto.Description.Should().Be("Evening meals");
    }
}
