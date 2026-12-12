using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Contracts;

public class CreateRecipeDto
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public IReadOnlyList<string> PreparationSteps { get; init; } = [];

    public IReadOnlyList<RecipeIngredientDto> RecipeIngredients { get; init; } = [];

    public IReadOnlyList<Guid> Categories { get; init; } = [];
}
