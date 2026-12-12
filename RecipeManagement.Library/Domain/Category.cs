namespace RecipeManagement.Library.Domain;

internal class Category
{
    public Guid Id { get; init; }

    public User User { get; init; } = null!;

    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;
}
