namespace Kontor.Services;

/// <summary>
/// The office editor that opens a file.
/// </summary>
public enum DocumentKind
{
    Unknown,
    Document,
    Spreadsheet,
    Presentation,
    Notebook,

    /// <summary>Plain text: text editor with live markdown preview.</summary>
    Markdown,

    /// <summary>Plain text: text editor with JSON tree preview.</summary>
    Json,

    /// <summary>Read-only: shown in the PDF viewer, not edited.</summary>
    Pdf,
}

public static class DocumentKinds
{
    private static readonly Dictionary<string, DocumentKind> ByExtension = new(StringComparer.OrdinalIgnoreCase)
    {
        [".docx"] = DocumentKind.Document,
        [".doc"] = DocumentKind.Document,
        [".rtf"] = DocumentKind.Document,
        [".odt"] = DocumentKind.Document,
        [".xlsx"] = DocumentKind.Spreadsheet,
        [".csv"] = DocumentKind.Spreadsheet,
        [".pptx"] = DocumentKind.Presentation,
        [".mxnb"] = DocumentKind.Notebook,
        [".md"] = DocumentKind.Markdown,
        [".json"] = DocumentKind.Json,
        [".pdf"] = DocumentKind.Pdf,
    };

    private static readonly Dictionary<string, string> ContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        [".doc"] = "application/msword",
        [".rtf"] = "application/rtf",
        [".odt"] = "application/vnd.oasis.opendocument.text",
        [".md"] = "text/markdown",
        [".xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        [".csv"] = "text/csv",
        [".pptx"] = "application/vnd.openxmlformats-officedocument.presentationml.presentation",
        [".mxnb"] = "application/x-mudex-notebook",
        [".json"] = "application/json",
        [".pdf"] = "application/pdf",
    };

    /// <summary>All extensions the editors can open, e.g. for the upload filter.</summary>
    public static IEnumerable<string> SupportedExtensions => ByExtension.Keys;

    public static DocumentKind FromFileName(string fileName) =>
        ByExtension.GetValueOrDefault(Path.GetExtension(fileName), DocumentKind.Unknown);

    /// <summary>Kinds edited as plain text (see TextFileEditor).</summary>
    public static bool IsText(DocumentKind kind) => kind is DocumentKind.Markdown or DocumentKind.Json;

    public static string ContentType(string fileName) =>
        ContentTypes.GetValueOrDefault(Path.GetExtension(fileName), "application/octet-stream");

    /// <summary>Extension used for new files of this kind.</summary>
    public static string DefaultExtension(DocumentKind kind) => kind switch
    {
        DocumentKind.Document => ".docx",
        DocumentKind.Spreadsheet => ".xlsx",
        DocumentKind.Presentation => ".pptx",
        DocumentKind.Notebook => ".mxnb",
        DocumentKind.Markdown => ".md",
        DocumentKind.Json => ".json",
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    public static string Icon(DocumentKind kind) => kind switch
    {
        DocumentKind.Document => MudBlazor.Icons.Material.Filled.Description,
        DocumentKind.Spreadsheet => MudBlazor.Icons.Material.Filled.TableChart,
        DocumentKind.Presentation => MudBlazor.Icons.Material.Filled.Slideshow,
        DocumentKind.Notebook => MudBlazor.Icons.Material.Filled.Book,
        DocumentKind.Pdf => MudBlazor.Icons.Material.Filled.PictureAsPdf,
        DocumentKind.Markdown => Bromix.MudBlazor.MaterialDesignIcons.MaterialDesignIcons.Normal.LanguageMarkdown,
        DocumentKind.Json => MudBlazor.Icons.Material.Filled.DataObject,
        _ => MudBlazor.Icons.Material.Filled.InsertDriveFile,
    };

    public static MudBlazor.Color Color(DocumentKind kind) => kind switch
    {
        DocumentKind.Document => MudBlazor.Color.Info,
        DocumentKind.Spreadsheet => MudBlazor.Color.Success,
        DocumentKind.Presentation => MudBlazor.Color.Warning,
        DocumentKind.Notebook => MudBlazor.Color.Secondary,
        DocumentKind.Pdf => MudBlazor.Color.Error,
        DocumentKind.Markdown => MudBlazor.Color.Tertiary,
        DocumentKind.Json => MudBlazor.Color.Primary,
        _ => MudBlazor.Color.Default,
    };
}
