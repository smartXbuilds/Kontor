# Kontor

Private Office-Suite auf Basis von Blazor Server (.NET 10), MudBlazor 9 und den
Office-Editoren aus [MudBlazor.Extensions](https://github.com/fgilde/MudBlazor.Extensions) (MIT),
ergänzt um [CodeBeam.MudBlazor.Extensions](https://github.com/CodeBeamOrg/CodeBeam.MudBlazor.Extensions)
und [MudBlazor.Markdown](https://github.com/MyNihongo/MudBlazor.Markdown).

| Editor | Komponente | Formate |
|---|---|---|
| Dokument | `MudExDocumentEditor` | docx, doc, rtf, odt |
| Tabelle | `MudExSpreadsheetEditor` | xlsx, csv |
| Präsentation | `MudExSlideEditor` | pptx |
| Notizbuch | `MudExNotebookEditor` | mxnb |
| PDF (nur Anzeige) | `MudExFileDisplayPdf` (Gotho.BlazorPdf) | pdf |
| Markdown | Texteditor + `MudMarkdown`-Vorschau | md |
| JSON | Texteditor + `MudJsonTreeView` (CodeBeam) | json |

**Zwei Dokumente gleichzeitig:** Im Editor „Zweites Dokument öffnen“. Nebeneinander mit `MudSplitter`
(CodeBeam), übereinander mit `Components/Controls/VerticalSplit.razor` (MudSplitter kann nur nebeneinander).
Der Teiler lässt sich ziehen, ein Doppelklick auf den Übereinander-Teiler setzt 50/50. Ansicht wechseln geht nur ohne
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

## Starten

```bash
dotnet run --launch-profile http   # http://localhost:5018
```

## Dokumentenordner

Die Dateien liegen als normale Dateien in einem Ordner, damit sie auch ohne Kontor
nutzbar bleiben (Backup, Sync, Öffnen mit LibreOffice usw.).

- Konfiguration: `Kontor:DocumentsPath` in `appsettings.json`, oder per Umgebungsvariable
  `Kontor__DocumentsPath` (`~` wird zum Home-Ordner aufgelöst)
- Standard (leer): `<Dokumente>/Kontor` des Benutzers
- Löschen verschiebt die Datei nach `.trash/` im Dokumentenordner
- Gespeichert wird über eine temporäre Datei, die anschließend die alte Datei ersetzt.
  Ein abgebrochenes Speichern hinterlässt also keine halb geschriebene Datei.

## Aufbau

- `Services/DocumentStore.cs`: Dateiablage (Liste, Lesen, Speichern, Neu, Hochladen, Umbenennen, Löschen)
- `Services/DocumentKind.cs`: Zuordnung Dateiendung → Editor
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
- Die Editoren (Ribbon) sind englisch; MudBlazor.Extensions lokalisiert über einen eigenen Localizer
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

