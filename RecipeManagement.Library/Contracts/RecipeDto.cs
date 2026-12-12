namespace RecipeManagement.Library.Contracts;

public class RecipeDto : RecipeBaseDto
{
    public Guid Id { get; internal set; }

    public IReadOnlyList<RecipeIngredientDto> RecipeIngredients { get; init; } = [];

    public IReadOnlyList<CategoryDto> Categories { get; init; } = [];
}
