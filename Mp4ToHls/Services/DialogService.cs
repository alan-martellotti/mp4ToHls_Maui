using Mp4ToHls.Resources.Strings;

namespace Mp4ToHls.Services;

public class DialogService : IDialogService
{
    private static Page? CurrentPage => Application.Current?.Windows.FirstOrDefault()?.Page;

    public Task ShowAlertAsync(string title, string message, string? cancel = null)
    {
        var cancelText = cancel ?? AppResources.DialogOk;
        return MainThread.InvokeOnMainThreadAsync(() =>
        {
            var page = CurrentPage;
            return page is null ? Task.CompletedTask : page.DisplayAlertAsync(title, message, cancelText);
        });
    }

    public Task ShowErrorAsync(string message, string? title = null, string? cancel = null)
        => ShowAlertAsync(title ?? AppResources.DialogError, message, cancel ?? AppResources.DialogOk);

    public Task<bool> ShowConfirmationAsync(string title, string message, string? accept = null, string? cancel = null)
    {
        var acceptText = accept ?? AppResources.DialogYes;
        var cancelText = cancel ?? AppResources.DialogNo;
        return MainThread.InvokeOnMainThreadAsync(() =>
        {
            var page = CurrentPage;
            return page is null ? Task.FromResult(false) : page.DisplayAlertAsync(title, message, acceptText, cancelText);
        });
    }
}
