using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Persistence;
using RecipeManagement.Library.Persistence.Configuration;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services;
using RecipeManagement.Library.Services.Validation;

namespace RecipeManagement.Library.DependencyInjection;

/// <summary>Enthält Erweiterungsmethoden zum Registrieren der Rezeptverwaltungsbibliothek.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>Registriert die Rezeptverwaltungsdienste und konfiguriert die SQLite-Persistenz.</summary>
    /// <param name="services">Der Dienstesammlung, der die Bibliotheksdienste hinzugefügt werden.</param>
    /// <param name="configure">Aktion zum Festlegen der Persistenzoptionen.</param>
    /// <remarks>
    /// Die Verbindungszeichenfolge wird beim ersten Zugriff auf die Optionen geprüft, spätestens beim Erzeugen des ersten
    /// Datenbankkontexts. Ist sie leer, nicht lesbar oder fehlt <c>Data Source</c>, wird eine
    /// <see cref="OptionsValidationException"/> ausgelöst.
    /// </remarks>
    public static IServiceCollection AddRecipeManagement(this IServiceCollection services, Action<PersistenceOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        services.Configure(configure)
            .AddSingleton<IValidateOptions<PersistenceOptions>, PersistenceOptionsValidator>()
            .AddDbContext<RecipeDbContext>((provider, options) =>
        {
            var persistenceOptions = provider
                .GetRequiredService<IOptions<PersistenceOptions>>()
                .Value;

            options.UseSqlite(persistenceOptions.ConnectionString);
        });

        services.AddScoped<IDatabaseInitializer, DatabaseInitializer>()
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
            .AddSingleton<IUsernameValidator, UsernameValidator>();

        return services;
    }
}
