using FluentAssertions;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Tests.Domain;

[TestFixture]
public class UnitTests
{
    [Test]
    public void ContainsAllSupportedMeasurementUnits()
    {
        // Arrange
        var expected = new[] { Unit.Gram, Unit.Kilogram, Unit.Milliliter, Unit.Liter, Unit.Teaspoon, Unit.Tablespoon, Unit.Piece };

        // Act
        var actual = Enum.GetValues<Unit>();

        // Assert
        actual.Should().Equal(expected);
    }
}
