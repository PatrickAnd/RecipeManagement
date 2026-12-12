namespace RecipeManagement.Library.Contracts;

public abstract class RecipeBaseDto
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public IReadOnlyList<string> PreparationSteps { get; init; } = [];
}
