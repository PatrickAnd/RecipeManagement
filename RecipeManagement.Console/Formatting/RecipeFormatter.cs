using System.Text;
using RecipeManagement.Library.Contracts;

namespace RecipeManagement.Console.Formatting;

internal static class RecipeFormatter
{
    public static string Describe(string name, string description) =>
        string.IsNullOrEmpty(description) ? name : $"{name}: {description}";

    public static string Describe(CategoryDto category) =>
        Describe($"{category.Name} (von {category.Owner.Username})", category.Description);

    public static string Format(RecipeDto recipe)
    {
        var text = new StringBuilder();
        text.AppendLine();
        text.AppendLine(Describe(recipe.Name, recipe.Description));
        text.AppendLine($"Angelegt von: {recipe.Owner.Username}");
        text.AppendLine($"Kategorien: {string.Join(", ", recipe.Categories.Select(c => c.Name))}");

        text.AppendLine("Zutaten:");
        foreach (var ingredient in recipe.RecipeIngredients)
            text.AppendLine($"- {ingredient.Ingredient.Name}: {ingredient.Quantity:0.##########} {UnitName(ingredient.Unit)}");

        text.AppendLine("Zubereitung:");
        for (var index = 0; index < recipe.PreparationSteps.Count; index++)
            text.AppendLine($"{index + 1}. {recipe.PreparationSteps[index]}");

        return text.ToString().TrimEnd();
    }

    public static string UnitName(UnitDto unit) => unit switch
    {
        UnitDto.Gram => "Gramm",
        UnitDto.Kilogram => "Kilogramm",
        UnitDto.Milliliter => "Milliliter",
        UnitDto.Liter => "Liter",
        UnitDto.Teaspoon => "Teelöffel",
        UnitDto.Tablespoon => "Esslöffel",
        UnitDto.Piece => "Stück",
        _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, "Unknown unit.")
    };
}
