# API-Referenz

Beschreibt alle öffentlichen Typen der Bibliothek `RecipeManagement.Library`. Installation, Start und Architektur stehen in der [README](../README.md).

## Öffentliche API

Fachliche Vorgänge werden über die Serviceschnittstellen ausgeführt. Service-Implementierungen, Repositories, EF-Core-Kontexte und Domänenobjekte sind Implementierungsdetails. `AddRecipeManagement` dient ausschließlich der Registrierung; `IDatabaseInitializer` wird für die Datenbankinitialisierung verwendet.

Die öffentlichen Typen liegen in drei Namespaces:

| Namespace | Inhalt |
|---|---|
| `RecipeManagement.Library` | Serviceschnittstellen, `IDatabaseInitializer` und `RecipeManagementOptions` |
| `RecipeManagement.Library.Contracts` | Datenübertragungsobjekte, `UnitDto` und der Anmeldenachweis `AuthenticatedUser` |
| `RecipeManagement.Library.Exceptions` | Fachliche Ausnahmen |

Die EF-Core-Migrationen in `RecipeManagement.Library.Persistence.Migrations` sind ebenfalls öffentlich, weil EF Core sie so erzeugt. Sie gehören nicht zur API und werden nur von `IDatabaseInitializer` angewendet.

`AddRecipeManagement` liegt nach .NET-Konvention im Namespace `Microsoft.Extensions.DependencyInjection` und ist damit überall verfügbar, wo `IServiceCollection` verwendet wird.

### Registrierung und Initialisierung

```csharp
using Microsoft.Extensions.DependencyInjection;
using RecipeManagement.Library;

var services = new ServiceCollection();
services.AddRecipeManagement(options => options.ConnectionString = "Data Source=rezepte.db");

using var provider = services.BuildServiceProvider();
await using var scope = provider.CreateAsyncScope();

var initializer = scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>();
var adminPasswort = await initializer.RequiresAdminPasswordAsync()
	? AdminPasswortAbfragen()
	: null;
await initializer.InitializeAsync(adminPasswort);

var benutzerService = scope.ServiceProvider.GetRequiredService<IUserService>();
```

`AddRecipeManagement(IServiceCollection, Action<RecipeManagementOptions>)` registriert die Services und die SQLite-Persistenz. `RecipeManagementOptions.ConnectionString` enthält die SQLite-Verbindungszeichenfolge. Sie wird beim ersten Zugriff auf die Optionen geprüft, spätestens beim Erzeugen des ersten Datenbankkontexts: Ist sie leer, nicht lesbar oder fehlt `Data Source`, wird eine `OptionsValidationException` ausgelöst. `IDatabaseInitializer.InitializeAsync(adminPassword, token)` wendet ausstehende EF-Core-Migrationen an und richtet das geschützte Systemkonto `admin` ein.

Das Passwort dieses Kontos legt die Anwendung bei der Ersteinrichtung fest; es gibt kein Standardpasswort. `IDatabaseInitializer.RequiresAdminPasswordAsync(token)` wendet ebenfalls die Migrationen an und gibt `true` zurück, solange das Konto noch nicht existiert oder noch kein Passwort hat. Nur dann wird `adminPassword` verwendet; sonst wird der Parameter ignoriert, ein vorhandenes Passwort also nie überschrieben. Wird ein Passwort benötigt, fehlt aber (`null`), löst `InitializeAsync` eine `InvalidOperationException` aus; ein ungültiges Passwort (siehe [Eingabevalidierung](#eingabevalidierung)) führt zu einer `ArgumentException`, und das Konto wird nicht angelegt. Die Konsolenanwendung fragt das Passwort beim ersten Start ab.

### Protokollierung

Die Bibliothek protokolliert über `ILogger<T>`; die Ausgabeziele legt der Host mit eigenen Protokollanbietern fest.

| Ereignis-ID | Ebene | Ereignis | Felder |
|---|---|---|---|
| 1 | Information | Migrationen angewendet | `Count`, `Migrations` |
| 2 | Information | Systemkonto `admin` angelegt | `UserId` |
| 3 | Information | Passwort des Systemkontos bei der Ersteinrichtung gesetzt | `UserId` |
| 4 | Information | Konto angelegt | `UserId` (anlegendes Konto), `NewUserId` |
| 5 | Information | Konto gelöscht | `UserId` (löschendes Konto), `TargetUserId` |
| 6 | Information | Passwort geändert | `UserId` |
| 7 | Warning | Anmeldung fehlgeschlagen | `Username` |
| 8 | Warning | Falsches aktuelles Passwort beim Ändern des Passworts | `UserId` |
| 9 | Warning | Ändern oder Löschen eines fremden Rezepts verweigert | `UserId`, `RecipeId`, `OwnerId` |
| 10 | Warning | Ändern oder Löschen einer fremden Kategorie verweigert | `UserId`, `CategoryId`, `OwnerId` |

Passwörter werden nie protokolliert, ungültige Eingaben, Namenskonflikte und Regelverstöße ebenfalls nicht.

Alle Service-Methoden sind asynchron und akzeptieren optional einen `CancellationToken`.

## Services und Methoden

Alle Vorgänge bezeichnen Benutzer, Rezepte, Kategorien und Zutaten über ihre ID. Nur die `GetByName…`- und `GetByUsernameAsync`-Methoden suchen über den Namen; ihre Ergebnisse liefern die ID für alle weiteren Aufrufe. Jede Methode erwartet als ersten Parameter `user`, den mit `AuthenticateAsync` erhaltenen Anmeldenachweis des anfragenden Kontos (einzige Ausnahme: `IUserService.AuthenticateAsync`). Fehlt er (`null`), wird `ArgumentNullException` ausgelöst; wurde das Konto seit der Anmeldung gelöscht, `NotFoundException`. Listen werden nach Name sortiert zurückgegeben.

### `IUserService`

Jedes Konto hat einen Benutzernamen und ein Passwort. Gespeichert wird nur ein gesalzener Hash, nie das Passwort selbst. `AuthenticateAsync` prüft Benutzername und Passwort und liefert ein `AuthenticatedUser`. Diesen Anmeldenachweis erwarten alle Vorgänge eines angemeldeten Kontos statt einer Benutzer-ID. Er hat keinen öffentlichen Konstruktor, nur die Bibliothek erzeugt ihn. Wer lediglich eine ID kennt, etwa aus `GetAllAsync`, kann damit nicht im Namen dieses Kontos handeln. Neue Konten legt ein angemeldeter Benutzer an; das erste Konto ist `admin` aus der Ersteinrichtung. Rezepte und Kategorien gehören jeweils dem Konto, das sie angelegt hat; `RecipeDto.Owner` und `CategoryDto.Owner` nennen es.

| Methode | Zweck und Ergebnis |
|---|---|
| `CreateAsync(AuthenticatedUser user, string username, string password, CancellationToken)` | Legt einen Benutzer mit Passwort an und gibt ein `UserDto` zurück. Ungültige Namen oder Passwörter (siehe [Eingabevalidierung](#eingabevalidierung)) führen zu `ArgumentException`; ein bereits verwendeter Name zu `NameConflictException`. Der Name des Systemkontos (`admin`) ist reserviert und führt unabhängig von der Groß- und Kleinschreibung zu `RuleViolationException`. |
| `AuthenticateAsync(string username, string password, CancellationToken)` | Meldet einen Benutzer an und gibt den Anmeldenachweis `AuthenticatedUser` zurück. Bei unbekanntem Benutzer oder falschem Passwort wird `AuthenticationFailedException` mit derselben Meldung ausgelöst, damit sich nicht erkennen lässt, welche Namen existieren. Das gilt auch für einen leeren Benutzernamen. |
| `ChangePasswordAsync(AuthenticatedUser user, string currentPassword, string newPassword, CancellationToken)` | Ändert das Passwort, wenn `currentPassword` stimmt; sonst wird `AuthenticationFailedException` ausgelöst. Ein ungültiges neues Passwort führt zu `ArgumentException`. |
| `GetByUsernameAsync(AuthenticatedUser user, string username, CancellationToken)` | Sucht nach Benutzername; bei keinem Treffer wird `NotFoundException` ausgelöst. |
| `GetAllAsync(AuthenticatedUser user, CancellationToken)` | Gibt alle Benutzer zurück, sortiert nach Benutzername. |
| `DeleteAsync(AuthenticatedUser user, Guid targetUserId, CancellationToken)` | Löscht das Konto `targetUserId` mit seinen Rezepten und Kategorien; `user` ist das anfragende Benutzerkonto. Bei unbekanntem Benutzer wird `NotFoundException` ausgelöst. `RuleViolationException` wird beim Systemkonto ausgelöst und wenn Rezepte anderer Benutzer eine Kategorie des Kontos verwenden. |

### `IRecipeService`

Erstellt und verwaltet Rezepte eines Benutzers. Beim Anlegen, Ändern und Löschen ist `user` der Eigentümer. Lesen dürfen alle registrierten Benutzer; die optionale `ownerId` wählt das Konto, dessen Rezepte gelesen werden, ohne Angabe das eigene.

| Methode | Zweck und Ergebnis |
|---|---|
| `CreateAsync(AuthenticatedUser user, CreateRecipeDto recipe, CancellationToken)` | Erstellt ein Rezept und gibt das gespeicherte `RecipeDto` zurück. Jede vorhandene Kategorie kann verwendet werden, auch die eines anderen Benutzers. Ungültige Eingaben (siehe [Eingabevalidierung](#eingabevalidierung)) führen zu `ArgumentException`, ein bereits verwendeter Rezeptname zu `NameConflictException`. |
| `UpdateAsync(AuthenticatedUser user, Guid recipeId, CreateRecipeDto recipe, CancellationToken)` | Aktualisiert ein selbst angelegtes Rezept und gibt es zurück. Bei fehlendem Rezept wird `NotFoundException` ausgelöst, bei einem Rezept eines anderen Benutzers `AccessDeniedException`. |
| `GetByIdAsync(AuthenticatedUser user, Guid recipeId, CancellationToken)` | Gibt das Rezept zurück, unabhängig davon, wem es gehört. Bei fehlendem Rezept wird `NotFoundException` ausgelöst. |
| `GetAllAsync(AuthenticatedUser user, Guid? ownerId, CancellationToken)` | Gibt alle Rezepte des eigenen Kontos oder des Kontos `ownerId` zurück. Bei unbekanntem Konto wird `NotFoundException` ausgelöst. |
| `GetByNameAsync(AuthenticatedUser user, string name, CancellationToken)` | Gibt das Rezept mit diesem global eindeutigen Namen zurück, auch wenn es einem anderen Benutzer gehört, oder `null`, wenn kein Rezept mit diesem Namen existiert. |
| `DeleteAsync(AuthenticatedUser user, Guid recipeId, CancellationToken)` | Löscht ein selbst angelegtes Rezept. Bei fehlendem Rezept wird `NotFoundException` ausgelöst, bei einem Rezept eines anderen Benutzers `AccessDeniedException`. |
| `GetByCategoryAsync(AuthenticatedUser user, Guid categoryId, Guid? ownerId, CancellationToken)` | Gibt die Rezepte des eigenen Kontos oder des Kontos `ownerId` zurück, die der Kategorie zugeordnet sind. Bei unbekannter Kategorie oder unbekanntem Konto wird `NotFoundException` ausgelöst. |
| `GetByIngredientAsync(AuthenticatedUser user, Guid ingredientId, Guid? ownerId, CancellationToken)` | Gibt die Rezepte des eigenen Kontos oder des Kontos `ownerId` zurück, die die Zutat enthalten. Bei unbekannter Zutat oder unbekanntem Konto wird `NotFoundException` ausgelöst. |
| `MarkFavoriteAsync(AuthenticatedUser user, Guid recipeId, CancellationToken)` | Markiert das Rezept als Favorit. Ist es bereits ein Favorit, ändert sich nichts; wiederholte Aufrufe sind also unschädlich. Auch eigene Rezepte können Favoriten sein. Bei fehlendem Rezept wird `NotFoundException` ausgelöst. |
| `UnmarkFavoriteAsync(AuthenticatedUser user, Guid recipeId, CancellationToken)` | Entfernt das Rezept aus den Favoriten. Ist es kein Favorit, ändert sich nichts. Bei fehlendem Rezept wird `NotFoundException` ausgelöst. |
| `GetFavoriteRecipesAsync(AuthenticatedUser user, CancellationToken)` | Gibt die Favoriten des Benutzers zurück. |

### `ICategoryService`

Verwaltet die Kategorien. Kategorienamen sind systemweit eindeutig, und jede Kategorie ist für alle Benutzer sichtbar und kann ihren Rezepten zugeordnet werden. Ändern und löschen darf eine Kategorie nur das Konto, das sie angelegt hat; eine Änderung wirkt auch auf die Rezepte anderer Benutzer. Solange ein Rezept die Kategorie verwendet, auch ein fremdes, kann sie nicht gelöscht werden.

| Methode | Zweck und Ergebnis |
|---|---|
| `CreateAsync(AuthenticatedUser user, CreateCategoryDto category, CancellationToken)` | Erstellt eine Kategorie und gibt das gespeicherte `CategoryDto` zurück. Ungültige Eingaben (siehe [Eingabevalidierung](#eingabevalidierung)) führen zu `ArgumentException`, ein bereits verwendeter Kategoriename zu `NameConflictException`. |
| `UpdateAsync(AuthenticatedUser user, Guid categoryId, CreateCategoryDto category, CancellationToken)` | Aktualisiert eine selbst angelegte Kategorie und gibt sie zurück. Bei fehlender Kategorie wird `NotFoundException` ausgelöst, bei einer Kategorie eines anderen Benutzers `AccessDeniedException`. |
| `GetAsync(AuthenticatedUser user, Guid categoryId, CancellationToken)` | Gibt die Kategorie zurück; bei fehlender Kategorie wird `NotFoundException` ausgelöst. |
| `GetByNameAsync(AuthenticatedUser user, string name, CancellationToken)` | Gibt die Kategorie zurück oder `null`, wenn keine Kategorie mit diesem Namen existiert. |
| `GetAllAsync(AuthenticatedUser user, CancellationToken)` | Gibt alle Kategorien zurück. |
| `DeleteAsync(AuthenticatedUser user, Guid categoryId, CancellationToken)` | Löscht eine selbst angelegte Kategorie. Bei fehlender Kategorie wird `NotFoundException` ausgelöst, bei einer Kategorie eines anderen Benutzers `AccessDeniedException` und bei einer verwendeten Kategorie `RuleViolationException`. |

### `IIngredientService`

Verwaltet die globale Zutatenliste, die alle Benutzer gemeinsam verwenden. Zutatennamen sind bibliotheksweit eindeutig. Zutaten können nicht geändert oder gelöscht werden.

| Methode | Zweck und Ergebnis |
|---|---|
| `CreateAsync(AuthenticatedUser user, CreateIngredientDto ingredient, CancellationToken)` | Legt eine Zutat an und gibt das gespeicherte `IngredientDto` zurück. Ungültige Eingaben (siehe [Eingabevalidierung](#eingabevalidierung)) führen zu `ArgumentException`, ein bereits verwendeter Zutatenname zu `NameConflictException`. |
| `GetByNameAsync(AuthenticatedUser user, string name, CancellationToken)` | Gibt die Zutat zurück oder `null`, wenn der Name nicht gefunden wird. |
| `GetAllAsync(AuthenticatedUser user, CancellationToken)` | Gibt alle Zutaten zurück. |

## Datenübertragungsobjekte

Die Service-Schnittstellen verwenden ausschließlich die folgenden öffentlichen Datenübertragungsobjekte (`RecipeManagement.Library.Contracts`). Bis auf `AuthenticatedUser` sind alle unveränderliche Records (`sealed record` mit `init`-Eigenschaften): Sie werden per Objektinitialisierer erzeugt, eine geänderte Kopie entsteht mit `with`. Eingabe- und Ergebnistypen sind getrennt; IDs werden von der Bibliothek erzeugt.

| Typ | Eigenschaften |
|---|---|
| `UserDto` | Ergebnis: `Id`, `Username`. |
| `AuthenticatedUser` | Anmeldenachweis aus `IUserService.AuthenticateAsync`: `Id`, `Username`. Kein Record, sondern eine versiegelte Klasse ohne öffentlichen Konstruktor, damit ihn nur die Bibliothek erzeugen kann. |
| `CreateIngredientDto` | Eingabe für das Anlegen einer Zutat: `Name`, `Description`. |
| `IngredientDto` | Ergebnis: `Id`, `Name`, `Description`. |
| `CreateCategoryDto` | Eingabe für Erstellung und Aktualisierung einer Kategorie: `Name`, `Description`. |
| `CategoryDto` | Ergebnis: `Id`, `Name`, `Description`, `Owner` (`UserDto` des Kontos, das die Kategorie angelegt hat und sie ändern und löschen darf). |
| `CreateRecipeDto` | Eingabe für Erstellung und Aktualisierung eines Rezepts: `Name`, `Description`, `PreparationSteps` (geordnete Zubereitungsschritte), `RecipeIngredients` (`CreateRecipeIngredientDto`) und `Categories` (Kategorie-IDs). |
| `RecipeDto` | Ergebnis: `Id`, `Name`, `Description`, `PreparationSteps`, `RecipeIngredients` (`RecipeIngredientDto`), `Categories` (`CategoryDto`) und `Owner` (`UserDto` des Kontos, das das Rezept angelegt hat und es ändern und löschen darf). |
| `CreateRecipeIngredientDto` | Eingabe einer Rezeptzutat: `Ingredient` (Zutaten-ID), `Quantity`, `Unit`. |
| `RecipeIngredientDto` | Ergebnis einer Rezeptzutat: `Ingredient` (`IngredientDto`), `Quantity`, `Unit`. |
| `UnitDto` | Einheit: `Gram`, `Kilogram`, `Milliliter`, `Liter`, `Teaspoon`, `Tablespoon` oder `Piece`. |

Records vergleichen Eigenschaften nach Wert. Listen-Eigenschaften (`PreparationSteps`, `RecipeIngredients`, `Categories`) werden dabei jedoch per Referenz verglichen; zwei Rezepte mit gleichen Schritten sind daher nicht automatisch gleich.

## Eingabevalidierung

Die Services prüfen alle Eingaben, bevor sie auf die Datenbank zugreifen. Verstöße führen zu `ArgumentException`; fehlt ein Eingabeobjekt oder ein Suchname ganz (`null`), wird `ArgumentNullException` ausgelöst.

- **Leerraum:** Leerraum am Anfang und Ende von Namen, Beschreibungen und Zubereitungsschritten wird entfernt, bevor geprüft und gespeichert wird. `"Suppe "` und `"Suppe"` gelten deshalb als derselbe Name. Auch Suchen nach Namen ignorieren Leerraum am Anfang und Ende.
- **Groß- und Kleinschreibung:** Benutzer-, Rezept-, Kategorie- und Zutatennamen sind ohne Rücksicht auf Groß- und Kleinschreibung eindeutig; `"Suppe"` und `"suppe"` kollidieren. Suchen und die Anmeldung ignorieren die Schreibweise ebenfalls. Das gilt nur für die Buchstaben A–Z: SQLite (`NOCASE`) unterscheidet bei Umlauten und anderen Buchstaben weiterhin, `"Äpfel"` und `"äpfel"` sind also verschiedene Namen. Gespeichert wird der Name so, wie er angelegt wurde.
- **Pflichtfelder:** Benutzer-, Rezept-, Kategorie- und Zutatennamen dürfen nicht leer sein. Beschreibungen sind optional; `null` wird als leere Beschreibung gespeichert.
- **Maximale Längen** (nach dem Entfernen von Leerraum):

  | Feld | Maximale Länge |
  |---|---|
  | Benutzername | 50 Zeichen |
  | Rezept-, Kategorie- und Zutatenname | 100 Zeichen |
  | Beschreibungen | 2000 Zeichen |
  | Einzelner Zubereitungsschritt | 2000 Zeichen |

- **Passwörter:** 8 bis 128 Zeichen, nicht nur Leerraum. Passwörter werden anders als Namen nicht getrimmt; Leerraum am Anfang und Ende gehört zum Passwort.
- **Rezepte:** mindestens ein Zubereitungsschritt, eine Zutat und eine Kategorie. Kein Zubereitungsschritt darf leer sein.
- **Rezeptkategorien:** Wird dieselbe Kategorie-ID mehrfach angegeben, wird sie zusammengeführt; das Rezept ist der Kategorie nur einmal zugeordnet. Anders als bei Zutaten führt das nicht zu einer `ArgumentException`.
- **Rezeptzutaten:** Die Menge muss größer als 0 sein, die Einheit muss ein definierter `UnitDto`-Wert sein, und jede Zutat darf in einem Rezept nur einmal vorkommen.

## Bibliotheksausnahmen

Die fachlichen Ausnahmen liegen im Namespace `RecipeManagement.Library.Exceptions` und leiten alle von der abstrakten Basisklasse `RecipeManagementException` ab. Mit `catch (RecipeManagementException)` lassen sich damit alle erwarteten fachlichen Fehler gemeinsam abfangen:

- `NotFoundException`: Ein Benutzer, Rezept, eine Kategorie oder Zutat wurde nicht gefunden.
- `NameConflictException`: Ein global eindeutiger Benutzer-, Rezept-, Zutaten- oder Kategoriename ist bereits vergeben.
- `AuthenticationFailedException`: Benutzername und Passwort passen nicht zusammen, oder beim Ändern des Passworts ist das aktuelle Passwort falsch.
- `AccessDeniedException`: Ein Benutzer will ein Rezept oder eine Kategorie ändern oder löschen, das beziehungsweise die ein anderer Benutzer angelegt hat.
- `RuleViolationException`: Eine Geschäftsregel verbietet die Aktion, etwa das Löschen einer verwendeten Kategorie, des Systemkontos oder eines Kontos, dessen Kategorien andere Benutzer verwenden.

Ungültige Eingaben (siehe [Eingabevalidierung](#eingabevalidierung)) führen zu den .NET-Ausnahmen `ArgumentException` beziehungsweise `ArgumentNullException`. Alle anderen Ausnahmen deuten auf einen Programm- oder Infrastrukturfehler hin und werden nicht verschluckt.
