using Microsoft.Extensions.Logging;
using Mp4ToHls.Services;
using Mp4ToHls.ViewModels;
using Mp4ToHls.Views;
using Syncfusion.Maui.Toolkit.Hosting;

namespace Mp4ToHls
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureSyncfusionToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Services
            builder.Services.AddSingleton<IConverterService, ConverterService>();
            builder.Services.AddSingleton<IDialogService, DialogService>();
            builder.Services.AddSingleton<IFolderPickerService, FolderPickerService>();

            // ViewModels
            builder.Services.AddTransient<ConverterViewModel>();

            // Pages
            builder.Services.AddTransient<ConverterPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
