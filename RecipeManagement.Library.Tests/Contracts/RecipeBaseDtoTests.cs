using FluentAssertions;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Library.Tests.Contracts;

[TestFixture]
public class RecipeBaseDtoTests
{
    [Test]
    public void RecipeDerivedContractsShareNameDescriptionAndOrderedSteps()
    {
        // Arrange
        RecipeBaseDto input = new CreateRecipeDto();
        RecipeBaseDto output = new RecipeDto();

        // Act
        input.Name = "Rice bowl";
        input.Description = "Simple meal";
        output.Name = input.Name;
        output.Description = input.Description;
        var steps = new[] { "Cook", "Serve" };
        input = new CreateRecipeDto { Name = input.Name, Description = input.Description, PreparationSteps = steps };
        output = new RecipeDto { Name = input.Name, Description = input.Description, PreparationSteps = steps };

        // Assert
        input.Name.Should().Be("Rice bowl");
        input.Description.Should().Be("Simple meal");
        input.PreparationSteps.Should().Equal("Cook", "Serve");
        output.Name.Should().Be(input.Name);
        output.Description.Should().Be(input.Description);
        output.PreparationSteps.Should().Equal(input.PreparationSteps);
    }
}
