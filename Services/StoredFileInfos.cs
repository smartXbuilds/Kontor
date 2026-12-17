using MudBlazor.Extensions.Components;

namespace Kontor.Services;

/// <summary>
/// Hands a stored file to an office editor via its FileDisplayInfos parameter, either as content
/// stream (editors) or as URL of the /files endpoint (PDF viewer).
/// A new instance must be created per load: the editors reload only when the reference changes.
/// </summary>
public sealed class StoredFileInfos : IMudExFileDisplayInfos
{
    private StoredFileInfos(string fileName, Stream? content, string url)
    {
        FileName = fileName;
        ContentType = DocumentKinds.ContentType(fileName);
        ContentStream = content!;
        Url = url;
    }

    public static StoredFileInfos FromContent(string fileName, Stream content) => new(fileName, content, string.Empty);

    /// <summary>
    /// The viewer loads the file itself from <see cref="DocumentStore.UrlOf"/>. The PDF viewer needs this:
    /// handing it a stream makes pdf.js render the same canvas twice and fail.
    /// </summary>
    public static StoredFileInfos FromUrl(string fileName) => new(fileName, null, DocumentStore.UrlOf(fileName));

    public string FileName { get; }

    public string ContentType { get; }

    public string Url { get; }

    public Stream ContentStream { get; }
}
