namespace RecipeManagement.Library.Services.Validation;

internal static class TextRules
{
    internal static string Required(string? value, int maxLength, string label, string paramName) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException($"{label} cannot be blank.", paramName)
            : WithinLength(value.Trim(), maxLength, label, paramName);

    internal static string Optional(string? value, int maxLength, string label, string paramName) =>
        WithinLength(value?.Trim() ?? string.Empty, maxLength, label, paramName);

    internal static string Lookup(string value, string paramName)
    {
        ArgumentNullException.ThrowIfNull(value, paramName);
        return value.Trim();
    }

    private static string WithinLength(string value, int maxLength, string label, string paramName) =>
        value.Length <= maxLength ? value
            : throw new ArgumentException($"{label} cannot be longer than {maxLength} characters.", paramName);
}
