using Microsoft.Extensions.Options;
using MudBlazor.Extensions.Office.Spreadsheet;
using Notebook = MudBlazor.Extensions.Office.Notebook.Notebook;
using Presentation = MudBlazor.Extensions.Office.Presentation.Presentation;
using TextDocument = MudBlazor.Extensions.Office.Document.TextDocument;

namespace Kontor.Services;

public sealed record StoredDocument(string Name, DocumentKind Kind, long Size, DateTime LastModified);

/// <summary>
/// Keeps the documents as plain files in one folder, so they stay usable outside Kontor.
/// File names are the identifiers; subfolders are not supported yet.
/// Deleted files are moved to the ".trash" subfolder, not erased.
/// </summary>
public sealed class DocumentStore
{
    private const string TrashFolder = ".trash";
    private readonly ILogger<DocumentStore> _logger;

    public DocumentStore(IOptions<KontorOptions> options, ILogger<DocumentStore> logger)
    {
        _logger = logger;
        RootPath = ResolveRoot(options.Value.DocumentsPath);
        Directory.CreateDirectory(RootPath);
        _logger.LogInformation("Documents folder: {RootPath}", RootPath);
    }

    public string RootPath { get; }

    public IReadOnlyList<StoredDocument> List() =>
        new DirectoryInfo(RootPath)
            .EnumerateFiles()
            .Select(f => new StoredDocument(f.Name, DocumentKinds.FromFileName(f.Name), f.Length, f.LastWriteTime))
            .Where(d => d.Kind != DocumentKind.Unknown)
            .OrderByDescending(d => d.LastModified)
            .ToList();

    public bool Exists(string name) => File.Exists(PathOf(name));

    /// <summary>URL of the read-only file endpoint (see Program.cs).</summary>
    public static string UrlOf(string name) => "files/" + Uri.EscapeDataString(name);

    public FileStream OpenRead(string name) =>
        new(PathOf(name), FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 81920, useAsync: true);

    public async Task<MemoryStream> ReadAsync(string name, CancellationToken ct = default)
    {
        var bytes = await File.ReadAllBytesAsync(PathOf(name), ct);
        return new MemoryStream(bytes, writable: false);
    }

    /// <summary>
    /// Writes the file via a temporary file, so a failed save never leaves a half-written document.
    /// </summary>
    public async Task SaveAsync(string name, Stream content, CancellationToken ct = default)
    {
        var target = PathOf(name);
        var temp = Path.Combine(RootPath, $".{name}.{Guid.NewGuid():N}.tmp");
        try
        {
            await using (var file = File.Create(temp))
            {
                await content.CopyToAsync(file, ct);
            }
            File.Move(temp, target, overwrite: true);
            _logger.LogInformation("Saved {Name}", name);
        }
        finally
        {
            if (File.Exists(temp))
                File.Delete(temp);
        }
    }

    /// <summary>
    /// Creates an empty document of the given kind and returns its (unique) file name.
    /// </summary>
    public async Task<string> CreateAsync(DocumentKind kind, string baseName, CancellationToken ct = default)
    {
        var name = UniqueName(baseName + DocumentKinds.DefaultExtension(kind));
        using var stream = new MemoryStream();
        switch (kind)
        {
            case DocumentKind.Document:
                TextDocument.Create().Save(stream);
                break;
            case DocumentKind.Spreadsheet:
                XlsxWriter.Write(Workbook.Create(), stream);
                break;
            case DocumentKind.Presentation:
                Presentation.Create().Save(stream);
                break;
            case DocumentKind.Notebook:
                Notebook.Create().Save(stream);
                break;
            case DocumentKind.Markdown:
                await WriteTextAsync(stream, $"# {baseName}\n\n");
                break;
            case DocumentKind.Json:
                await WriteTextAsync(stream, "{\n}\n");
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind));
        }
        stream.Position = 0;
        await SaveAsync(name, stream, ct);
        return name;
    }

    public async Task<string> ReadTextAsync(string name, CancellationToken ct = default) =>
        await File.ReadAllTextAsync(PathOf(name), ct);

    /// <summary>Saves text as UTF-8 without BOM.</summary>
    public async Task SaveTextAsync(string name, string text, CancellationToken ct = default)
    {
        using var stream = new MemoryStream();
        await WriteTextAsync(stream, text);
        stream.Position = 0;
        await SaveAsync(name, stream, ct);
    }

    private static async Task WriteTextAsync(Stream stream, string text)
    {
        await using var writer = new StreamWriter(stream, new System.Text.UTF8Encoding(false), leaveOpen: true);
        await writer.WriteAsync(text);
    }

    /// <summary>
    /// Stores an uploaded file under a unique name and returns that name.
    /// </summary>
    public async Task<string> ImportAsync(string fileName, Stream content, CancellationToken ct = default)
    {
        var name = UniqueName(Path.GetFileName(fileName));
        await SaveAsync(name, content, ct);
        return name;
    }

    public string Rename(string name, string newName)
    {
        ValidateName(newName);
        if (string.Equals(name, newName, StringComparison.Ordinal))
            return name;
        if (Exists(newName))
            throw new IOException($"\"{newName}\" already exists.");
        File.Move(PathOf(name), PathOf(newName));
        return newName;
    }

    /// <summary>Moves the file into the ".trash" subfolder.</summary>
    public void Delete(string name)
    {
        var trash = Path.Combine(RootPath, TrashFolder);
        Directory.CreateDirectory(trash);
        var target = Path.Combine(trash, $"{DateTime.Now:yyyyMMdd-HHmmss}_{name}");
        File.Move(PathOf(name), target);
        _logger.LogInformation("Moved {Name} to trash", name);
    }

    /// <summary>Returns the name, or "name (2).ext", "name (3).ext", ... if it is taken.</summary>
    public string UniqueName(string fileName)
    {
        ValidateName(fileName);
        var stem = Path.GetFileNameWithoutExtension(fileName);
        var ext = Path.GetExtension(fileName);
        var candidate = fileName;
        for (var i = 2; Exists(candidate); i++)
            candidate = $"{stem} ({i}){ext}";
        return candidate;
    }

    public static bool IsValidName(string? name) =>
        !string.IsNullOrWhiteSpace(name)
        && name == Path.GetFileName(name)
        && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0
        && !name.StartsWith('.')
        && DocumentKinds.FromFileName(name) != DocumentKind.Unknown;

    private static void ValidateName(string name)
    {
        if (!IsValidName(name))
            throw new ArgumentException($"Invalid file name: \"{name}\"", nameof(name));
    }

    private string PathOf(string name)
    {
        ValidateName(name);
        return Path.Combine(RootPath, name);
    }

    private static string ResolveRoot(string? configured)
    {
        if (string.IsNullOrWhiteSpace(configured))
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Kontor");
        if (configured == "~" || configured.StartsWith("~/"))
            configured = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), configured.TrimStart('~', '/'));
        return Path.GetFullPath(configured);
    }
}
