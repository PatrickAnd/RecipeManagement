using RecipeManagement.Library.Domain;
using System.Runtime.CompilerServices;

namespace RecipeManagement.Library.Services.Validation;

internal class UsernameValidator : IUsernameValidator
{
    public string Normalize(string input, [CallerArgumentExpression(nameof(input))] string paramName = "")
    {
        ArgumentNullException.ThrowIfNull(input, paramName);
        return TextRules.Required(input, FieldLimits.UsernameMaxLength, "Username", paramName);
    }
}
