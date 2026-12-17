using System.Globalization;
using Microsoft.Maui.Storage;
using Mp4ToHls.Resources.Strings;

namespace Mp4ToHls.Services;

/// <summary>
/// Applies and persists the app's UI language. Spanish ("es") is the default;
/// English ("en") is the only other supported language.
/// </summary>
public static class LocalizationManager
{
    public const string Spanish = "es";
    public const string English = "en";

    private const string PreferenceKey = "app_language";

    public static string CurrentLanguage { get; private set; } = Spanish;

    /// <summary>The language to switch to (the one that is NOT currently active).</summary>
    public static string OtherLanguage => CurrentLanguage == Spanish ? English : Spanish;

    /// <summary>Loads the saved language (defaulting to Spanish) and applies it.</summary>
    public static void Initialize()
        => Apply(Preferences.Default.Get(PreferenceKey, Spanish));

    /// <summary>Persists and applies the given language.</summary>
    public static void SetLanguage(string language)
    {
        Preferences.Default.Set(PreferenceKey, language);
        Apply(language);
    }

    /// <summary>Switches to the other supported language and persists the choice.</summary>
    public static void Toggle() => SetLanguage(OtherLanguage);

    private static void Apply(string language)
    {
        CurrentLanguage = language;
        var culture = new CultureInfo(language);
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.CurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
        AppResources.Culture = culture;
    }
}
