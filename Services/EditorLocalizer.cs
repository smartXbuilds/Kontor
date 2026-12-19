using System.Collections.Concurrent;
using System.Globalization;
using System.Resources;
using Microsoft.Extensions.Localization;

namespace Kontor.Services;

/// <summary>
/// Translates the texts of the MudBlazor.Extensions office editors (ribbon, dialogs, status bars).
/// The library has no translations of its own: every component sends its English text through
/// TryLocalize to the IStringLocalizer&lt;T&gt; from DI. Registered as the open generic
/// IStringLocalizer&lt;&gt; in Program.cs, this answers those lookups from
/// Resources/EditorTexts.&lt;language&gt;.resx, whose keys are the English texts.
/// A text without a translation stays English.
/// </summary>
/// <remarks>
/// The default localizer would look for a RESX named after T inside the library's own assembly,
/// where Kontor cannot add one; hence one shared table for all editor components.
/// The keys come from the library's source (TryLocalize("…") calls): when MudBlazor.Extensions is
/// updated, new texts show up in the debug log as "No … translation for editor text".
/// </remarks>
public sealed class EditorStringLocalizer<T>(ILogger<EditorStringLocalizer<T>> logger) : IStringLocalizer<T>
{
    public LocalizedString this[string name] => Lookup(name, null);

    public LocalizedString this[string name, params object[] arguments] => Lookup(name, arguments);

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) =>
        EditorTexts.All(CultureInfo.CurrentUICulture).Select(e => new LocalizedString(e.Key, e.Value));

    private LocalizedString Lookup(string name, object[]? arguments)
    {
        var culture = CultureInfo.CurrentUICulture;
        var text = EditorTexts.Get(name, culture);
        var found = text != null;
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

/// <summary>The translation tables of <see cref="EditorStringLocalizer{T}"/> (Resources/EditorTexts*.resx).</summary>
internal static class EditorTexts
{
    private static readonly ResourceManager Resources = new("Kontor.Resources.EditorTexts", typeof(EditorTexts).Assembly);
    private static readonly ConcurrentDictionary<string, byte> Missing = new();

    /// <summary>The translation of an English editor text, or null if there is none (English needs none).</summary>
    /// <remarks>
    /// RESX names must be unique ignoring case, but the library uses pairs such as "And"/"and" or
    /// "Duplicate" (command) / "duplicate" (values) that translate differently. The second spelling of
    /// such a pair is stored as "_" + text, so a lookup tries the exact text first, then that key.
    /// </remarks>
    public static string? Get(string name, CultureInfo culture) =>
        culture.TwoLetterISOLanguageName == "en"
            ? null
            : Resources.GetString(name, culture) ?? Resources.GetString("_" + name, culture);

    public static IEnumerable<KeyValuePair<string, string>> All(CultureInfo culture) =>
        Resources.GetResourceSet(culture, createIfNotExists: true, tryParents: true)?
            .Cast<System.Collections.DictionaryEntry>()
            .Select(e => new KeyValuePair<string, string>(((string)e.Key).TrimStart('_'), (string)e.Value!))
        ?? [];

    /// <summary>True the first time a text is missing for a language (so it is logged once).</summary>
    public static bool ReportMissing(CultureInfo culture, string name) =>
        culture.TwoLetterISOLanguageName != "en" && Missing.TryAdd($"{culture.TwoLetterISOLanguageName}\n{name}", 0);
}
