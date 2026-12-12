namespace RecipeManagement.Library.Contracts;

public class CreateRecipeDto : RecipeBaseDto
{
    public IReadOnlyList<CreateRecipeIngredientDto> RecipeIngredients { get; init; } = [];

    public IReadOnlyList<Guid> Categories { get; init; } = [];
}
