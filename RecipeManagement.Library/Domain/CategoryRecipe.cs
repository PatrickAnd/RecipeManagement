namespace RecipeManagement.Library.Domain;

internal class CategoryRecipe
{
    public Guid CategoriesId { get; set; }

    public Category Category { get; set; } = null!;

    public Guid RecipeId { get; set; }

    public Recipe Recipe { get; set; } = null!;
}
