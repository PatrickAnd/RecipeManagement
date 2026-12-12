namespace RecipeManagement.Library.Contracts;

public class IngredientDto
{
    public Guid Id { get; internal set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
