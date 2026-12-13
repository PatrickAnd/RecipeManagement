# Rezeptverwaltungsbibliothek

## Öffentliche API

Fachliche Vorgänge werden über die Serviceschnittstellen ausgeführt. Service-Implementierungen, Repositories, EF-Core-Kontexte und Domänenobjekte sind Implementierungsdetails. `AddRecipeManagement` dient ausschließlich der Registrierung; `IDatabaseInitializer` wird für die Datenbankinitialisierung verwendet.

### Registrierung und Initialisierung

```csharp
using Microsoft.Extensions.DependencyInjection;
using RecipeManagement.Library;
using RecipeManagement.Library.DependencyInjection;

var services = new ServiceCollection();
services.AddRecipeManagement(options =>
	options.ConnectionString = "Data Source=rezepte.db");

using var provider = services.BuildServiceProvider();
await using var scope = provider.CreateAsyncScope();

await scope.ServiceProvider
	.GetRequiredService<IDatabaseInitializer>()
	.InitializeAsync();

var benutzerService = scope.ServiceProvider.GetRequiredService<IUserService>();
```

`ServiceCollectionExtensions.AddRecipeManagement(IServiceCollection, Action<PersistenceOptions>)` registriert die Services und die SQLite-Persistenz. `PersistenceOptions.ConnectionString` enthält die SQLite-Verbindungszeichenfolge. `IDatabaseInitializer.InitializeAsync(token)` wendet ausstehende EF-Core-Migrationen an. Diese Initialisierung ist der einzige direkte Bibliothekszugriff außerhalb der Serviceschnittstellen.

Alle Service-Methoden sind asynchron und akzeptieren optional einen `CancellationToken`.

## Services und Methoden

### `IUserService`

Die Bibliothek bietet eine einfache Benutzerautorisierung: Ein Konto wird nur durch einen Benutzernamen identifiziert. Für jede Interaktion mit den Services ist die ID eines vorhandenen Kontos erforderlich. Rezepte und Kategorien sind jeweils einem Konto zugeordnet.

| Methode | Zweck und Ergebnis |
|---|---|
| `CreateAsync(string username, CancellationToken)` | Legt einen Benutzer an und gibt ein `UserDto` zurück. Leer- oder Leerraum-Namen führen zu `ArgumentException`; ein bereits verwendeter Name zu `NameConflictException`. |
| `GetAsync(Guid id, CancellationToken)` | Gibt den Benutzer zurück; bei unbekannter ID wird `KeyNotFoundException` ausgelöst. |
| `GetByUsernameAsync(string username, CancellationToken)` | Sucht nach Benutzername; bei keinem Treffer wird `KeyNotFoundException` ausgelöst. |
| `DeleteAsync(Guid id, CancellationToken)` | Löscht den Benutzer; bei unbekannter ID wird `KeyNotFoundException` ausgelöst. |

### `IRecipeService`

Erstellt und verwaltet Rezepte eines Benutzers. `userId` bezeichnet den Eigentümer.

| Methode | Zweck und Ergebnis |
|---|---|
| `CreateAsync(Guid userId, CreateRecipeDto recipe, CancellationToken)` | Erstellt ein Rezept und gibt das gespeicherte `RecipeDto` zurück. Rezeptname, Kategorien, Zutaten und Zubereitungsschritte müssen vorhanden sein; Kategorien müssen dem Benutzer gehören. Ungültige Eingaben führen zu `ArgumentException`, ein bereits verwendeter Rezeptname zu `NameConflictException`. |
| `UpdateAsync(Guid userId, Guid id, CreateRecipeDto recipe, CancellationToken)` | Aktualisiert ein eigenes Rezept und gibt es zurück. Bei fehlendem oder fremdem Rezept wird `KeyNotFoundException` ausgelöst. |
| `GetAsync(Guid userId, Guid id, CancellationToken)` | Gibt ein eigenes Rezept zurück; bei fehlendem oder fremdem Rezept wird `KeyNotFoundException` ausgelöst. |
| `GetByNameAsync(Guid userId, string name, CancellationToken)` | Gibt das Rezept mit diesem global eindeutigen Namen zurück, auch wenn es einem anderen Benutzer gehört, oder `null`, wenn kein Rezept mit diesem Namen existiert. Bei unbekanntem anfragendem Benutzer wird `KeyNotFoundException` ausgelöst. |
| `DeleteAsync(Guid userId, Guid id, CancellationToken)` | Löscht ein eigenes Rezept; bei fehlendem oder fremdem Rezept wird `KeyNotFoundException` ausgelöst. |

### `ICategoryService`

Verwaltet Kategorien eines Benutzers.

| Methode | Zweck und Ergebnis |
|---|---|
| `CreateAsync(Guid userId, CreateCategoryDto category, CancellationToken)` | Erstellt eine Kategorie und gibt das gespeicherte `CategoryDto` zurück. Ein leerer Name führt zu `ArgumentException`, ein bereits verwendeter Kategoriename zu `NameConflictException`. |
| `UpdateAsync(Guid userId, Guid id, CreateCategoryDto category, CancellationToken)` | Aktualisiert eine eigene Kategorie und gibt sie zurück. Bei fehlender oder fremder Kategorie wird `KeyNotFoundException` ausgelöst. |
| `GetAsync(Guid userId, Guid id, CancellationToken)` | Gibt eine eigene Kategorie zurück; bei fehlender oder fremder Kategorie wird `KeyNotFoundException` ausgelöst. |
| `GetByNameAsync(Guid userId, string name, CancellationToken)` | Gibt eine eigene Kategorie zurück oder `null`, wenn keine Kategorie mit diesem Namen existiert. Gehört eine namensgleiche Kategorie einem anderen Benutzer, wird `AccessDeniedException` ausgelöst. |
| `DeleteAsync(Guid userId, Guid id, CancellationToken)` | Löscht eine eigene Kategorie; bei fehlender oder fremder Kategorie wird `KeyNotFoundException` ausgelöst. |

### `IIngredientService`

Verwaltet Zutaten. Zutaten werden bibliotheksweit anhand ihres Namens wiederverwendet.

| Methode | Zweck und Ergebnis |
|---|---|
| `CreateAsync(Guid userId, IngredientDto ingredient, CancellationToken)` | Legt eine Zutat an und gibt das gespeicherte `IngredientDto` zurück. Der Benutzer muss existieren; ein leerer Name führt zu `ArgumentException`, ein bereits verwendeter Zutatenname zu `NameConflictException`. |
| `GetByNameAsync(Guid userId, string name, CancellationToken)` | Gibt die Zutat zurück oder `null`, wenn der Name nicht gefunden wird. Der Benutzer muss existieren. |

## Datenübertragungsobjekte

Die Service-Schnittstellen verwenden ausschließlich die folgenden öffentlichen Datenübertragungsobjekte (`RecipeManagement.Library.Contracts`). IDs werden von der Bibliothek erzeugt und sind in Ergebnisobjekten schreibgeschützt.

| Typ | Eigenschaften |
|---|---|
| `UserDto` | `Id`: Benutzer-ID; `Username`: Benutzername. |
| `IngredientDto` | `Id`: Zutaten-ID; `Name`: Name; `Description`: Beschreibung. Als Eingabe sind Name und Beschreibung beschreibbar. |
| `CreateCategoryDto` | `Name`: Kategoriename; `Description`: Beschreibung. Eingabe für Erstellung und Aktualisierung. |
| `CategoryDto` | Erweitert `CreateCategoryDto` um `Id`. Ergebnis der Kategorie-Services. |
| `RecipeBaseDto` | Gemeinsame Rezeptdaten: `Name`, `Description` und `PreparationSteps` (geordnete Zubereitungsschritte). |
| `CreateRecipeDto` | Erweitert `RecipeBaseDto` um `RecipeIngredients` (Zutaten, Menge und Einheit) und `Categories` (Kategorie-IDs). Eingabe für Erstellung und Aktualisierung. |
| `RecipeDto` | Erweitert `RecipeBaseDto` um `Id`, `RecipeIngredients` und `Categories` mit vollständigen Ergebnisobjekten. |
| `RecipeIngredientBaseDto` | Gemeinsame Angaben zu einer Rezeptzutat: `Quantity` und `Unit`. |
| `CreateRecipeIngredientDto` | Erweitert `RecipeIngredientBaseDto` um `Ingredient` (Zutaten-ID). |
| `RecipeIngredientDto` | Erweitert `RecipeIngredientBaseDto` um `Ingredient` (`IngredientDto`). |
| `UnitDto` | Einheit: `Gram`, `Kilogram`, `Milliliter`, `Liter`, `Teaspoon`, `Tablespoon` oder `Piece`. |

## Bibliotheksausnahmen

Die fachlichen Ausnahmen liegen im Namespace `RecipeManagement.Library.Exceptions` und können gezielt abgefangen werden:

- `NameConflictException`: Ein global eindeutiger Benutzer-, Rezept-, Zutaten- oder Kategoriename ist bereits vergeben.
- `AccessDeniedException`: Eine namensbasiert gefundene Kategorie gehört einem anderen Benutzer.

Weitere erwartete Fehler verwenden .NET-Ausnahmen: `ArgumentException` für ungültige Eingaben und `KeyNotFoundException` für nicht gefundene beziehungsweise nicht zugängliche IDs. Unerwartete Persistenzfehler werden nicht verschluckt.
