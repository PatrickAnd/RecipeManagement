# Rezeptverwaltung

Eine .NET-10-Klassenbibliothek für Rezepte, Kategorien, Zutaten und Benutzer mit dauerhafter Speicherung in SQLite, dazu eine Konsolenanwendung, die die Bibliothek vorführt. Alle öffentlichen Methoden, Datenübertragungsobjekte, Eingaberegeln und Ausnahmen beschreibt die [API-Referenz](docs/API.md).

## Schnellstart

Voraussetzung ist das [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Eine Datenbank muss nicht installiert werden.

```powershell
git clone https://github.com/PatrickAnd/RecipeManagement.git
cd RecipeManagement
dotnet build
dotnet test
dotnet run --project RecipeManagement.Console
```

Die Konsole legt die Datenbank `recipes.db` im aktuellen Verzeichnis an und wendet ausstehende Migrationen automatisch an. Ein anderer Speicherort wird als Argument übergeben:

```powershell
dotnet run --project RecipeManagement.Console -- C:\Daten\rezepte.db
```

### Erster Start

1. Die Konsole fragt nach einem Passwort für das Systemkonto `admin` (zweimal, 8 bis 128 Zeichen). Es gibt kein Standardpasswort; eine leere Eingabe bricht die Einrichtung ab.
2. Mit `admin` und diesem Passwort anmelden.
3. Unter **Admin → Benutzer hinzufügen** weitere Konten anlegen. Um sich mit einem anderen Konto anzumelden, die Anwendung über **0** beenden und neu starten.

Das Hauptmenü bietet **Zutaten** (globale Liste), **Kategorien**, **Rezepte** (anlegen, bearbeiten, löschen, Abfragen nach Konto, Kategorie und Zutat, Favoriten) und **Admin** (Benutzer anlegen und löschen, eigenes Passwort ändern). Fehler der Bibliothek, etwa ein doppelter Rezeptname oder das Löschen eines fremden Rezepts, werden mit ihrer Meldung angezeigt; die Anwendung läuft weiter.

### Beispieldaten

`RecipeManagement.Console/Beispieldaten.ps1` legt eine neue Datenbank mit Konten, Zutaten, Kategorien, Rezepten und einem Favoriten an, indem es Eingaben an die Konsole weiterleitet:

```powershell
./RecipeManagement.Console/Beispieldaten.ps1 -Datenbank demo.db
dotnet run --project RecipeManagement.Console -- demo.db
```

Konten: `admin` / `admin-passwort`, `anna` / `annas-passwort`, `berta` / `bertas-passwort`.

## Verwendung der Bibliothek

Die Bibliothek hängt von keiner Oberfläche ab. Jede .NET-10-Anwendung, ob Konsole, Desktop-App, Website oder Web-API, registriert sie mit `AddRecipeManagement`, gibt die SQLite-Verbindungszeichenfolge an und arbeitet danach nur mit den Serviceschnittstellen:

```csharp
using Microsoft.Extensions.DependencyInjection;
using RecipeManagement.Library;
using RecipeManagement.Library.Contracts;

await using var provider = new ServiceCollection()
    .AddRecipeManagement(options => options.ConnectionString = "Data Source=rezepte.db")
    .BuildServiceProvider();
await using var scope = provider.CreateAsyncScope();
var services = scope.ServiceProvider;

var initializer = services.GetRequiredService<IDatabaseInitializer>();
var adminPasswort = AdminPasswortAbfragen();
await initializer.InitializeAsync(adminPasswort);

var users = services.GetRequiredService<IUserService>();
var admin = await users.AuthenticateAsync("admin", adminPasswort);
await users.CreateAsync(admin, "anna", "annas-passwort");
var anna = await users.AuthenticateAsync("anna", "annas-passwort");

var mehl = await services.GetRequiredService<IIngredientService>()
    .CreateAsync(anna, new CreateIngredientDto { Name = "Mehl" });
var kuchen = await services.GetRequiredService<ICategoryService>()
    .CreateAsync(anna, new CreateCategoryDto { Name = "Kuchen" });

var recipes = services.GetRequiredService<IRecipeService>();
await recipes.CreateAsync(anna, new CreateRecipeDto
{
    Name = "Rührkuchen",
    PreparationSteps = ["Teig rühren", "45 Minuten backen"],
    RecipeIngredients = [new CreateRecipeIngredientDto { Ingredient = mehl.Id, Quantity = 500, Unit = UnitDto.Gram }],
    Categories = [kuchen.Id]
});
var kuchenRezepte = await recipes.GetByCategoryAsync(anna, kuchen.Id);
```

`AdminPasswortAbfragen()` steht für die Abfrage des Admin-Passworts im Host. Bei der Ersteinrichtung legt `InitializeAsync` damit das Passwort fest, danach ignoriert es den Wert; neue Konten legt hier das angemeldete Konto `admin` an. Alle Methoden mit ihren Regeln und Ausnahmen beschreibt die [API-Referenz](docs/API.md).

## Architektur

| Projekt | Aufgabe |
|---|---|
| `RecipeManagement.Library` | Die Bibliothek: gesamte fachliche Logik, Validierung, Anmeldung und Speicherung |
| `RecipeManagement.Console` | Demoanwendung; nutzt ausschließlich die öffentliche API und enthält keine fachliche Logik |
| `RecipeManagement.Library.Tests` | Unit-Tests der Services, Validatoren und Hilfsklassen gegen eine SQLite-In-Memory-Datenbank |
| `RecipeManagement.Library.IntegrationTests` | Tests, die die Bibliothek wie ein Anwender über `AddRecipeManagement` und die Serviceschnittstellen verwenden |

Die Schichten der Bibliothek bauen so aufeinander auf:

```mermaid
flowchart TD
    Host["Anwendung (z. B. Konsole, Web-API)"] -->|"AddRecipeManagement, IDatabaseInitializer"| Api
    Api["Öffentliche API<br/>Serviceschnittstellen · Contracts (DTOs) · Exceptions"] --> Services
    Services["Services<br/>Validation · Mapping · Security"] --> Domain["Domain<br/>Entitäten mit Geschäftsregeln"]
    Services --> Repos["Persistence/Repositories"]
    Repos --> Ef["EF Core RecipeDbContext<br/>EntityConfigurations · Migrations"]
    Ef --> Db[("SQLite")]
```

- **Öffentliche API:** Öffentlich sind nur die Serviceschnittstellen (`IUserService`, `IRecipeService`, `ICategoryService`, `IIngredientService`), `IDatabaseInitializer`, `RecipeManagementOptions`, die Registrierung `AddRecipeManagement`, die DTOs in `Contracts` und die Ausnahmen in `Exceptions`. Alles andere ist `internal`. Einzige Ausnahme sind die von EF Core erzeugten Migrationen; sie gehören nicht zur API.
- **Services** prüfen die Anmeldung, validieren und normalisieren Eingaben, setzen die Berechtigungsregeln durch und wandeln Domänenobjekte in DTOs um.
- **Domain** enthält die Entitäten. Ihre Eigenschaften haben private Setter; Änderungen laufen über Methoden, die die Regeln einhalten.
- **Persistence** kapselt EF Core: Repositories pro Aggregat, Fluent-Konfiguration der Tabellen, Migrationen und die Übersetzung von Datenbankfehlern in Bibliotheksausnahmen.
- **DependencyInjection:** `AddRecipeManagement` registriert alles. Services, Repositories und der `DbContext` sind scoped, damit die Bibliothek in Desktop-Anwendungen ebenso wie in einer Web-API (ein Scope pro Anfrage) funktioniert.

Die Konsole folgt demselben Prinzip: `Program.cs` ist die Composition Root, und jede Menüaktion läuft in einem eigenen DI-Scope.

## Designentscheidungen

- **Anmeldenachweis statt Benutzer-ID.** `IUserService.AuthenticateAsync` liefert ein `AuthenticatedUser`, das nur die Bibliothek erzeugen kann. Alle Vorgänge eines angemeldeten Kontos verlangen diesen Nachweis. So setzt bereits der Compiler die Anforderung „Nur registrierte Benutzer dürfen Rezepte verwalten“ durch, und eine bekannte ID genügt nicht, um im Namen eines anderen Kontos zu handeln.
- **Passwörter** werden nur als PBKDF2-HMAC-SHA256-Hash mit zufälligem Salt und 600.000 Iterationen (aktuelle Empfehlung von OWASP) gespeichert. Das Systemkonto `admin` erhält sein Passwort bei der Ersteinrichtung vom Host; ein Standardpasswort gibt es nicht.
- **DTOs getrennt von der Domäne.** Anwender sehen nur unveränderliche Records. Datenbankstruktur und Domänenmodell können sich ändern, ohne die API zu brechen.
- **Zweistufige Prüfung.** Die Services validieren Eingaben, bevor sie die Datenbank ansprechen, und liefern verständliche Meldungen. Eindeutige Namen und referenzielle Regeln sichert zusätzlich die Datenbank (eindeutige Indizes, `ON DELETE RESTRICT`); deren Fehler werden in `NameConflictException` oder `RuleViolationException` übersetzt. Dadurch bleiben die Daten auch bei gleichzeitigen Zugriffen konsistent.
- **Eigene Ausnahmehierarchie.** Alle erwarteten fachlichen Fehler leiten von `RecipeManagementException` ab und lassen sich gemeinsam abfangen. Ungültige Eingaben sind `ArgumentException`; alles andere ist ein echter Fehler und wird nicht verschluckt.
- **SQLite mit EF Core.** Keine Serverinstallation nötig, die Datenbank ist eine Datei, und Schemaänderungen laufen über versionierte Migrationen. Namen werden mit `NOCASE` verglichen, damit „Suppe“ und „suppe“ nicht nebeneinander existieren.
- **Protokollierung über `ILogger`.** Sicherheitsrelevante und administrative Ereignisse werden protokolliert, Passwörter nie; wohin, entscheidet der Host. Die Konsolenanwendung registriert keinen Protokollanbieter.
- **Geteilte Kategorien.** Kategorienamen sind systemweit eindeutig, deshalb sieht und verwendet jeder Benutzer alle Kategorien. Ändern und löschen darf sie nur, wer sie angelegt hat, und nur solange kein Rezept sie verwendet.

## Tests und Codequalität

- **Unit-Tests** (`RecipeManagement.Library.Tests`) prüfen die Services, Validatoren und Hilfsklassen wie Passwort-Hasher, Mapping und Datenbankinitialisierung. Die Services laufen dabei gegen die echten Repositories und eine eigene SQLite-In-Memory-Datenbank mit den echten Migrationen, damit auch eindeutige Indizes und Fremdschlüssel mitgeprüft werden. Interne Klassen sind über `InternalsVisibleTo` erreichbar.
- **Integrationstests** (`RecipeManagement.Library.IntegrationTests`) spielen über die öffentliche API ganze Abläufe aus Sicht eines Hosts durch, etwa Ersteinrichtung, Teilen zwischen Benutzern oder einen Neustart.
- Die Tests verwenden NUnit 4 und FluentAssertions und folgen dem Muster Arrange/Act/Assert. `dotnet test` führt beide Projekte aus.
- Alle Projekte nutzen Nullable Reference Types. Die öffentliche API ist auf Deutsch dokumentiert.

Angewandte Prinzipien:

- **Dependency Injection** mit einer Composition Root je Anwendung. Abhängigkeiten werden über den Konstruktor übergeben; statisch sind nur zustandslose Hilfsfunktionen wie das Mapping.
- **Eine Verantwortung pro Klasse:** Validatoren, Mapper, Passwort-Hasher, Repositories und Services sind getrennt.
- **Programmieren gegen Schnittstellen:** Services, Repositories, Validatoren und Hasher sind über Schnittstellen eingebunden und damit austauschbar und einzeln testbar.
- **Kapselung:** Implementierungsdetails sind `internal`, Domänenobjekte haben private Setter.
- **Früh scheitern:** Eingaben werden geprüft, bevor die Datenbank beteiligt ist; ungültige Aufrufe enden mit einer eindeutigen Ausnahme.

## Umsetzung der Anforderungen

| Anforderung | Umsetzung |
|---|---|
| Nur registrierte Benutzer verwalten Rezepte | `AuthenticatedUser` als Pflichtparameter aller Rezept-, Kategorie- und Zutatenvorgänge |
| Benutzerverwaltung | `IUserService`: anlegen, anmelden, Passwort ändern, auflisten, löschen |
| Rezepte anlegen, bearbeiten, löschen | `IRecipeService`; nur der Ersteller darf ändern und löschen |
| Rezeptnamen global eindeutig | Prüfung im Service und eindeutiger Index |
| Mindestens ein Schritt, eine Zutat, eine Kategorie | Validierung von `CreateRecipeDto` |
| Globale Zutatenliste, neue Zutaten | `IIngredientService` |
| Kategorien anlegen, bearbeiten, löschen; eindeutige Namen | `ICategoryService` und eindeutiger Index |
| Rezepte nach Nutzer, Kategorie, Zutat | `GetAllAsync`, `GetByCategoryAsync`, `GetByIngredientAsync` mit optionaler `ownerId` |
| Favoriten (optional) | `MarkFavoriteAsync`, `UnmarkFavoriteAsync`, `GetFavoriteRecipesAsync` |
| Dauerhafte Speicherung | SQLite über EF Core |

## Bekannte Grenzen

- **Keine Rollen.** Jeder angemeldete Benutzer kann Konten anlegen und andere Konten löschen; nur `admin` ist geschützt.
- **Kein Zurücksetzen von Passwörtern** und keine Sperre nach wiederholten Fehlversuchen.
- **Anmeldung nur im Prozess.** `AuthenticatedUser` ist ein Objekt im Speicher ohne Ablaufzeit. Eine Web-API bräuchte darüber eine eigene Sitzungs- oder Token-Schicht.
- **Zutaten** können angelegt, aber weder geändert noch gelöscht werden.
