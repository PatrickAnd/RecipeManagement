namespace RecipeManagement.Library.Domain;

internal class RecipeIngredient
{
    private RecipeIngredient() { }

    internal RecipeIngredient(Ingredient ingredient, decimal quantity, Unit unit)
    {
        Ingredient = ingredient;
        Quantity = quantity;
        Unit = unit;
    }

    public Guid Id { get; init; }

    public Ingredient Ingredient { get; init; } = null!;

    public decimal Quantity { get; init; }

    public Unit Unit { get; init; }
}
