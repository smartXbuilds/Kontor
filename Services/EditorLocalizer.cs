using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Localization;

namespace Kontor.Services;

/// <summary>
/// Translates the texts of the MudBlazor.Extensions office editors (ribbon, dialogs, status bars).
/// The library has no translations of its own: every component sends its English text through
/// TryLocalize to the IStringLocalizer&lt;T&gt; from DI. Registered as the open generic
/// IStringLocalizer&lt;&gt; in Program.cs, this answers those lookups from
/// Resources/EditorTexts/EditorTexts.&lt;language&gt;.json (English text → translation).
/// A text without a translation stays English.
/// </summary>
public sealed class EditorStringLocalizer<T>(ILogger<EditorStringLocalizer<T>> logger) : IStringLocalizer<T>
{
    public LocalizedString this[string name] => Lookup(name, null);

    public LocalizedString this[string name, params object[] arguments] => Lookup(name, arguments);

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) =>
        EditorTexts.For(CultureInfo.CurrentUICulture).Select(e => new LocalizedString(e.Key, e.Value));

    private LocalizedString Lookup(string name, object[]? arguments)
    {
        var culture = CultureInfo.CurrentUICulture;
        var found = EditorTexts.For(culture).TryGetValue(name, out var text);
        if (!found)
        {
            text = name;
            if (EditorTexts.ReportMissing(culture, name))
            {
                logger.LogDebug("No {Language} translation for editor text \"{Text}\"", culture.TwoLetterISOLanguageName, name);
            }
        }

        if (arguments is { Length: > 0 })
        {
            try
            {
                text = string.Format(culture, text!, arguments);
            }
            catch (FormatException)
            {
                // A translation with broken placeholders: show it unformatted rather than fail the render.
            }
        }

        return new LocalizedString(name, text!, resourceNotFound: !found);
    }
}

/// <summary>The embedded translation tables of <see cref="EditorStringLocalizer{T}"/>, loaded once per language.</summary>
internal static class EditorTexts
{
    private static readonly IReadOnlyDictionary<string, string> Empty = new Dictionary<string, string>();
    private static readonly ConcurrentDictionary<string, IReadOnlyDictionary<string, string>> Tables = new();
    private static readonly ConcurrentDictionary<string, byte> Missing = new();

    public static IReadOnlyDictionary<string, string> For(CultureInfo culture) =>
        Tables.GetOrAdd(culture.TwoLetterISOLanguageName, Load);

    /// <summary>True the first time a text is missing for a language (so it is logged once).</summary>
    public static bool ReportMissing(CultureInfo culture, string name) =>
        culture.TwoLetterISOLanguageName != "en" && Missing.TryAdd($"{culture.TwoLetterISOLanguageName}\n{name}", 0);

    private static IReadOnlyDictionary<string, string> Load(string language)
    {
        using var stream = typeof(EditorTexts).Assembly.GetManifestResourceStream($"Kontor.EditorTexts.{language}.json");
        return stream == null
            ? Empty
            : JsonSerializer.Deserialize<Dictionary<string, string>>(stream) ?? Empty;
    }
}
