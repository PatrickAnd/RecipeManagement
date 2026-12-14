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

    public Guid Id { get; private set; }

    public Ingredient Ingredient { get; private set; } = null!;

    public decimal Quantity { get; private set; }

    public Unit Unit { get; private set; }
}
