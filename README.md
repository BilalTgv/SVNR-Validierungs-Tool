# SVNR-Validierungs-Tool

Web-Anwendung zur Validierung österreichischer Sozialversicherungsnummern (SVNR),
umgesetzt mit **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core** und **SQLite**.

Die Anwendung prüft eine SVNR auf drei Ebenen (Format, Prüfziffer, Geburtsdatum),
erzeugt nach der Prüfung einen QR-Code und speichert jede Prüfung in einer Historie.

---

## Inhalt

1. [Funktionen](#funktionen)
2. [Installation (Schritt für Schritt)](#installation-schritt-für-schritt)
3. [Bedienung](#bedienung)
4. [Aufbau der SVNR und Prüfalgorithmus](#aufbau-der-svnr-und-prüfalgorithmus)
5. [Projektstruktur (MVC)](#projektstruktur-mvc)
6. [Datenbank](#datenbank)
7. [Verwendete Packages](#verwendete-packages)
8. [Tests](#tests)

---

## Funktionen

### 1. Eingabeformular mit Echtzeit-Validierung
- Eingabefelder für **Sozialversicherungsnummer** (10-stellig) und **Geburtsdatum** (TT.MM.JJJJ).
- Bereits **während der Eingabe** wird geprüft (kurz nach jeder Tipppause):
  - Felder werden grün (korrekt) bzw. rot (Fehler) markiert, darunter steht eine klare Meldung.
  - Rechts zeigt eine Checkliste den Stand der drei Prüfschritte.
- Beim Geburtsdatum werden die Punkte automatisch ergänzt (`01011980` → `01.01.1980`).
- Zusätzlich prüft der Server beim Absenden noch einmal (Pflichtfelder, Datumsformat,
  Datum nicht in der Zukunft) – die Echtzeit-Prüfung ist also nur eine Hilfe, keine Voraussetzung.

### 2. SVNR-Validierung (drei Ebenen)
| Ebene | Was wird geprüft? |
|---|---|
| **a) Format** | genau 10 Ziffern, nur Ziffern, erste Ziffer der Laufnummer ≠ 0 (Leerzeichen wie in `1237 010180` sind erlaubt) |
| **b) Prüfziffer** | Modulo-11-Verfahren mit den österreichischen Gewichtungsfaktoren, Vergleich mit der 4. Stelle |
| **c) Geburtsdatum** | letzte 6 Ziffern (TTMMJJ) gegen das eingegebene Geburtsdatum, inkl. Überlauf-Monate 13/14/15 |

Die SVNR ist nur **gültig**, wenn alle drei Ebenen bestanden sind.

### 3. QR-Code
Nach jeder Prüfung wird ein QR-Code erzeugt (mind. 300 × 300 Pixel) und direkt auf der Seite angezeigt.
Er enthält:

```
SVNR-Validierung
SVNR: 1237010180
Geburtsdatum: 01.01.1980
Validiert am: 14.12.2026 10:15:30
Status: GÜLTIG
```

### 4. Validierungs-Historie
- Jede abgeschickte Prüfung (gültig **und** ungültig) wird in der SQLite-Datenbank gespeichert.
- Seite **Historie**: Tabelle mit SVNR, Geburtsdatum, Zeitstempel, Status und Button
  **„QR-Code anzeigen"**, sortiert nach „neueste zuerst".
- Der QR-Code kann jederzeit erneut angezeigt werden, **ohne neue Validierung**:
  Der Inhalt des QR-Codes ist in der Datenbank gespeichert und wird nur wieder als Bild ausgegeben.

---

## Installation (Schritt für Schritt)

### Voraussetzungen
- [.NET SDK 10](https://dotnet.microsoft.com/download) (`dotnet --version` muss `10.x` anzeigen)
- Git
- Optional: Visual Studio 2022/2026 mit der Workload „ASP.NET und Webentwicklung"

Eine eigene SQLite-Installation ist **nicht** nötig – SQLite ist im NuGet-Paket enthalten.

### Variante A: Visual Studio
1. Repository klonen:
   ```bash
   git clone <URL-des-Repositorys>
   ```
2. `SvnrValidierungsTool.sln` in Visual Studio öffnen.
3. `SvnrValidierungsTool` als Startprojekt festlegen (ist normalerweise schon so).
4. Mit **F5** (bzw. „http"/„https"-Profil) starten.
   Die NuGet-Pakete werden automatisch wiederhergestellt, die Datenbank wird beim ersten Start angelegt.

### Variante B: Kommandozeile
1. Repository klonen und in den Ordner wechseln:
   ```bash
   git clone <URL-des-Repositorys>
   cd SVNR-Validierungs-Tool
   ```
2. Pakete wiederherstellen:
   ```bash
   dotnet restore
   ```
3. Anwendung starten:
   ```bash
   dotnet run --project src/SvnrValidierungsTool
   ```
4. Im Browser öffnen: <http://localhost:5003>

### Datenbank
- Beim Start werden automatisch alle **Migrationen** angewendet (`db.Database.Migrate()` in `Program.cs`).
  Die Datei `svnr.db` entsteht im Projektordner `src/SvnrValidierungsTool/`.
- Ist die Tabelle leer, werden **Testdaten** eingespielt (Seeder, siehe `Data/DbSeeder.cs`).
  Abschalten in `appsettings.json`:
  ```json
  "Testdaten": { "Einspielen": false }
  ```
- Datenbank zurücksetzen: Anwendung beenden, `svnr.db` löschen, neu starten.
- Migrationen manuell ausführen (optional):
  ```bash
  dotnet tool restore
  dotnet ef database update --project src/SvnrValidierungsTool
  ```

---

## Bedienung

1. **Prüfen** (Startseite): SVNR und Geburtsdatum eingeben. Die Live-Prüfung zeigt sofort,
   ob Format, Prüfziffer und Geburtsdatum stimmen.
2. **„Prüfen und speichern"** klicken → Ergebnisseite mit Status, den drei Prüfschritten und dem QR-Code.
3. **Historie**: alle bisherigen Prüfungen; mit **„QR-Code anzeigen"** wird der gespeicherte QR-Code geöffnet.

Beispieldaten zum Ausprobieren:

| SVNR | Geburtsdatum | Ergebnis |
|---|---|---|
| `1237010180` | 01.01.1980 | gültig (Beispiel aus der Aufgabenstellung) |
| `4564150395` | 15.03.1995 | gültig |
| `3111290200` | 29.02.2000 | gültig (Schalttag) |
| `7535221303` | 22.12.2003 | gültig (Überlauf-Monat 13) |
| `1234010180` | 01.01.1980 | ungültig – falsche Prüfziffer |
| `1237010180` | 01.02.1980 | ungültig – Geburtsdatum passt nicht |
| `0123010180` | 01.01.1980 | ungültig – Laufnummer beginnt mit 0 |

---

## Aufbau der SVNR und Prüfalgorithmus

```
1 2 3 7 0 1 0 1 8 0
└─┬─┘ │ └────┬────┘
  │   │      └── Geburtsdatum TTMMJJ: 01.01.80
  │   └───────── Prüfziffer: 7
  └───────────── Laufnummer: 123 (erste Ziffer ≠ 0)
```

### Prüfziffer (Modulo 11)
Jede Ziffer wird mit ihrem Gewichtungsfaktor multipliziert, die 4. Stelle (Prüfziffer) zählt nicht mit:

| Stelle | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---|---|---|---|---|---|---|---|---|---|
| Faktor | 3 | 7 | 9 | – | 5 | 8 | 4 | 2 | 1 | 6 |
| Beispiel `1237010180` | 1·3 | 2·7 | 3·9 | | 0·5 | 1·8 | 0·4 | 1·2 | 8·1 | 0·6 |

Summe = 3 + 14 + 27 + 0 + 8 + 0 + 2 + 8 + 0 = **62** → 62 mod 11 = **7** → Prüfziffer 7 ✓

Ergibt der Rest **10**, gibt es keine gültige Prüfziffer – solche Laufnummern werden nicht vergeben,
die SVNR ist ungültig.

### Besonderheiten
- **Überlauf-Monate (13, 14, 15):** Werden an einem Tag mehr als 999 Personen geboren, reichen die
  Laufnummern nicht aus. Dann wird statt des echten Monats 13, 14 oder 15 eingetragen.
  Beim Abgleich werden in diesem Fall nur **Tag und Jahr** verglichen; der Monat passt zu jedem Monat.
- **100-Jährige:** Die SVNR enthält nur ein zweistelliges Jahr. 1925 und 2025 ergeben beide `25`.
  Verglichen werden daher nur die letzten beiden Ziffern des Geburtsjahres.
- Das Geburtsdatum muss ein echtes Datum sein (z. B. kein 31.02.), darf nicht in der Zukunft
  und nicht vor 1900 liegen.

---

## Projektstruktur (MVC)

```
SVNR-Validierungs-Tool/
├── SvnrValidierungsTool.sln
├── docs/
│   └── schema.sql                   SQL-Skript der Tabelle (aus der Migration erzeugt)
├── src/SvnrValidierungsTool/
│   ├── Program.cs                   Start, Dependency Injection, Migration + Seeder
│   ├── appsettings.json             Connection-String, Testdaten an/aus
│   ├── Models/
│   │   └── SvnrPruefung.cs          Entity der Historie-Tabelle            (Model)
│   ├── Data/
│   │   ├── AppDbContext.cs          EF-Core-Kontext, Zeitstempel           (Model)
│   │   ├── DbSeeder.cs              Testdaten
│   │   └── Migrations/              Migration "ErstelleSvnrPruefungen"
│   ├── Services/                                                           (Model / Logik)
│   │   ├── SvnrValidator.cs         Format-, Prüfziffer- und Datumsprüfung
│   │   ├── SvnrPruefergebnis.cs     Ergebnis-Klassen der Prüfung
│   │   ├── QrCodeService.cs         QR-Code-Inhalt und PNG-Erzeugung
│   │   └── SvnrPruefungService.cs   Prüfen + QR + Speichern, Historie laden
│   ├── Validation/
│   │   ├── GeburtsdatumAttribute.cs Eigene Validierungsregel (Custom Validation Attribute)
│   │   └── GeburtsdatumParser.cs    Einlesen/Prüfen von TT.MM.JJJJ
│   ├── ViewModels/                  Daten für die Views (Formular, Ergebnis, Historie, Live-JSON)
│   ├── Controllers/                                                        (Controller)
│   │   ├── HomeController.cs        Formular, Ergebnis, Live-Validierung
│   │   └── HistorieController.cs    Historie und QR-Code aus der Historie
│   ├── Views/                                                              (View)
│   │   ├── Home/Index.cshtml        Eingabeformular + Live-Prüfung
│   │   ├── Home/Ergebnis.cshtml     Ergebnis + QR-Code
│   │   ├── Historie/Index.cshtml    Tabelle aller Prüfungen
│   │   ├── Historie/QrCode.cshtml   QR-Code einer gespeicherten Prüfung
│   │   └── Shared/                  Layout, Partials (_QrCode, _Pruefschritte)
│   └── wwwroot/
│       ├── js/svnr-live.js          Echtzeit-Validierung (fetch an /Home/Live)
│       └── css/site.css
└── tests/SvnrValidierungsTool.Tests/  xUnit-Tests
```

### Ablauf einer Prüfung
1. **View** `Home/Index` – der Benutzer tippt. `svnr-live.js` schickt die Eingaben per `fetch` an
   `HomeController.Live`. Der Controller fragt den `SvnrValidator` und gibt das Ergebnis als JSON zurück
   (es wird nichts gespeichert). Die Prüflogik existiert dadurch **nur einmal** – in C# auf dem Server.
2. Absenden → `HomeController.Index (POST)`: ModelState prüft Pflichtfelder und das
   `[Geburtsdatum]`-Attribut. Dann ruft der Controller `SvnrPruefungService.PruefenUndSpeichernAsync` auf:
   Validierung → QR-Inhalt → Speichern in SQLite.
3. Redirect auf `Home/Ergebnis/{id}` (Post-Redirect-Get, damit beim Neuladen nicht doppelt gespeichert wird).
4. `HistorieController` liest die Einträge sortiert aus und erzeugt aus den gespeicherten
   QR-Code-Daten das Bild erneut.

---

## Datenbank

Tabelle **`SvnrPruefungen`** (SQLite, angelegt durch die EF-Core-Migration, siehe auch `docs/schema.sql`):

| Spalte | Typ | Bedeutung |
|---|---|---|
| `Id` | INTEGER, PK | fortlaufende Nummer |
| `Svnr` | TEXT | Sozialversicherungsnummer |
| `Geburtsdatum` | TEXT (Datum) | eingegebenes Geburtsdatum |
| `IstGueltig` | INTEGER (bool) | Validierungsergebnis gültig/ungültig |
| `Fehlerbeschreibung` | TEXT, NULL | Grund bei ungültigem Ergebnis |
| `QrCodeDaten` | TEXT | Inhalt des QR-Codes (daraus wird das Bild erzeugt) |
| `ValidiertAm` | TEXT (Datum/Zeit) | Zeitstempel der Validierung (Index für die Sortierung) |
| `ErstelltAm` | TEXT (Datum/Zeit) | entspricht `created_at`, wird automatisch gesetzt |
| `GeaendertAm` | TEXT (Datum/Zeit) | entspricht `updated_at`, wird automatisch gesetzt |

`ErstelltAm`/`GeaendertAm` werden in `AppDbContext.SaveChanges` automatisch befüllt.

Neue Migration erstellen (nach Änderungen am Model):
```bash
dotnet tool restore
dotnet ef migrations add <Name> --project src/SvnrValidierungsTool --output-dir Data/Migrations
```

---

## Verwendete Packages

| Package | Version | Zweck |
|---|---|---|
| `Microsoft.EntityFrameworkCore.Sqlite` | 10.0.16 | ORM (Entity Framework Core) mit SQLite-Datenbank |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.16 | Werkzeuge zum Erstellen der Migrationen |
| `dotnet-ef` (lokales Tool, `dotnet-tools.json`) | 10.0.16 | Kommandozeile für Migrationen (`dotnet ef ...`) |
| `QRCoder` | 1.9.0 | Erzeugung der QR-Codes als PNG |
| Bootstrap | 5 (im Template enthalten, `wwwroot/lib`) | CSS-Framework für Layout und Formulare |
| `xunit`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk` | – | Unit-Tests |

---

## Tests

Die Prüflogik ist mit xUnit getestet (gültige/ungültige SVNR, alle Formatfehler, Rest 10,
Überlauf-Monate, 100-Jährige, Datumsformat, QR-Code-Größe):

```bash
dotnet test
```

In Visual Studio: **Test → Test-Explorer → Alle Tests ausführen**.
