namespace RecipeManagement.Library.Contracts;

public class RecipeIngredientDto : RecipeIngredientBaseDto
{
    public IngredientDto Ingredient { get; init; } = null!;
}
