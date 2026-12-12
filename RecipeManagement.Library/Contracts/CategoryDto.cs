namespace RecipeManagement.Library.Contracts;

public class CategoryDto : CreateCategoryDto
{
    public Guid Id { get; internal set; }
}
