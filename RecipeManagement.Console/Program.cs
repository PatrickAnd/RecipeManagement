using Microsoft.Extensions.DependencyInjection;
using RecipeManagement.Console;
using RecipeManagement.Console.Formatting;
using RecipeManagement.Console.Interaction;
using RecipeManagement.Console.Menus;

var databasePath = args.Length > 0
    ? Path.GetFullPath(args[0])
    : Path.Combine(Environment.CurrentDirectory, "recipes.db");
var databaseDirectory = Path.GetDirectoryName(databasePath);
if (!string.IsNullOrEmpty(databaseDirectory))
    Directory.CreateDirectory(databaseDirectory);

var services = new ServiceCollection();
services.AddRecipeManagement(options => options.ConnectionString = $"Data Source={databasePath}");
services.AddSingleton<ConsolePrompt>()
    .AddSingleton<RecipeFormatter>()
    .AddSingleton<Session>()
    .AddSingleton<Menu>()
    .AddSingleton<ConsoleApp>()
    .AddScoped<AdminMenu>()
    .AddScoped<IngredientMenu>()
    .AddScoped<CategoryMenu>()
    .AddScoped<RecipeMenu>();

await using var provider = services.BuildServiceProvider(
    new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
await provider.GetRequiredService<ConsoleApp>().RunAsync();
