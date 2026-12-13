using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using System.Runtime.CompilerServices;

namespace RecipeManagement.Library.Services.Validation;

internal class RecipeInputValidator : IInputValidator<CreateRecipeDto>
{
    public CreateRecipeDto Normalize(CreateRecipeDto input,
        [CallerArgumentExpression(nameof(input))] string paramName = "")
    {
        ArgumentNullException.ThrowIfNull(input, paramName);

        return new CreateRecipeDto
        {
            Name = TextRules.Required(input.Name, FieldLimits.NameMaxLength, "Recipe name", paramName),
            Description = TextRules.Optional(input.Description, FieldLimits.DescriptionMaxLength, "Recipe description", paramName),
            PreparationSteps = NormalizePreparationSteps(input.PreparationSteps, paramName),
            RecipeIngredients = ValidateIngredients(input.RecipeIngredients, paramName),
            Categories = ValidateCategories(input.Categories, paramName)
        };
    }

    private static string[] NormalizePreparationSteps(IReadOnlyList<string>? steps, string paramName)
    {
        if (steps is null || steps.Count == 0)
            throw new ArgumentException("Recipe must have at least one preparation step.", paramName);

        return [.. steps.Select(step =>
            TextRules.Required(step, FieldLimits.PreparationStepMaxLength, "Preparation step", paramName))];
    }

    private static IReadOnlyList<CreateRecipeIngredientDto> ValidateIngredients(
        IReadOnlyList<CreateRecipeIngredientDto>? ingredients, string paramName)
    {
        if (ingredients is null || ingredients.Count == 0)
            throw new ArgumentException("Recipe must have at least one ingredient.", paramName);

        foreach (var ingredient in ingredients)
        {
            if (ingredient is null)
                throw new ArgumentException("Recipe ingredients cannot contain null entries.", paramName);

            if (ingredient.Quantity <= 0)
                throw new ArgumentException("Ingredient quantity must be greater than zero.", paramName);

            if (!Enum.IsDefined(ingredient.Unit))
                throw new ArgumentException($"Unit '{ingredient.Unit}' is not a known unit.", paramName);
        }

        if (ingredients.Select(ingredient => ingredient.Ingredient).Distinct().Count() != ingredients.Count)
            throw new ArgumentException("Recipe cannot contain the same ingredient more than once.", paramName);

        return ingredients;
    }

    private static IReadOnlyList<Guid> ValidateCategories(IReadOnlyList<Guid>? categories, string paramName)
    {
        if (categories is null || categories.Count == 0)
            throw new ArgumentException("Recipe must have at least one category.", paramName);

        return categories;
    }
}
