namespace Mp4ToHls.Services;

public interface IDialogService
{
    Task ShowAlertAsync(string title, string message, string cancel = "OK");

    Task ShowErrorAsync(string message, string title = "Error", string cancel = "OK");

    Task<bool> ShowConfirmationAsync(string title, string message, string accept = "Yes", string cancel = "No");
}
