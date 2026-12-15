# Recipe Management

*[Deutsche Version](README.md)*

A .NET 10 class library for recipes, categories, ingredients and users with persistent storage in SQLite, plus a console application that demonstrates the library. All public methods, data transfer objects, input rules and exceptions are described in the [API reference](docs/API.en.md).

## Quick start

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). No database has to be installed.

```powershell
git clone https://github.com/PatrickAnd/RecipeManagement.git
cd RecipeManagement
dotnet build
dotnet test
dotnet run --project RecipeManagement.Console
```

The console creates the database `recipes.db` in the current directory and applies pending migrations automatically. To use a different location, pass it as an argument:

```powershell
dotnet run --project RecipeManagement.Console -- C:\Data\recipes.db
```

### First start

The console's user interface is in German; menu names are given below with their English meaning.

1. The console asks for a password for the system account `admin` (twice, 8 to 128 characters). There is no default password; an empty entry cancels the setup.
2. Log in with `admin` and that password.
3. Create more accounts under **Admin → Benutzer hinzufügen** (add user). To log in with another account, exit the application with **0** and start it again.

The main menu offers **Zutaten** (ingredients, the global list), **Kategorien** (categories), **Rezepte** (recipes: create, edit, delete, queries by account, category and ingredient, favorites) and **Admin** (create and delete users, change your own password). Errors from the library, such as a duplicate recipe name, are shown with their message; the application keeps running.

## Using the library

The library does not depend on any user interface. Any .NET 10 application, whether console, desktop app, website or web API, registers it with `AddRecipeManagement`, supplies the SQLite connection string and from then on works only with the service interfaces:

```csharp
using Microsoft.Extensions.DependencyInjection;
using RecipeManagement.Library;
using RecipeManagement.Library.Contracts;

await using var provider = new ServiceCollection()
    .AddRecipeManagement(options => options.ConnectionString = "Data Source=recipes.db")
    .BuildServiceProvider();
await using var scope = provider.CreateAsyncScope();
var services = scope.ServiceProvider;

var initializer = services.GetRequiredService<IDatabaseInitializer>();
await initializer.InitializeAsync(await initializer.RequiresAdminPasswordAsync() ? AskForAdminPassword() : null);

var users = services.GetRequiredService<IUserService>();
await users.CreateAsync("anna", "annas-password");
var anna = await users.AuthenticateAsync("anna", "annas-password");

var flour = await services.GetRequiredService<IIngredientService>()
    .CreateAsync(anna, new CreateIngredientDto { Name = "Flour" });
var cakes = await services.GetRequiredService<ICategoryService>()
    .CreateAsync(anna, new CreateCategoryDto { Name = "Cakes" });

var recipes = services.GetRequiredService<IRecipeService>();
await recipes.CreateAsync(anna, new CreateRecipeDto
{
    Name = "Sponge cake",
    PreparationSteps = ["Mix the batter", "Bake for 45 minutes"],
    RecipeIngredients = [new CreateRecipeIngredientDto { Ingredient = flour.Id, Quantity = 500, Unit = UnitDto.Gram }],
    Categories = [cakes.Id]
});
var cakeRecipes = await recipes.GetByCategoryAsync(anna, cakes.Id);
```

`AskForAdminPassword()` stands for the host asking for the admin password; it is only needed during first-time setup. All methods with their rules and exceptions are described in the [API reference](docs/API.en.md).

## Architecture

| Project | Purpose |
|---|---|
| `RecipeManagement.Library` | The library: all business logic, validation, login and storage |
| `RecipeManagement.Console` | Demo application; uses only the public API and contains no business logic |
| `RecipeManagement.Library.Tests` | Unit tests of the services, validators, domain objects and repositories against an in-memory SQLite database |
| `RecipeManagement.Library.IntegrationTests` | Tests that use the library as a consumer would, through `AddRecipeManagement` and the service interfaces |

The library's layers build on each other like this:

```mermaid
flowchart TD
    Host["Application (e.g. console, web API)"] -->|"AddRecipeManagement, IDatabaseInitializer"| Api
    Api["Public API<br/>Service interfaces · Contracts (DTOs) · Exceptions"] --> Services
    Services["Services<br/>Validation · Mapping · Security"] --> Domain["Domain<br/>Entities with business rules"]
    Services --> Repos["Persistence/Repositories"]
    Repos --> Ef["EF Core RecipeDbContext<br/>EntityConfigurations · Migrations"]
    Ef --> Db[("SQLite")]
```

- **Public API:** Only the service interfaces (`IUserService`, `IRecipeService`, `ICategoryService`, `IIngredientService`), `IDatabaseInitializer`, `RecipeManagementOptions`, the registration method `AddRecipeManagement`, the DTOs in `Contracts` and the exceptions in `Exceptions` are public. Everything else is `internal`. The only exception are the migrations generated by EF Core; they are not part of the API.
- **Services** check the login, validate and normalize input, enforce the permission rules and convert domain objects into DTOs.
- **Domain** contains the entities. Their properties have private setters; changes go through methods that keep the rules.
- **Persistence** encapsulates EF Core: one repository per aggregate, fluent table configuration, migrations, and translation of database errors into library exceptions.
- **DependencyInjection:** `AddRecipeManagement` registers everything. Services, repositories and the `DbContext` are scoped, so the library works in desktop applications as well as in a web API (one scope per request).

The console follows the same principle: `Program.cs` is the composition root, every menu action runs in its own DI scope, and only `ConsolePrompt` accesses the console.

## Design decisions

- **Login object instead of user ID.** `IUserService.AuthenticateAsync` returns an `AuthenticatedUser` that only the library can create. All operations of a logged-in account require this object. That way the compiler already enforces the requirement that only registered users may manage recipes, and a known ID is not enough to act on behalf of another account.
- **Passwords** are stored only as a PBKDF2-HMAC-SHA256 hash with a random salt and 600,000 iterations. The system account `admin` gets its password from the host during first-time setup; there is no default password.
- **DTOs separate from the domain.** Consumers only see immutable records. The database structure and the domain model can change without breaking the API.
- **Two-stage checks.** The services validate input before touching the database and return clear messages. The database additionally enforces unique names and referential rules (unique indexes, `ON DELETE RESTRICT`); its errors are translated into `NameConflictException` or `RuleViolationException`. This keeps the data consistent even with concurrent access.
- **Own exception hierarchy.** All expected business errors derive from `RecipeManagementException` and can be caught together. Invalid input is an `ArgumentException`; anything else is a real error and is not swallowed.
- **SQLite with EF Core.** No server installation is needed, the database is a single file, and schema changes go through versioned migrations. Names are compared with `NOCASE`, so "Soup" and "soup" cannot exist side by side.
- **Shared categories.** Category names are unique across the system, so every user sees and uses all categories. Only the user who created a category may change or delete it, and only while no recipe uses it.

## Tests and code quality

- **Unit tests** (`RecipeManagement.Library.Tests`) cover the services, validators, domain objects, repositories and the password hasher. Each test gets its own in-memory SQLite database with the real migrations, so unique indexes and foreign keys are tested too. Internal classes are reachable through `InternalsVisibleTo`.
- **Integration tests** (`RecipeManagement.Library.IntegrationTests`) use only the public API through `AddRecipeManagement`, exactly like a host. This also tests the DI registration and connected flows such as registering, logging in and changing a password.
- The tests use NUnit 4 and FluentAssertions and follow the Arrange/Act/Assert pattern. `dotnet test` runs both projects.
- All projects use nullable reference types. The code documentation is written in German.

Principles applied:

- **Dependency injection** with one composition root per application. Dependencies are passed in through constructors; only stateless helpers such as the mapping are static.
- **One responsibility per class:** validators, mapper, password hasher, repositories and services are separate.
- **Programming against interfaces:** services, repositories, validators and the hasher are wired up through interfaces, which makes them replaceable and testable in isolation.
- **Encapsulation:** implementation details are `internal`; domain objects have private setters.
- **Fail early:** input is checked before the database is involved; invalid calls end with a clear exception.

## Meeting the requirements

| Requirement | Implementation |
|---|---|
| Only registered users manage recipes | `AuthenticatedUser` as a required parameter of all recipe, category and ingredient operations |
| User management | `IUserService`: create, log in, change password, list, delete |
| Create, edit and delete recipes | `IRecipeService`; only the creator may change and delete |
| Recipe names are globally unique | Check in the service and a unique index |
| At least one step, one ingredient, one category | Validation of `CreateRecipeDto` |
| Global ingredient list, new ingredients | `IIngredientService` |
| Create, edit and delete categories; unique names | `ICategoryService` and a unique index |
| Recipes by user, category, ingredient | `GetAllAsync`, `GetByCategoryAsync`, `GetByIngredientAsync` with an optional `ownerId` |
| Favorites (optional) | `ToggleFavoriteAsync`, `GetFavoriteRecipesAsync` |
| Persistent storage | SQLite through EF Core |

## Known limitations

- **No roles.** `IUserService.CreateAsync` creates accounts without a login, and any logged-in user can delete other accounts; only `admin` is protected.
- **No password reset** and no lockout after repeated failed attempts.
- **Login only within the process.** `AuthenticatedUser` is an in-memory object without expiry. A web API would need its own session or token layer on top.
- **Ingredients** can be created but neither changed nor deleted.
- **Case** is only ignored for A–Z; SQLite distinguishes umlauts.
