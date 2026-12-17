using MudBlazor.Extensions.Office.Document;
using MudBlazor.Extensions.Office.Spreadsheet;
using OfficeIMO;
using OfficeIMO.Excel;
using OfficeIMO.Excel.Pdf;
using OfficeIMO.Markdown;
using OfficeIMO.Markdown.Pdf;
using OfficeIMO.OpenDocument;
using OfficeIMO.OpenDocument.Odt.Pdf;
using OfficeIMO.Pdf;
using OfficeIMO.PowerPoint;
using OfficeIMO.PowerPoint.Pdf;
using OfficeIMO.Rtf;
using OfficeIMO.Rtf.Pdf;
using OfficeIMO.Word;
using OfficeIMO.Word.Pdf;

namespace Kontor.Services;

/// <summary>
/// The conversion itself, without file access: source bytes in, PDF out.
/// OfficeIMO (MIT, own PDF engine: no LibreOffice, no browser) does the work.
/// </summary>
public static class PdfConversion
{
    private static readonly PdfPageSize A4 = new(OfficeLength.Millimeters(210), OfficeLength.Millimeters(297));

    /// <summary>Converts <paramref name="input"/>; the extension of <paramref name="fileName"/> picks the reader.</summary>
    /// <param name="settings">Layout; its {datei} and {datum} placeholders must already be filled in (see <see cref="Resolve"/>).</param>
    public static void Convert(string fileName, MemoryStream input, Stream output, PdfExportSettings settings, CancellationToken ct = default)
    {
        switch (Path.GetExtension(fileName).ToLowerInvariant())
        {
            case ".docx":
                ToPdf(WordDocument.Load(input), output, settings, ct);
                break;
            case ".doc":
                // OfficeIMO's .doc import is not public: MudBlazor.Extensions reads it (as the editor does) into a docx.
                using (var docx = new MemoryStream())
                {
                    TextDocument.Load(input, DocumentFileFormat.Doc).Save(docx);
                    docx.Position = 0;
                    ToPdf(WordDocument.Load(docx), output, settings, ct);
                }
                break;
            case ".odt":
                OdtDocument.Load(input).SaveAsPdf(output, new OdtPdfExportOptions { PdfOptions = WordOptions(settings) }, ct);
                break;
            case ".rtf":
                RtfDocument.Load(input.ToArray(), cancellationToken: ct)
                    .SaveAsPdf(output, new RtfPdfExportOptions { PdfOptions = CreateOptions(settings, ownGeometry: false) }, ct);
                break;
            case ".xlsx":
                ToPdf(ExcelDocument.Load(input), output, settings, ct);
                break;
            case ".csv":
                // OfficeIMO reads no CSV: MudBlazor.Extensions parses it (as the spreadsheet editor does) into an xlsx.
                using (var xlsx = new MemoryStream())
                {
                    XlsxWriter.Write(CsvFormat.Read(input, null), xlsx);
                    xlsx.Position = 0;
                    ToPdf(ExcelDocument.Load(xlsx), output, settings, ct);
                }
                break;
            case ".pptx":
                ToPdf(PowerPointDocument.Load(input), output, settings, ct);
                break;
            case ".md":
                ToPdf(MarkdownDocument.Parse(ReadText(input)), output, settings, ct);
                break;
            case ".json":
                // Printed as a code block, so indentation and monospace stay.
                var json = ReadText(input).TrimEnd();
                var fence = json.Contains("```") ? "~~~~" : "```";
                ToPdf(MarkdownDocument.Parse($"{fence}json\n{json}\n{fence}\n"), output, settings, ct);
                break;
            default:
                throw new NotSupportedException($"No PDF export for \"{fileName}\".");
        }
    }

    /// <summary>Fills in {datei} and {datum}; {page} and {pages} are left for OfficeIMO.</summary>
    public static PdfExportSettings Resolve(PdfExportSettings settings, string fileName, DateTime now)
    {
        var date = now.ToString("d");
        string Fill(string text) => text.Replace("{datei}", fileName).Replace("{datum}", date);
        var resolved = settings.Clone();
        resolved.HeaderLeft = Fill(settings.HeaderLeft);
        resolved.HeaderCenter = Fill(settings.HeaderCenter);
        resolved.HeaderRight = Fill(settings.HeaderRight);
        resolved.FooterLeft = Fill(settings.FooterLeft);
        resolved.FooterCenter = Fill(settings.FooterCenter);
        resolved.FooterRight = Fill(settings.FooterRight);
        resolved.Watermark = Fill(settings.Watermark);
        return resolved;
    }

    private static void ToPdf(WordDocument document, Stream output, PdfExportSettings settings, CancellationToken ct) =>
        document.SaveAsPdf(output, WordOptions(settings), ct);

    /// <summary>
    /// Slides keep their size and have no margins, and OfficeIMO places header and footer only inside the margins;
    /// the slide export also ignores the watermark option. So header, footer and watermark are stamped onto the PDF afterwards.
    /// </summary>
    private static void ToPdf(PowerPointDocument deck, Stream output, PdfExportSettings settings, CancellationToken ct)
    {
        var hasWatermark = !string.IsNullOrWhiteSpace(settings.Watermark);
        if (!settings.HasHeader && !settings.HasFooter && !hasWatermark)
        {
            deck.SaveAsPdf(output, cancellationToken: ct);
            return;
        }

        using var plain = new MemoryStream();
        deck.SaveAsPdf(plain, cancellationToken: ct);
        plain.Position = 0;
        var pdf = PdfDocument.Load(plain);
        if (hasWatermark)
            pdf = pdf.Stamp.TextWatermark(settings.Watermark, new PdfTextStampOptions
            {
                Opacity = 0.15, Color = OfficeColor.Gray, FontSize = OfficeLength.Points(96), RotationDegrees = 30, Align = OfficeAlignment.Center,
            }, ct);
        var pageCount = pdf.Pages.Count;
        var firstPage = settings.SkipFirstPage ? 2 : 1;
        var height = deck.SlideSize.Height.ToPoints();

        var lines = new (string Text, OfficeAlignment Align, double Y)[]
        {
            (settings.HeaderLeft, OfficeAlignment.Left, height - 24), (settings.HeaderCenter, OfficeAlignment.Center, height - 24),
            (settings.HeaderRight, OfficeAlignment.Right, height - 24), (settings.FooterLeft, OfficeAlignment.Left, 16),
            (settings.FooterCenter, OfficeAlignment.Center, 16), (settings.FooterRight, OfficeAlignment.Right, 16),
        };
        foreach (var (text, align, y) in lines.Where(l => !string.IsNullOrWhiteSpace(l.Text)))
        {
            PdfTextStampOptions Stamp(int[] pages) => new()
            {
                PageNumbers = pages, Align = align, Y = OfficeLength.Points(y),
                FontSize = OfficeLength.Points(9), Color = OfficeColor.Gray,
            };

            // A stamp is the same text on every page: only lines with page numbers need one stamp per page.
            if (text.Contains("{page}") || text.Contains("{pages}"))
            {
                for (var page = firstPage; page <= pageCount; page++)
                {
                    var pageText = text.Replace("{pages}", pageCount.ToString()).Replace("{page}", page.ToString());
                    pdf = pdf.Stamp.Text(pageText, Stamp([page]), ct);
                }
            }
            else if (firstPage <= pageCount)
            {
                pdf = pdf.Stamp.Text(text, Stamp(Enumerable.Range(firstPage, pageCount - firstPage + 1).ToArray()), ct);
            }
        }
        pdf.Save(output, cancellationToken: ct);
    }

    private static void ToPdf(ExcelDocument document, Stream output, PdfExportSettings settings, CancellationToken ct) =>
        document.SaveAsPdf(output, new ExcelPdfExportOptions
        {
            // A4 instead of OfficeIMO's Letter when the sheet has no page setup of its own.
            PdfOptions = CreateOptions(settings, ownGeometry: false),
            // The Excel export has no orientation option: landscape is a wide page size.
            PageSize = Oriented(PageSize(settings) ?? (settings.Orientation == PdfPageOrientation.Document ? null : A4), settings),
            Margins = Margins(settings),
        }, ct);

    private static void ToPdf(MarkdownDocument document, Stream output, PdfExportSettings settings, CancellationToken ct) =>
        document.SaveAsPdf(output, new MarkdownPdfExportOptions
        {
            PdfOptions = CreateOptions(settings, ownGeometry: false),
            // The footer comes from the settings, not the built-in "Page N of M".
            ShowPageNumbers = false,
        }, ct);

    /// <summary>Word keeps each section's own page geometry unless the export options override it.</summary>
    private static WordPdfExportOptions WordOptions(PdfExportSettings settings) => new()
    {
        PdfOptions = CreateOptions(settings, ownGeometry: true),
        PageSize = PageSize(settings),
        Margins = Margins(settings),
        Orientation = Orientation(settings),
    };

    /// <param name="ownGeometry">The source brings its own page size (Word, Excel, slides); else A4 is the default.</param>
    private static PdfCreateOptions CreateOptions(PdfExportSettings settings, bool ownGeometry)
    {
        var options = new PdfCreateOptions();
        var setup = options.PageSetup;

        var size = PageSize(settings) ?? (ownGeometry ? null : A4);
        if (size is { } chosen)
            setup.Size = chosen;
        if (Orientation(settings) is { } orientation)
            setup.Orientation = orientation;
        if (settings.MarginMillimeters is { } mm)
        {
            setup.Margins.Left = setup.Margins.Top = setup.Margins.Right = setup.Margins.Bottom = OfficeLength.Millimeters(mm);
        }

        if (settings.HasHeader)
            setup.Header.SetZones(Zone(settings.HeaderLeft), Zone(settings.HeaderCenter), Zone(settings.HeaderRight));
        setup.Header.Show = settings.HasHeader;
        if (settings.HasFooter)
            setup.Footer.SetZones(Zone(settings.FooterLeft), Zone(settings.FooterCenter), Zone(settings.FooterRight));
        setup.Footer.Show = settings.HasFooter;
        // The first-page variants stay empty, so page 1 gets neither.
        setup.DifferentFirstPage = settings.SkipFirstPage;

        options.TextWatermark = Watermark(settings);
        return options;
    }

    private static PdfTextWatermark? Watermark(PdfExportSettings settings) =>
        string.IsNullOrWhiteSpace(settings.Watermark) ? null : new PdfTextWatermark(settings.Watermark) { Opacity = 0.15 };

    /// <summary>OfficeIMO rejects empty zone texts; null leaves the zone empty.</summary>
    private static string? Zone(string text) => string.IsNullOrWhiteSpace(text) ? null : text;

    private static PdfPageSize? PageSize(PdfExportSettings settings) => settings.PageFormat switch
    {
        PdfPageFormat.A4 => A4,
        PdfPageFormat.A5 => new(OfficeLength.Millimeters(148), OfficeLength.Millimeters(210)),
        PdfPageFormat.A3 => new(OfficeLength.Millimeters(297), OfficeLength.Millimeters(420)),
        PdfPageFormat.Letter => new(OfficeLength.Inches(8.5), OfficeLength.Inches(11)),
        _ => null,
    };

    private static PdfPageSize? Oriented(PdfPageSize? size, PdfExportSettings settings)
    {
        if (size is not { } page || settings.Orientation == PdfPageOrientation.Document)
            return size;
        var wide = page.Width.ToPoints() > page.Height.ToPoints();
        return wide == (settings.Orientation == PdfPageOrientation.Landscape) ? page : new PdfPageSize(page.Height, page.Width);
    }

    private static OfficePageOrientation? Orientation(PdfExportSettings settings) => settings.Orientation switch
    {
        PdfPageOrientation.Portrait => OfficePageOrientation.Portrait,
        PdfPageOrientation.Landscape => OfficePageOrientation.Landscape,
        _ => null,
    };

    private static PdfPageMargins? Margins(PdfExportSettings settings) =>
        settings.MarginMillimeters is { } mm
            ? new PdfPageMargins(OfficeLength.Millimeters(mm), OfficeLength.Millimeters(mm), OfficeLength.Millimeters(mm), OfficeLength.Millimeters(mm))
            : null;

    private static string ReadText(Stream input)
    {
        using var reader = new StreamReader(input, leaveOpen: true);
        return reader.ReadToEnd();
    }
}
