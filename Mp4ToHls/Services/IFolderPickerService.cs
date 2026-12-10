namespace Mp4ToHls.Services;

public interface IFolderPickerService
{
    /// <summary>
    /// Shows a native folder picker. Returns the selected folder path, or null if cancelled/unsupported.
    /// </summary>
    Task<string?> PickFolderAsync();
}
