<#
.SYNOPSIS
Legt eine Beispieldatenbank an, indem es die Eingaben mehrerer Sitzungen an die Konsolenanwendung weiterleitet.

.DESCRIPTION
Jede Sitzung ist ein Programmstart mit einer Anmeldung. Die Eingaben folgen den Menüs der Konsole; ändern sich Menüs
oder Abfragen, müssen sie angepasst werden. Meldet die Konsole einen Fehler, bricht das Skript mit ihrer Ausgabe ab.

Konten: admin / admin-passwort, anna / annas-passwort, berta / bertas-passwort.

.PARAMETER Datenbank
Pfad der neuen Datenbankdatei. Sie darf noch nicht existieren.
#>
param(
    [string]$Datenbank = 'demo.db'
)

$ErrorActionPreference = 'Stop'
$konsole = $PSScriptRoot
$Datenbank = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Datenbank)

if (Test-Path $Datenbank) {
    throw "Die Datenbank '$Datenbank' existiert bereits. Zum Neuanlegen zuerst löschen."
}

# Die Konsole liest umgeleitete Eingaben in der Codepage der Konsole; PowerShell muss in derselben senden, bei UTF-8
# ohne Byte Order Mark, die sonst Teil der ersten Eingabe würde.
$codepage = [Console]::InputEncoding.CodePage
$OutputEncoding = if ($codepage -eq 65001) { [Text.UTF8Encoding]::new($false) } else { [Text.Encoding]::GetEncoding($codepage) }

dotnet build $konsole --nologo -v q
if ($LASTEXITCODE -ne 0) { throw 'Die Konsolenanwendung konnte nicht gebaut werden.' }

function Invoke-Sitzung([string]$Name, [string[]]$Eingaben) {
    $ausgabe = $Eingaben | dotnet run --project $konsole --no-build -- $Datenbank | Out-String
    if ($ausgabe -match 'konnte nicht|fehlgeschlagen|stimmen nicht|abgebrochen|angezeigte Nummer') {
        throw "Sitzung '$Name' ist fehlgeschlagen:`n$ausgabe"
    }
    Write-Host "Sitzung '$Name' abgeschlossen."
}

Invoke-Sitzung 'admin' @(
    'admin-passwort', 'admin-passwort'               # Ersteinrichtung
    'admin', 'admin-passwort'                        # Anmeldung
    '4'                                              # Admin
    '1', 'anna', 'annas-passwort'
    '1', 'berta', 'bertas-passwort'
    '0', '0'
)

Invoke-Sitzung 'anna' @(
    'anna', 'annas-passwort'
    '1'                                              # Zutaten
    '1', 'Mehl', 'Weizenmehl Type 405'
    '1', 'Zucker', ''
    '1', 'Eier', ''
    '1', 'Milch', ''
    '1', 'Butter', 'Zimmerwarm'
    '0'
    '2'                                              # Kategorien
    '1', 'Kuchen', 'Süßes aus dem Ofen'
    '1', 'Backen', ''
    '0'
    '3'                                              # Rezepte
    '1', 'Rührkuchen', 'Einfacher Kuchen'
    '1,2'                                            # Backen, Kuchen
    '1', '250', '1'                                  # Butter, 250 Gramm
    '5', '200', '1'                                  # Zucker, 200 Gramm
    '2', '4', '7'                                    # Eier, 4 Stück
    '3', '500', '1'                                  # Mehl, 500 Gramm
    ''
    'Butter und Zucker schaumig rühren'
    'Eier einzeln unterrühren'
    'Mehl unterheben'
    '45 Minuten bei 180 °C backen'
    ''
    '0', '0'
)

Invoke-Sitzung 'berta' @(
    'berta', 'bertas-passwort'
    '1'                                              # Zutaten
    '1', 'Salz', ''
    '0'
    '2'                                              # Kategorien
    '1', 'Frühstück', ''
    '0'
    '3'                                              # Rezepte
    '1', 'Pfannkuchen', 'Dünn und goldbraun'
    '1,2'                                            # Backen (von anna), Frühstück
    '3', '250', '1'                                  # Mehl, 250 Gramm
    '4', '500', '3'                                  # Milch, 500 Milliliter
    '2', '2', '7'                                    # Eier, 2 Stück
    '5', '1', '5'                                    # Salz, 1 Teelöffel
    ''
    'Teig glatt rühren'
    'In der Pfanne goldbraun ausbacken'
    ''
    '9', '2', '1'                                    # Favorit: Rührkuchen von anna
    '0', '0'
)

Write-Host "Beispieldatenbank angelegt: $Datenbank"
