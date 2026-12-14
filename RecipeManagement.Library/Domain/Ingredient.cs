namespace RecipeManagement.Library.Domain;

internal class Ingredient
{
    private Ingredient() { }

    internal Ingredient(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;
}
