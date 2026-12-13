using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class UnitDtoTests
{
    [Test]
    public void ContainsAllSupportedMeasurementUnits()
    {
        // Arrange
        var expected = new[] { UnitDto.Gram, UnitDto.Kilogram, UnitDto.Milliliter, UnitDto.Liter,
            UnitDto.Teaspoon, UnitDto.Tablespoon, UnitDto.Piece };

        // Act
        var actual = Enum.GetValues<UnitDto>();

        // Assert
        actual.Should().Equal(expected);
    }
}
