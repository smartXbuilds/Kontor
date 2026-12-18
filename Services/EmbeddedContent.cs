using System.Globalization;
using System.Reflection;
using System.Text.Json;

namespace Kontor.Services;

/// <summary>One package from Resources/ThirdPartyLicenses.json (written by tools/update-licenses.py).</summary>
public sealed record ThirdPartyPackage(
    string Name,
    string? Version,
    string License,
    string LicenseUrl,
    string ProjectUrl,
    string Authors,
    bool Direct,
    bool BuildOnly);

/// <summary>
/// Read-only content compiled into the assembly (see the EmbeddedResource items in Kontor.csproj):
/// the package license list for the settings page and the manual.
/// </summary>
public static class EmbeddedContent
{
    private static readonly Assembly Assembly = typeof(EmbeddedContent).Assembly;

    private static readonly Lazy<IReadOnlyList<ThirdPartyPackage>> Packages = new(() =>
        JsonSerializer.Deserialize<List<ThirdPartyPackage>>(ReadText("Kontor.ThirdPartyLicenses.json"),
            new JsonSerializerOptions(JsonSerializerDefaults.Web)) ?? []);

    public static IReadOnlyList<ThirdPartyPackage> ThirdPartyPackages => Packages.Value;

    /// <summary>The manual (markdown) in the UI language, English if there is none for it.</summary>
    public static string Manual(CultureInfo culture)
    {
        var name = $"Kontor.Manual.{culture.TwoLetterISOLanguageName}.md";
        return Assembly.GetManifestResourceInfo(name) != null ? ReadText(name) : ReadText("Kontor.Manual.en.md");
    }

    private static string ReadText(string resourceName)
    {
        using var stream = Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded resource {resourceName} is missing.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
