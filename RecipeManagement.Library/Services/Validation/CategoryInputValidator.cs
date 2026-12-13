using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using System.Runtime.CompilerServices;

namespace RecipeManagement.Library.Services.Validation;

internal class CategoryInputValidator : IInputValidator<CreateCategoryDto>
{
    public CreateCategoryDto Normalize(CreateCategoryDto input,
        [CallerArgumentExpression(nameof(input))] string paramName = "")
    {
        ArgumentNullException.ThrowIfNull(input, paramName);

        return new CreateCategoryDto
        {
            Name = TextRules.Required(input.Name, FieldLimits.NameMaxLength, "Category name", paramName),
            Description = TextRules.Optional(input.Description, FieldLimits.DescriptionMaxLength, "Category description", paramName)
        };
    }
}
