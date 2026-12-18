using System.Text.Json;
using System.Text.Json.Serialization;

namespace Kontor.Services;

/// <summary>
/// Exports a stored document to PDF (see <see cref="PdfConversion"/>) and remembers the last layout
/// in ".kontor/pdf-settings.json" in the documents folder.
/// Converts the file as saved, so unsaved changes in an editor are not included.
/// </summary>
public sealed class PdfExporter(DocumentStore store, ILogger<PdfExporter> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    /// <summary>Where the last export settings are kept.</summary>
    public string SettingsPath => Path.Combine(store.RootPath, ".kontor", "pdf-settings.json");

    /// <summary>Notebooks (.mxnb) have no converter; PDFs need none.</summary>
    public static bool CanExport(DocumentKind kind) => kind is
        DocumentKind.Document or DocumentKind.Spreadsheet or DocumentKind.Presentation
        or DocumentKind.Markdown or DocumentKind.Json;

    /// <summary>"Brief.docx" → "Brief.pdf".</summary>
    public static string PdfNameFor(string fileName) => Path.GetFileNameWithoutExtension(fileName) + ".pdf";

    /// <summary>The layout of the last export, or the defaults.</summary>
    public async Task<PdfExportSettings> LoadSettingsAsync(CancellationToken ct = default)
    {
        if (!File.Exists(SettingsPath))
            return PdfExportSettings.CreateDefault();
        try
        {
            await using var file = File.OpenRead(SettingsPath);
            return await JsonSerializer.DeserializeAsync<PdfExportSettings>(file, JsonOptions, ct) ?? PdfExportSettings.CreateDefault();
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            logger.LogWarning(ex, "Ignoring unreadable {Path}", SettingsPath);
            return PdfExportSettings.CreateDefault();
        }
    }

    /// <summary>Writes the PDF of <paramref name="fileName"/> to <paramref name="pdfName"/>, replacing an existing file.</summary>
    public async Task ExportAsync(string fileName, string pdfName, PdfExportSettings settings, CancellationToken ct = default)
    {
        await SaveSettingsAsync(settings, ct);

        var resolved = PdfConversion.Resolve(settings, fileName, DateTime.Now);
        using var input = await store.ReadAsync(fileName, ct);
        using var output = new MemoryStream();
        // The conversion is CPU-bound; keep it off the circuit's synchronization context.
        await Task.Run(() => PdfConversion.Convert(fileName, input, output, resolved, ct), ct);
        output.Position = 0;
        await store.SaveAsync(pdfName, output, ct);
        logger.LogInformation("Exported {FileName} to {PdfName}", fileName, pdfName);
    }

    private async Task SaveSettingsAsync(PdfExportSettings settings, CancellationToken ct)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            await File.WriteAllTextAsync(SettingsPath, JsonSerializer.Serialize(settings, JsonOptions), ct);
        }
        catch (IOException ex)
        {
            // Not worth failing the export over.
            logger.LogWarning(ex, "Could not save {Path}", SettingsPath);
        }
    }
}
