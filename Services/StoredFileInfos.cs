using MudBlazor.Extensions.Components;

namespace Kontor.Services;

/// <summary>
/// Hands a stored file to an office editor via its FileDisplayInfos parameter.
/// A new instance must be created per load: the editors reload only when the reference changes.
/// </summary>
public sealed class StoredFileInfos(string fileName, Stream content) : IMudExFileDisplayInfos
{
    public string FileName { get; } = fileName;

    public string ContentType { get; } = DocumentKinds.ContentType(fileName);

    public string Url => string.Empty;

    public Stream ContentStream { get; } = content;
}
