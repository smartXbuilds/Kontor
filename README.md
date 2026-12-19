# Kontor

> **English:** A small office suite that runs entirely on your own computer. Start it with `dotnet run`, open it in
> the browser and edit Word documents, Excel spreadsheets, presentations, notebooks, Markdown and JSON files, or view
> PDFs. Your documents stay ordinary files in a folder of your choice: no account, no cloud, no external services.
> PDF export with header, footer and watermark. UI in English, German, Spanish, French, Chinese and Japanese.
> .NET 10, Blazor Server, MudBlazor 9. The documentation is in German; issues in English or German are welcome.

**Kontor ist eine kleine Office-Suite, die komplett auf dem eigenen Rechner läuft.** Man startet sie mit
`dotnet run`, öffnet sie im Browser und bearbeitet dort Word-Dokumente, Excel-Tabellen, Präsentationen,
Notizbücher, Markdown- und JSON-Dateien und sieht sich PDFs an. Alle Dokumente bleiben normale Dateien in
einem Ordner, den man selbst festlegt.

| Editor | Formate |
|---|---|
| Dokument (Textverarbeitung mit Ribbon) | docx, doc, rtf, odt |
| Tabelle | xlsx, csv |
| Präsentation | pptx |
| Notizbuch (Text- und Code-Zellen) | mxnb |
| Markdown, mit Live-Vorschau | md |
| JSON, mit Baumansicht | json |
| PDF (nur Anzeige) | pdf |

Dazu kommen ein PDF-Export mit Kopf- und Fußzeile, Seitenformat und Wasserzeichen, eine Dateiliste mit Suche
und Filtern sowie ein eingebautes Handbuch.

## Sprachen

| | Sprache | Oberfläche | Office-Editoren | Handbuch |
|---|---|:-:|:-:|:-:|
| 🇺🇸 | English (Standard) | ✓ | ✓ | ✓ |
| 🇩🇪 | Deutsch | ✓ | ✓ | ✓ |
| 🇪🇸 | Español | ✓ | ✓ | ✓ |
| 🇫🇷 | Français | ✓ | ✓ | ✓ |
| 🇨🇳 | 中文 | ✓ | ✓ | ✓ |
| 🇯🇵 | 日本語 | ✓ | ✓ | ✓ |

Umgeschaltet wird über das Dropdown in der oberen Leiste oder auf der Einstellungsseite.

## Warum Kontor?

- **Läuft lokal.** Kontor ist ein Programm auf dem eigenen Rechner. Kein Konto, keine Anmeldung, kein Abo.
- **Keine Cloud, keine Verbindung nach außen.** Dokumente werden nirgends hochgeladen. Kontor ruft keine
  externen Dienste auf, auch Schrift und Skripte werden lokal ausgeliefert (kein Google Fonts, kein CDN).
  Die einzige ausgehende Verbindung ist der optionale Telemetrie-Export an `localhost` (siehe unten), und
  der schlägt ohne laufenden Collector einfach still fehl.
- **Deine Dateien bleiben deine Dateien.** Es gibt keine Datenbank und kein eigenes Format. Jedes Dokument
  ist eine normale `.docx`, `.xlsx`, `.md` usw. im Dokumentenordner. Backup, Sync (z. B. Nextcloud oder
  Syncthing) und das Öffnen mit LibreOffice oder Word funktionieren wie immer.
- **PDF ohne Zusatzsoftware.** Der PDF-Export braucht weder LibreOffice noch einen Browser im Hintergrund.
- **Offen.** MIT-Lizenz, ausschließlich Open-Source-Pakete.

## Zwei Dokumente nebeneinander

Der praktischste Teil im Alltag: Im Editor öffnet **„Zweites Dokument öffnen“** eine zweite Datei daneben
oder darunter. Beide Dateien sind voll bearbeitbar und werden getrennt gespeichert.

- **Word und Excel nebeneinander:** den Bericht schreiben und die Zahlen dazu in der Tabelle im Blick
  behalten, ohne zwischen Fenstern zu wechseln.
- **Markdown und Notizbuch nebeneinander:** links die Notizen oder das Code-Notizbuch, rechts die
  Dokumentation, die daraus entsteht.
- Ebenso: Angebot neben Preisliste, Präsentation neben Redetext, JSON-Konfiguration neben ihrer
  Beschreibung, PDF-Vorlage neben dem eigenen Entwurf.

Der Teiler lässt sich ziehen, ein Doppelklick auf den waagrechten Teiler setzt 50/50. Umschalten zwischen
nebeneinander und übereinander geht mit einem Klick.

## Starten

Voraussetzung ist das [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --launch-profile http   # dann http://localhost:5018 im Browser öffnen
```

Ein einfaches `dotnet run` nimmt das erste Profil aus `Properties/launchSettings.json` (ebenfalls http://localhost:5018).

## Dokumentenordner

Die Dateien liegen als normale Dateien in einem Ordner, damit sie auch ohne Kontor nutzbar bleiben.

- **Standard:** `<Dokumente>/Kontor` des Benutzers (z. B. `~/Dokumente/Kontor`), wenn nichts eingestellt ist
- **Eigener Ordner:** `Kontor:DocumentsPath` in `appsettings.json`
  ```json
  { "Kontor": { "DocumentsPath": "~/Nextcloud/Büro" } }
  ```
  oder per Umgebungsvariable `Kontor__DocumentsPath=~/Nextcloud/Büro dotnet run`. `~` wird zum
  Home-Ordner aufgelöst. Nach einer Änderung Kontor neu starten.
- Der aktuell verwendete Ordner steht unter der Dateiliste und auf der Einstellungsseite.
- Löschen verschiebt die Datei nach `.trash/` im Dokumentenordner, von dort lässt sie sich zurückholen.
- In `.kontor/` liegen interne Daten, z. B. die letzten PDF-Export-Einstellungen.
- Gespeichert wird über eine temporäre Datei, die anschließend die alte Datei ersetzt.
  Ein abgebrochenes Speichern hinterlässt also keine halb geschriebene Datei.

## Technik

Blazor Server (.NET 10), MudBlazor 9 und die Office-Editoren aus
[MudBlazor.Extensions](https://github.com/fgilde/MudBlazor.Extensions) (MIT), ergänzt um
[CodeBeam.MudBlazor.Extensions](https://github.com/CodeBeamOrg/CodeBeam.MudBlazor.Extensions)
und [MudBlazor.Markdown](https://github.com/MyNihongo/MudBlazor.Markdown).

| Editor | Komponente |
|---|---|
| Dokument | `MudExDocumentEditor` |
| Tabelle | `MudExSpreadsheetEditor` |
| Präsentation | `MudExSlideEditor` |
| Notizbuch | `MudExNotebookEditor` |
| PDF (nur Anzeige) | `MudExFileDisplayPdf` (Gotho.BlazorPdf) |
| Markdown | Texteditor + `MudMarkdown`-Vorschau |
| JSON | Texteditor + `MudJsonTreeView` (CodeBeam) |

**Zwei Dokumente:** nebeneinander mit `MudSplitter` (CodeBeam), übereinander mit
`Components/Controls/VerticalSplit.razor` (MudSplitter kann nur nebeneinander). Ansicht wechseln geht nur ohne
ungespeicherte Änderungen, weil die Editoren dabei neu geladen werden.

**PDF-Export:** Der PDF-Knopf im Kopf einer Datei öffnet einen Dialog für Seitenformat, Ausrichtung, Rand,
Kopf- und Fußzeile (je links/Mitte/rechts, Platzhalter `{page}`, `{pages}`, `{datei}`, `{datum}`), „erste Seite ohne
Kopf- und Fußzeile“ und Wasserzeichen. Die letzten Einstellungen liegen in `.kontor/pdf-settings.json` im
Dokumentenordner. Die PDF wird als `<name>.pdf` neben die Datei geschrieben.
Umgewandelt wird mit [OfficeIMO](https://github.com/EvotecIT/OfficeIMO) (MIT, eigene PDF-Engine, kein LibreOffice
und kein Browser), siehe `Services/PdfConversion.cs`. Es wird die gespeicherte Fassung umgewandelt, deshalb ist der Knopf
bei ungespeicherten Änderungen gesperrt.
- `.doc` und `.csv` liest MudBlazor.Extensions ein und gibt sie als docx bzw. xlsx an OfficeIMO weiter.
- JSON wird als Code-Block gedruckt.
- „Wie im Dokument“ behält Format und Ränder der Quelle; Markdown, JSON und Tabellen ohne eigene Seiteneinrichtung
  bekommen A4.
- Folien behalten ihre Größe. Kopf-, Fußzeile und Wasserzeichen werden dort nachträglich auf die PDF gestempelt,
  weil Folien keinen Rand haben.
- Notizbücher (`.mxnb`) haben keinen Export, dafür bleibt der Druck des Notebook-Editors.

**Sprachen:** Oberfläche in `Resources/Locals.<sprache>.resx`, Office-Editoren in
`Resources/EditorTexts.<sprache>.resx` (siehe `Services/EditorLocalizer.cs`), Handbuch in
`Resources/Manual/Manual.<sprache>.md`, Kulturen in `Program.cs` (`supportedCultures`). Neue Editor-Texte nach einem
Update von MudBlazor.Extensions bleiben englisch und erscheinen im Debug-Log.

## Aufbau

- `Services/DocumentStore.cs`: Dateiablage (Liste, Lesen, Speichern, Neu, Hochladen, Umbenennen, Löschen)
- `Services/DocumentKind.cs`: Zuordnung Dateiendung → Editor
- `Services/EditorLocalizer.cs`: Übersetzung der Office-Editoren aus `Resources/EditorTexts.<sprache>.resx`
- `Components/Pages/Home.razor`: Dateiliste
- `Components/Pages/Editor.razor`: `/edit?file=<name>[&file2=<name>&layout=side|stacked]`, eine oder zwei Ansichten
- `Components/Controls/DocumentPane.razor`: eine geöffnete Datei. Wählt den Editor und übernimmt jedes
  Speichern über `SaveRequested` (lokale Downloads sind abgeschaltet). „Speichern unter“
  und Export fragen nach einem Dateinamen.
- `Components/Pages/Settings.razor`: Speicherort, Sprache, Version und Lizenzliste der Pakete
- `Components/Pages/Manual.razor`: Handbuch aus `Resources/Manual/Manual.<sprache>.md` (eingebettete Ressource)
- `Components/Controls/TextFileEditor.razor`: Text + Vorschau (Markdown, JSON), Strg+S über `wwwroot/js/kontor.js`

## Lizenzliste aktualisieren

Die Einstellungsseite zeigt `Resources/ThirdPartyLicenses.json` (eingebettet). Nach Änderungen an den
Paketreferenzen neu erzeugen:

```bash
dotnet restore && python3 tools/update-licenses.py
```

Das Skript liest `obj/project.assets.json` und die `.nuspec`-Dateien im NuGet-Cache, auch indirekte Pakete.
Pakete ohne Lizenzausdruck im nuspec stehen in `OVERRIDES` im Skript.

## Bekannte Grenzen / nächste Schritte

- Keine Anmeldung: nur lokal bzw. im vertrauenswürdigen Netz betreiben
- Keine Unterordner im Dokumentenordner
- Die Schrift Inter hat keine chinesischen/japanischen Zeichen, dafür springt die Systemschrift ein
- Kein gemeinsames Bearbeiten durch mehrere Personen

## Hinweise

- Schrift: [Inter](https://github.com/rsms/inter) (SIL Open Font License 1.1) liegt in `wwwroot/fonts/inter/` und wird
  lokal ausgeliefert, nicht von Google Fonts. Gesetzt wird sie im Theme (`MainLayout.razor`, `InterTypography`).

- `GET /files/{name}` liefert Dateien aus dem Dokumentenordner, nur lesend. Der PDF-Viewer braucht eine URL,
  weil er bei Übergabe als Stream doppelt rendert und mit einem pdf.js-Fehler abbricht.
- `pdf.worker-*.min.mjs` wird auf `_content/Gotho.BlazorPdf/` umgeleitet (Pfad-Fehler in Gotho.BlazorPdf
  in Verbindung mit MudBlazor.Extensions).

## OpenTelemetry (lokale Auswertung)

Das Template ist mit OpenTelemetry instrumentiert (Traces, Metrics, Logs für
ASP.NET Core + HttpClient) und exportiert die Daten per **OTLP/gRPC**. Ohne
laufenden Collector läuft die App unverändert weiter — der Export schlägt
lediglich fehl und wird verworfen.

Konfiguriert wird der Endpoint über:

- `OpenTelemetry:OtlpEndpoint` in `appsettings.Development.json` (Default: `http://localhost:4317`)
- oder die Standard-Umgebungsvariable `OTEL_EXPORTER_OTLP_ENDPOINT`

### Lokal auswerten mit dem .NET Aspire Dashboard

Das [Aspire Dashboard](https://learn.microsoft.com/dotnet/aspire/fundamentals/dashboard/standalone)
ist ein eigenständiger OTLP-Collector mit Web-UI für Traces, Metrics und Logs —
kein Cloud-Backend nötig.

```bash
docker run --rm -it \
  -p 18888:18888 \
  -p 4317:18889 \
  -p 4318:18890 \
  --name aspire-dashboard \
  mcr.microsoft.com/dotnet/aspire-dashboard:latest
```

- **18888** → Dashboard-UI: http://localhost:18888 (Login-Token wird beim Start in der Konsole ausgegeben)
- **4317** → OTLP/gRPC-Endpoint (passt zum Default in `appsettings.Development.json`)
- **4318** → OTLP/HTTP-Endpoint (Alternative, falls gRPC nicht durchgeht)

Danach die App starten (`dotnet run`) und im Dashboard unter *Traces*,
*Metrics* bzw. *Structured Logs* die Daten live einsehen.

Zum Stoppen: `docker stop aspire-dashboard` (Container wird durch `--rm`
automatisch entfernt).

## Lizenz

Kontor steht unter der [MIT-Lizenz](LICENSE). Die verwendeten Pakete haben eigene Lizenzen
(MIT, Apache-2.0, BSD, MPL, LGPL-2.1); die Liste zeigt die Einstellungsseite, Quelle ist
`Resources/ThirdPartyLicenses.json`. Die Schrift Inter steht unter der SIL Open Font License 1.1
(`wwwroot/fonts/inter/OFL.txt`).

