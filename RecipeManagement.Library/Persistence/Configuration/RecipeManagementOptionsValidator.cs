using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;

namespace RecipeManagement.Library.Persistence.Configuration;

internal sealed class RecipeManagementOptionsValidator : IValidateOptions<RecipeManagementOptions>
{
    public ValidateOptionsResult Validate(string? name, RecipeManagementOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ConnectionString))
            return ValidateOptionsResult.Fail("The SQLite connection string must not be empty.");

        SqliteConnectionStringBuilder builder;
        try
        {
            builder = new SqliteConnectionStringBuilder(options.ConnectionString);
        }
        catch (Exception exception) when (exception is ArgumentException or FormatException)
        {
            return ValidateOptionsResult.Fail($"The SQLite connection string is invalid: {exception.Message}");
        }

        return string.IsNullOrWhiteSpace(builder.DataSource)
            ? ValidateOptionsResult.Fail("The SQLite connection string must specify a Data Source.")
            : ValidateOptionsResult.Success;
    }
}
