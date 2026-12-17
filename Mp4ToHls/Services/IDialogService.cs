namespace Mp4ToHls.Services;

public interface IDialogService
{
    Task ShowAlertAsync(string title, string message, string? cancel = null);

    Task ShowErrorAsync(string message, string? title = null, string? cancel = null);

    Task<bool> ShowConfirmationAsync(string title, string message, string? accept = null, string? cancel = null);
}
