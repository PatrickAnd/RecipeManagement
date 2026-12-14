using RecipeManagement.Library.Domain;
using System.Runtime.CompilerServices;

namespace RecipeManagement.Library.Services.Validation;

/// <summary>Prüft neue Passwörter. Anders als Namen werden Passwörter nicht gekürzt oder getrimmt.</summary>
internal class PasswordValidator : IPasswordValidator
{
    public string Normalize(string input, [CallerArgumentExpression(nameof(input))] string paramName = "")
    {
        ArgumentNullException.ThrowIfNull(input, paramName);

        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Password cannot be blank.", paramName);

        if (input.Length < FieldLimits.PasswordMinLength)
            throw new ArgumentException(
                $"Password must be at least {FieldLimits.PasswordMinLength} characters long.", paramName);

        if (input.Length > FieldLimits.PasswordMaxLength)
            throw new ArgumentException(
                $"Password cannot be longer than {FieldLimits.PasswordMaxLength} characters.", paramName);

        return input;
    }
}
