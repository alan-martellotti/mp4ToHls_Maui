namespace Mp4ToHls.Services;

public class DialogService : IDialogService
{
    private static Page? CurrentPage => Application.Current?.Windows.FirstOrDefault()?.Page;

    public Task ShowAlertAsync(string title, string message, string cancel = "OK") => MainThread.InvokeOnMainThreadAsync(() =>
    {
        var page = CurrentPage;
        return page is null ? Task.CompletedTask : page.DisplayAlertAsync(title, message, cancel);
    });

    public Task ShowErrorAsync(string message, string title = "Error", string cancel = "OK") => ShowAlertAsync(title, message, cancel);

    public Task<bool> ShowConfirmationAsync(string title, string message, string accept = "Yes", string cancel = "No") => MainThread.InvokeOnMainThreadAsync(() =>
    {
        var page = CurrentPage;
        return page is null ? Task.FromResult(false) : page.DisplayAlertAsync(title, message, accept, cancel);
    });
}
