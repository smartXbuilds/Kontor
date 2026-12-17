namespace Kontor.Services;

/// <summary>
/// Settings from the "Kontor" section of appsettings.json.
/// </summary>
public class KontorOptions
{
    public const string SectionName = "Kontor";

    /// <summary>
    /// Folder that holds the documents. "~" is expanded to the home folder.
    /// Default: ~/Documents/Kontor (or the localized documents folder of the OS).
    /// </summary>
    public string? DocumentsPath { get; set; }
}
