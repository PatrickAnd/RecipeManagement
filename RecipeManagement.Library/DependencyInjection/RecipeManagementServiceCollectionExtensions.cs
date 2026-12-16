using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RecipeManagement.Library;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Persistence;
using RecipeManagement.Library.Persistence.Configuration;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services;
using RecipeManagement.Library.Services.Security;
using RecipeManagement.Library.Services.Validation;

#pragma warning disable IDE0130 // Suppressed to make useage more discoverable.
namespace Microsoft.Extensions.DependencyInjection;
#pragma warning restore IDE0130

/// <summary>Enthält Erweiterungsmethoden zum Registrieren der Rezeptverwaltungsbibliothek.</summary>
public static class RecipeManagementServiceCollectionExtensions
{
    /// <summary>Registriert die Rezeptverwaltungsdienste und konfiguriert die SQLite-Persistenz.</summary>
    /// <param name="services">Der Dienstesammlung, der die Bibliotheksdienste hinzugefügt werden.</param>
    /// <param name="configure">Aktion zum Festlegen der Bibliotheksoptionen.</param>
    /// <remarks>
    /// Die Verbindungszeichenfolge wird beim ersten Zugriff auf die Optionen geprüft, spätestens beim Erzeugen des ersten
    /// Datenbankkontexts. Ist sie leer, nicht lesbar oder fehlt <c>Data Source</c>, wird eine
    /// <see cref="OptionsValidationException"/> ausgelöst.
    /// </remarks>
    public static IServiceCollection AddRecipeManagement(this IServiceCollection services, Action<RecipeManagementOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        return services.AddLogging()
            .Configure(configure)
            .AddSingleton<IValidateOptions<RecipeManagementOptions>, RecipeManagementOptionsValidator>()
            .AddScoped<IDatabaseInitializer, DatabaseInitializer>()
            .AddScoped<IRecipeService, RecipeService>()
            .AddScoped<IRecipeRepository, RecipeRepository>()
            .AddScoped<IIngredientService, IngredientService>()
            .AddScoped<IIngredientRepository, IngredientRepository>()
            .AddScoped<ICategoryService, CategoryService>()
            .AddScoped<ICategoryRepository, CategoryRepository>()
            .AddScoped<IUserService, UserService>()
            .AddScoped<IUserRepository, UserRepository>()
            .AddSingleton<IInputValidator<CreateRecipeDto>, RecipeInputValidator>()
            .AddSingleton<IInputValidator<CreateCategoryDto>, CategoryInputValidator>()
            .AddSingleton<IInputValidator<CreateIngredientDto>, IngredientInputValidator>()
            .AddSingleton<IUsernameValidator, UsernameValidator>()
            .AddSingleton<IPasswordValidator, PasswordValidator>()
            .AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>()
            .AddDbContext<RecipeDbContext>((provider, options) => options.UseSqlite(provider
                    .GetRequiredService<IOptions<RecipeManagementOptions>>()
                    .Value.ConnectionString));
    }
}
