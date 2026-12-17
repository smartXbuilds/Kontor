namespace Kontor.Services;

/// <summary>Page format of the PDF. <see cref="Document"/> keeps the source's own size (A4 if it has none).</summary>
public enum PdfPageFormat { Document, A4, A5, A3, Letter }

/// <summary>Orientation of the PDF. <see cref="Document"/> keeps the source's own orientation.</summary>
public enum PdfPageOrientation { Document, Portrait, Landscape }

/// <summary>
/// Layout of an exported PDF, chosen in the export dialog and remembered for the next export.
/// Header and footer texts take the placeholders {page}, {pages}, {datei} and {datum}.
/// </summary>
public sealed class PdfExportSettings
{
    public PdfPageFormat PageFormat { get; set; } = PdfPageFormat.Document;
    public PdfPageOrientation Orientation { get; set; } = PdfPageOrientation.Document;

    /// <summary>Same margin on all sides in millimeters; null keeps the source's margins.</summary>
    public double? MarginMillimeters { get; set; }

    public string HeaderLeft { get; set; } = "";
    public string HeaderCenter { get; set; } = "";
    public string HeaderRight { get; set; } = "";
    public string FooterLeft { get; set; } = "";
    public string FooterCenter { get; set; } = "";
    public string FooterRight { get; set; } = "";

    /// <summary>No header and footer on page 1, e.g. for a title page.</summary>
    public bool SkipFirstPage { get; set; }

    /// <summary>Text across every page, e.g. "ENTWURF"; empty for none.</summary>
    public string Watermark { get; set; } = "";

    [System.Text.Json.Serialization.JsonIgnore]
    public bool HasHeader => !string.IsNullOrWhiteSpace(HeaderLeft + HeaderCenter + HeaderRight);
    [System.Text.Json.Serialization.JsonIgnore]
    public bool HasFooter => !string.IsNullOrWhiteSpace(FooterLeft + FooterCenter + FooterRight);

    /// <summary>Source page size and orientation, "Page {page} of {pages}" (in the UI language) centered in the footer.</summary>
    public static PdfExportSettings CreateDefault() => new() { FooterCenter = Resources.Locals.PdfFooterDefault };

    public PdfExportSettings Clone() => (PdfExportSettings)MemberwiseClone();
}
