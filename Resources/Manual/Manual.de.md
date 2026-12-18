# Handbuch

Kontor ist eine kleine Office-Suite im Browser. Damit lassen sich Textdokumente, Tabellen, Präsentationen,
Notizbücher, Markdown- und JSON-Dateien bearbeiten und PDFs ansehen. Kontor speichert alles als normale
Dateien in einem Ordner. Eine Datenbank gibt es nicht.

## Überblick

| Bereich | Zweck |
|---|---|
| **Dateien** | Liste aller Dokumente: neu anlegen, hochladen, öffnen, umbenennen, löschen |
| **Editor** | Bearbeitet eine Datei oder zwei Dateien nebeneinander |
| **Handbuch** | Diese Seite |
| **Einstellungen** | Speicherort, Sprache, Version und die Lizenzen der verwendeten Pakete |

Das Menü öffnet sich über den Knopf ☰ oben links. Ein Klick auf **Kontor** in der Leiste führt immer zurück
zur Dateiliste.

## Unterstützte Dateiarten

| Art | Endungen | Editor |
|---|---|---|
| Dokument | `.docx`, `.doc`, `.rtf`, `.odt` | Textverarbeitung mit Menüband |
| Tabelle | `.xlsx`, `.csv` | Tabellenkalkulation |
| Präsentation | `.pptx` | Folieneditor |
| Notizbuch | `.mxnb` | Notizbuch mit Text- und Codezellen |
| Markdown | `.md` | Texteditor mit Live-Vorschau |
| JSON | `.json` | Texteditor mit Baumansicht |
| PDF | `.pdf` | nur Anzeige |

Andere Dateien im Dokumentenordner blendet Kontor aus.

## Dateiliste

### Neue Datei anlegen

1. Oben auf einen der farbigen Knöpfe klicken, z. B. **Neu: Dokument**.
2. Einen Namen ohne Endung eingeben. Die passende Endung hängt Kontor selbst an.
3. **Anlegen** öffnet die neue Datei sofort im Editor.

Ist der Name schon vergeben, hängt Kontor eine Nummer an, z. B. `Brief (2).docx`.

### Dateien hochladen

**Hochladen** (rechts oben) übernimmt bis zu 20 Dateien auf einmal, je höchstens 200 MB, in den
Dokumentenordner. Dateiarten, die Kontor nicht kennt, werden mit einem Hinweis übersprungen.

### Finden, sortieren, filtern

- Die Chips über der Liste filtern nach Dateiart; ein zweiter Klick hebt den Filter wieder auf.
- Das Suchfeld filtert nach dem Dateinamen.
- Ein Klick auf eine Spaltenüberschrift (Name, Geändert, Größe) sortiert die Liste.

### Öffnen, umbenennen, löschen

- **Öffnen:** auf eine Zeile klicken.
- **Umbenennen:** Stift-Symbol am Zeilenende. Die Endung bleibt erhalten.
- **Löschen:** Papierkorb-Symbol. Die Datei wird nicht endgültig gelöscht, sondern in den Unterordner
  `.trash` des Dokumentenordners verschoben (mit Datum und Uhrzeit vor dem Namen). Von dort lässt sie sich
  im Dateimanager zurückholen.

Unter der Liste steht, in welchem Ordner die Dateien liegen.

## Editor

Oben im Editor stehen der Dateiname und bei ungespeicherten Änderungen der Hinweis **Ungespeicherte
Änderungen**. Der Pfeil links führt zurück zur Dateiliste.

### Speichern

- **Dokument, Tabelle, Präsentation, Notizbuch:** über das Speichern-Symbol bzw. das Datei-Menü im
  Menüband des Editors. Dort gibt es auch **Speichern unter** und **Kopie speichern**; Kontor fragt dann nach
  einem neuen Dateinamen und warnt, bevor eine vorhandene Datei überschrieben wird.
- **Markdown und JSON:** Speichern-Symbol in der kleinen Werkzeugleiste oder **Strg+S**.

Kontor schreibt erst in eine temporäre Datei und ersetzt dann die alte. Bricht das Speichern ab, bleibt die
vorherige Fassung unversehrt.

Wer den Editor mit ungespeicherten Änderungen verlässt, wird vorher gefragt, ob die Änderungen verworfen
werden sollen.

> Die Menübänder der Office-Editoren sind englisch, auch wenn Kontor auf Deutsch eingestellt ist.

### Markdown und JSON

Die Werkzeugleiste rechts schaltet zwischen drei Ansichten um:

- **Nur Text**
- **Text und Vorschau** nebeneinander; der Teiler lässt sich mit der Maus verschieben
- **Nur Vorschau**

Die Vorschau folgt der Eingabe nach einer kurzen Pause. Bei JSON zeigt sie den Inhalt als aufklappbaren
Baum, bei fehlerhaftem JSON eine Fehlermeldung.

### PDF ansehen

PDFs werden nur angezeigt, nicht bearbeitet.

### Zwei Dokumente gleichzeitig

1. Im Editor oben rechts auf **Zweites Dokument öffnen** klicken.
2. Die zweite Datei aus der Liste wählen.
3. Mit den beiden Symbolen oben rechts zwischen **Nebeneinander** und **Übereinander** wechseln.

Der Teiler zwischen den Dokumenten lässt sich ziehen; ein Doppelklick auf den waagrechten Teiler setzt
die Aufteilung auf 50/50 zurück. Das ✕ im Kopf des zweiten Dokuments schließt es wieder.

Ansicht und zweites Dokument lassen sich nur wechseln, wenn nichts ungespeichert ist, weil die Editoren
dabei neu geladen werden.

## Als PDF exportieren

Das PDF-Symbol im Kopf einer Datei öffnet den Export-Dialog. Exportiert wird die gespeicherte Fassung,
deshalb ist der Knopf gesperrt, solange es ungespeicherte Änderungen gibt.

| Einstellung | Bedeutung |
|---|---|
| Seitenformat | A4, A5, A3, Letter oder **Wie im Dokument** |
| Ausrichtung | Hoch, Quer oder **Wie im Dokument** |
| Rand | in Millimetern; leer lässt den Rand des Dokuments |
| Kopf- und Fußzeile | je ein Feld links, Mitte und rechts |
| Erste Seite ohne Kopf- und Fußzeile | z. B. für ein Deckblatt |
| Wasserzeichen | schräger Text auf jeder Seite, z. B. ENTWURF |

In Kopf- und Fußzeilen werden Platzhalter ersetzt:

| Platzhalter | wird zu |
|---|---|
| `{page}` | Seitennummer |
| `{pages}` | Anzahl der Seiten |
| `{datei}` | Dateiname |
| `{datum}` | heutiges Datum |

Die PDF wird als `<name>.pdf` neben die Datei in den Dokumentenordner geschrieben. Gibt es sie schon,
fragt Kontor vor dem Überschreiben. Nach dem Export lässt sie sich direkt über **Öffnen** in der Meldung
anzeigen. Kontor merkt sich die zuletzt verwendeten Einstellungen; **Zurücksetzen** stellt die
Standardwerte wieder her.

Hinweise:

- Folien behalten ihre Größe; Seitenformat, Ausrichtung und Rand gelten dort nicht.
- Markdown, JSON und Tabellen ohne eigene Seiteneinrichtung werden auf A4 gesetzt.
- JSON erscheint als Code-Block.
- Notizbücher haben keinen PDF-Export; dafür gibt es die Druckfunktion im Notizbuch-Editor.

## Speicherort

Alle Dokumente liegen als normale Dateien im **Dokumentenordner**. Standard ist `Kontor` im
Dokumente-Ordner des Benutzers. Den tatsächlichen Pfad zeigen die Dateiliste (unten) und die
Einstellungen.

Daneben legt Kontor zwei Unterordner an:

| Ordner | Inhalt |
|---|---|
| `.trash` | gelöschte Dateien |
| `.kontor` | interne Daten, z. B. `pdf-settings.json` mit den letzten Export-Einstellungen |

Weil es normale Dateien sind, lassen sie sich mit jedem Backup- oder Sync-Werkzeug sichern und auch mit
anderen Programmen öffnen. Unterordner im Dokumentenordner zeigt Kontor nicht an.

Den Ordner ändert man über die Einstellung `Kontor:DocumentsPath` in `appsettings.json` oder die
Umgebungsvariable `Kontor__DocumentsPath`, danach Kontor neu starten. `~` steht für den Home-Ordner.

## Sprache und Darstellung

- **Sprache:** Auswahlfeld oben rechts oder in den Einstellungen (Deutsch, Englisch, Spanisch, Französisch,
  Chinesisch, Japanisch). Die Seite lädt danach neu, Kontor merkt sich die Wahl im Browser.
- **Hell/Dunkel:** Sonne/Mond-Knopf oben rechts.

## Gut zu wissen

- Kontor hat keine Anmeldung. Nur auf dem eigenen Rechner oder in einem vertrauenswürdigen Netz betreiben.
- Gleichzeitiges Bearbeiten derselben Datei durch mehrere Personen wird nicht unterstützt: wer zuletzt
  speichert, gewinnt.
