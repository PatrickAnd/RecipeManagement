namespace RecipeManagement.Library.Domain;

internal class Recipe
{
    public Guid Id { get; init; }

    public User User { get; init; } = null!;

    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public ICollection<string> PreparationSteps { get; init; } = [];

    public ICollection<RecipeIngredient> RecipeIngredients { get; init; } = [];

    public ICollection<Category> Categories { get; init; } = [];
}
