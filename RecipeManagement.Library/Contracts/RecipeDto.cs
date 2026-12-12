namespace RecipeManagement.Library.Contracts;

public class RecipeDto : CreateRecipeDto
{
    public Guid Id { get; internal set; }
}
