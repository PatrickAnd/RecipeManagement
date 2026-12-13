namespace RecipeManagement.Library.Domain;

internal class Ingredient
{
    private Ingredient() { }

    internal Ingredient(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;
}
