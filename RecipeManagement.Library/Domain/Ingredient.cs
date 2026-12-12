namespace RecipeManagement.Library.Domain;

internal class Ingredient
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;
}
