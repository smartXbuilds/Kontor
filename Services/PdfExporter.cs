using MudBlazor.Extensions.Office.Document;
using MudBlazor.Extensions.Office.Spreadsheet;
using OfficeIMO.Excel;
using OfficeIMO.Excel.Pdf;
using OfficeIMO.Markdown;
using OfficeIMO.Markdown.Pdf;
using OfficeIMO.OpenDocument;
using OfficeIMO.OpenDocument.Odt.Pdf;
using OfficeIMO.PowerPoint;
using OfficeIMO.PowerPoint.Pdf;
using OfficeIMO.Rtf;
using OfficeIMO.Rtf.Pdf;
using OfficeIMO.Word;
using OfficeIMO.Word.Pdf;

namespace Kontor.Services;

/// <summary>
/// Converts a stored document to PDF with OfficeIMO (MIT, own PDF engine: no LibreOffice, no browser).
/// Converts the file as saved, so unsaved changes in an editor are not included.
/// </summary>
public sealed class PdfExporter(DocumentStore store, ILogger<PdfExporter> logger)
{
    /// <summary>Notebooks (.mxnb) have no converter; PDFs need none.</summary>
    public static bool CanExport(DocumentKind kind) => kind is
        DocumentKind.Document or DocumentKind.Spreadsheet or DocumentKind.Presentation
        or DocumentKind.Markdown or DocumentKind.Json;

    /// <summary>"Brief.docx" → "Brief.pdf".</summary>
    public static string PdfNameFor(string fileName) => Path.GetFileNameWithoutExtension(fileName) + ".pdf";

    /// <summary>Writes the PDF of <paramref name="fileName"/> to <paramref name="pdfName"/>, replacing an existing file.</summary>
    public async Task ExportAsync(string fileName, string pdfName, CancellationToken ct = default)
    {
        using var input = await store.ReadAsync(fileName, ct);
        using var output = new MemoryStream();
        // The conversion is CPU-bound; keep it off the circuit's synchronization context.
        await Task.Run(() => Convert(fileName, input, output, ct), ct);
        output.Position = 0;
        await store.SaveAsync(pdfName, output, ct);
        logger.LogInformation("Exported {FileName} to {PdfName}", fileName, pdfName);
    }

    private static void Convert(string fileName, MemoryStream input, Stream output, CancellationToken ct)
    {
        switch (Path.GetExtension(fileName).ToLowerInvariant())
        {
            case ".docx":
                WordDocument.Load(input).SaveAsPdf(output, cancellationToken: ct);
                break;
            case ".doc":
                // OfficeIMO's .doc import is not public: MudBlazor.Extensions reads it (as the editor does) into a docx.
                using (var docx = new MemoryStream())
                {
                    TextDocument.Load(input, DocumentFileFormat.Doc).Save(docx);
                    docx.Position = 0;
                    WordDocument.Load(docx).SaveAsPdf(output, cancellationToken: ct);
                }
                break;
            case ".rtf":
                RtfDocument.Load(input.ToArray(), cancellationToken: ct).SaveAsPdf(output, cancellationToken: ct);
                break;
            case ".odt":
                OdtDocument.Load(input).SaveAsPdf(output, cancellationToken: ct);
                break;
            case ".xlsx":
                ExcelDocument.Load(input).SaveAsPdf(output, cancellationToken: ct);
                break;
            case ".csv":
                // OfficeIMO reads no CSV: MudBlazor.Extensions parses it (as the spreadsheet editor does) into an xlsx.
                using (var xlsx = new MemoryStream())
                {
                    XlsxWriter.Write(CsvFormat.Read(input, null), xlsx);
                    xlsx.Position = 0;
                    ExcelDocument.Load(xlsx).SaveAsPdf(output, cancellationToken: ct);
                }
                break;
            case ".pptx":
                PowerPointDocument.Load(input).SaveAsPdf(output, cancellationToken: ct);
                break;
            case ".md":
                MarkdownDocument.Parse(ReadText(input)).SaveAsPdf(output, cancellationToken: ct);
                break;
            case ".json":
                // Printed as a code block, so indentation and monospace stay.
                var json = ReadText(input).TrimEnd();
                var fence = json.Contains("```") ? "~~~~" : "```";
                MarkdownDocument.Parse($"{fence}json\n{json}\n{fence}\n").SaveAsPdf(output, cancellationToken: ct);
                break;
            default:
                throw new NotSupportedException($"No PDF export for \"{fileName}\".");
        }
    }

    private static string ReadText(Stream input)
    {
        using var reader = new StreamReader(input, leaveOpen: true);
        return reader.ReadToEnd();
    }
}
