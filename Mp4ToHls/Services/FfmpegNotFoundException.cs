using Mp4ToHls.Resources.Strings;

namespace Mp4ToHls.Services;

public class FfmpegNotFoundException : Exception
{
    public static string InstallInstructions => AppResources.FfmpegInstallInstructions;

    public FfmpegNotFoundException()
        : base(AppResources.FfmpegInstallInstructions)
    {
    }
}
