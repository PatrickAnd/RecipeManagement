namespace RecipeManagement.Library.Contracts;

public class CreateRecipeIngredientDto : RecipeIngredientBaseDto
{
    public Guid Ingredient { get; init; }
}
