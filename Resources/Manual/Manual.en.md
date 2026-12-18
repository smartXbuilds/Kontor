# Manual

Kontor is a small office suite in the browser. It edits text documents, spreadsheets, presentations,
notebooks, Markdown and JSON files, and shows PDFs. Kontor keeps everything as normal files in one
folder. There is no database.

## Overview

| Area | Purpose |
|---|---|
| **Files** | List of all documents: create, upload, open, rename, delete |
| **Editor** | Edits one file, or two files side by side |
| **Manual** | This page |
| **Settings** | Storage location, language, version and the licenses of the packages used |

The ☰ button at the top left opens the menu. Clicking **Kontor** in the top bar always returns to the file list.

## Supported file types

| Type | Extensions | Editor |
|---|---|---|
| Document | `.docx`, `.doc`, `.rtf`, `.odt` | Word processor with ribbon |
| Spreadsheet | `.xlsx`, `.csv` | Spreadsheet |
| Presentation | `.pptx` | Slide editor |
| Notebook | `.mxnb` | Notebook with text and code cells |
| Markdown | `.md` | Text editor with live preview |
| JSON | `.json` | Text editor with tree view |
| PDF | `.pdf` | view only |

Kontor hides other files in the documents folder.

## File list

### Create a file

1. Click one of the coloured buttons at the top, e.g. **New Document**.
2. Enter a name without extension. Kontor adds the right extension.
3. **Create** opens the new file in the editor.

If the name is taken, Kontor adds a number, e.g. `Letter (2).docx`.

### Upload files

**Upload** (top right) copies up to 20 files at once, at most 200 MB each, into the documents folder.
File types Kontor does not know are skipped with a message.

### Find, sort, filter

- The chips above the list filter by file type; clicking again removes the filter.
- The search box filters by file name.
- Clicking a column header (Name, Modified, Size) sorts the list.

### Open, rename, delete

- **Open:** click a row.
- **Rename:** pencil icon at the end of the row. The extension stays.
- **Delete:** bin icon. The file is not erased but moved into the `.trash` subfolder of the documents
  folder (with date and time in front of the name). It can be restored from there with a file manager.

The folder the files are in is shown below the list.

## Editor

The top of the editor shows the file name and, when there are unsaved changes, **Unsaved changes**.
The arrow on the left goes back to the file list.

### Saving

- **Document, spreadsheet, presentation, notebook:** with the save icon or the file menu in the editor's
  ribbon. **Save as** and **Save copy** are there too; Kontor asks for a new file name and warns before
  overwriting an existing file.
- **Markdown and JSON:** save icon in the small toolbar, or **Ctrl+S**.

Kontor writes to a temporary file first and then replaces the old one. If saving fails, the previous
version stays intact.

Leaving the editor with unsaved changes asks whether to discard them.

### Markdown and JSON

The toolbar on the right switches between three views:

- **Text only**
- **Text and preview** side by side; drag the divider to resize
- **Preview only**

The preview follows your typing after a short pause. For JSON it shows an expandable tree, or an error
message if the JSON is invalid.

### Viewing PDFs

PDFs are shown, not edited.

### Two documents at once

1. Click **Open second document** at the top right of the editor.
2. Pick the second file from the list.
3. Switch between **Side by side** and **One above the other** with the two icons at the top right.

The divider between the documents can be dragged; double-clicking the horizontal divider resets the split
to 50/50. The ✕ in the header of the second document closes it.

The layout and the second document can only be changed when nothing is unsaved, because the editors are
reloaded.

## Export as PDF

The PDF icon in a file's header opens the export dialog. The saved version is exported, so the button is
disabled while there are unsaved changes.

| Setting | Meaning |
|---|---|
| Page format | A4, A5, A3, Letter or **As in document** |
| Orientation | Portrait, landscape or **As in document** |
| Margin | in millimetres; empty keeps the document's margin |
| Header and footer | one field each for left, centre and right |
| First page without header and footer | e.g. for a cover page |
| Watermark | diagonal text on every page, e.g. DRAFT |

Placeholders in header and footer:

| Placeholder | becomes |
|---|---|
| `{page}` | page number |
| `{pages}` | number of pages |
| `{datei}` | file name |
| `{datum}` | today's date |

The PDF is written as `<name>.pdf` next to the file in the documents folder. If it already exists,
Kontor asks before overwriting. After the export, **Open** in the message shows it. Kontor remembers the
last settings; **Reset** restores the defaults.

Notes:

- Slides keep their size; page format, orientation and margin do not apply to them.
- Markdown, JSON and spreadsheets without their own page setup are set to A4.
- JSON is printed as a code block.
- Notebooks have no PDF export; use the print function of the notebook editor instead.

## Storage location

All documents are normal files in the **documents folder**. The default is `Kontor` in the user's
Documents folder. The actual path is shown below the file list and in the settings.

Kontor also creates two subfolders:

| Folder | Content |
|---|---|
| `.trash` | deleted files |
| `.kontor` | internal data, e.g. `pdf-settings.json` with the last export settings |

Because they are normal files, any backup or sync tool can save them, and other programs can open them.
Kontor does not show subfolders of the documents folder.

To change the folder, set `Kontor:DocumentsPath` in `appsettings.json` or the environment variable
`Kontor__DocumentsPath` and restart Kontor. `~` stands for the home folder.

## Language and appearance

- **Language:** selector at the top right or in the settings (German, English, Spanish, French, Chinese,
  Japanese). The page reloads and the browser remembers the choice.
- **Light/dark:** sun/moon button at the top right.

## Good to know

- Kontor has no login. Run it only on your own computer or in a trusted network.
- Several people editing the same file at the same time is not supported: the last save wins.
