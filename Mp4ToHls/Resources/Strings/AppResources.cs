using System.Globalization;
using System.Resources;

namespace Mp4ToHls.Resources.Strings;

/// <summary>
/// Strongly-typed accessor for the localized strings in AppResources.resx.
/// The neutral (default) resources are Spanish; an English satellite
/// (AppResources.en.resx) is used on English systems.
/// </summary>
public static class AppResources
{
    private static readonly ResourceManager ResourceManager =
        new("Mp4ToHls.Resources.Strings.AppResources", typeof(AppResources).Assembly);

    /// <summary>
    /// Culture used to resolve strings. Defaults to the current UI culture.
    /// Set this to force a specific language at runtime.
    /// </summary>
    public static CultureInfo? Culture { get; set; }

    private static string Get(string key)
        => ResourceManager.GetString(key, Culture ?? CultureInfo.CurrentUICulture) ?? key;

    public static string WindowTitle => Get(nameof(WindowTitle));
    public static string HeaderTitle => Get(nameof(HeaderTitle));
    public static string HeaderSubtitle => Get(nameof(HeaderSubtitle));
    public static string InputTitle => Get(nameof(InputTitle));
    public static string BtnAddFiles => Get(nameof(BtnAddFiles));
    public static string BtnSelectFolder => Get(nameof(BtnSelectFolder));
    public static string EmptyFilesMessage => Get(nameof(EmptyFilesMessage));
    public static string BtnClearAll => Get(nameof(BtnClearAll));
    public static string OutputTitle => Get(nameof(OutputTitle));
    public static string OutputFolderLabel => Get(nameof(OutputFolderLabel));
    public static string BtnChoose => Get(nameof(BtnChoose));
    public static string ResolutionLabel => Get(nameof(ResolutionLabel));
    public static string PickerResolutionTitle => Get(nameof(PickerResolutionTitle));
    public static string BitrateLabel => Get(nameof(BitrateLabel));
    public static string PickerBitrateTitle => Get(nameof(PickerBitrateTitle));
    public static string GenerateMasterPlaylist => Get(nameof(GenerateMasterPlaylist));
    public static string BtnCancel => Get(nameof(BtnCancel));
    public static string BtnStartConversion => Get(nameof(BtnStartConversion));
    public static string StatusReady => Get(nameof(StatusReady));
    public static string StatusConverting => Get(nameof(StatusConverting));
    public static string StatusCompleted => Get(nameof(StatusCompleted));
    public static string StatusCancelled => Get(nameof(StatusCancelled));
    public static string StatusFailed => Get(nameof(StatusFailed));
    public static string StatusFfmpegNotFound => Get(nameof(StatusFfmpegNotFound));
    public static string ProgressStarting => Get(nameof(ProgressStarting));
    public static string ProgressConverting => Get(nameof(ProgressConverting));
    public static string ProgressConverted => Get(nameof(ProgressConverted));
    public static string ProgressFfmpegRequired => Get(nameof(ProgressFfmpegRequired));
    public static string ProgressCancelled => Get(nameof(ProgressCancelled));
    public static string ProgressFailed => Get(nameof(ProgressFailed));
    public static string DialogDoneTitle => Get(nameof(DialogDoneTitle));
    public static string DialogDoneMessage => Get(nameof(DialogDoneMessage));
    public static string DialogNoFilesTitle => Get(nameof(DialogNoFilesTitle));
    public static string DialogNoFilesMessage => Get(nameof(DialogNoFilesMessage));
    public static string FilesSelected => Get(nameof(FilesSelected));
    public static string ReadyToConvert => Get(nameof(ReadyToConvert));
    public static string PickerSelectMp4Title => Get(nameof(PickerSelectMp4Title));
    public static string Mp4FileDescription => Get(nameof(Mp4FileDescription));
    public static string DialogOk => Get(nameof(DialogOk));
    public static string DialogError => Get(nameof(DialogError));
    public static string DialogYes => Get(nameof(DialogYes));
    public static string DialogNo => Get(nameof(DialogNo));
    public static string FfmpegInstallInstructions => Get(nameof(FfmpegInstallInstructions));
}
