using System.Runtime.CompilerServices;

namespace RecipeManagement.Library.Services.Validation;

internal interface IInputValidator<T>
{
    T Normalize(T input, [CallerArgumentExpression(nameof(input))] string paramName = "");
}
