namespace RecipeManagement.Library.Contracts;

public class RecipeIngredientDto
{
    public Guid Ingredient { get; init; }

    public decimal Quantity { get; init; }

    public UnitDto Unit { get; init; }
}
