namespace RecipeManagement.Library.Contracts;

public abstract class RecipeIngredientBaseDto
{
    public decimal Quantity { get; init; }

    public UnitDto Unit { get; init; }
}
