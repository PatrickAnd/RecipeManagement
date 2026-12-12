namespace RecipeManagement.Library.Domain;

internal class RecipeIngredient
{
    public Guid Id { get; init; }

    public Ingredient Ingredient { get; init; } = null!;

    public decimal Quantity { get; init; }

    public Unit Unit { get; init; }
}
