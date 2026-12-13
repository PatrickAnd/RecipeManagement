using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using System.Runtime.CompilerServices;

namespace RecipeManagement.Library.Services.Validation;

internal class IngredientInputValidator : IInputValidator<CreateIngredientDto>
{
    public CreateIngredientDto Normalize(CreateIngredientDto input,
        [CallerArgumentExpression(nameof(input))] string paramName = "")
    {
        ArgumentNullException.ThrowIfNull(input, paramName);

        return new CreateIngredientDto
        {
            Name = TextRules.Required(input.Name, FieldLimits.NameMaxLength, "Ingredient name", paramName),
            Description = TextRules.Optional(input.Description, FieldLimits.DescriptionMaxLength, "Ingredient description", paramName)
        };
    }
}
