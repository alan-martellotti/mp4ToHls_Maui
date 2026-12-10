namespace Mp4ToHls.Services;

public class FfmpegNotFoundException : Exception
{
    public const string InstallInstructions =
        "FFmpeg was not found on this system. It is required to convert MP4 files to HLS.\n\n" +
        "How to install on Windows:\n\n" +
        "Option 1 — winget (recommended):\n" +
        "    winget install Gyan.FFmpeg\n\n" +
        "Option 2 — Chocolatey:\n" +
        "    choco install ffmpeg\n\n" +
        "Option 3 — Manual:\n" +
        "    1. Download from https://www.gyan.dev/ffmpeg/builds/\n" +
        "    2. Extract it (e.g. to C:\\ffmpeg)\n" +
        "    3. Add the \"bin\" folder to your PATH environment variable\n\n" +
        "After installing, restart the app and try again.";

    public FfmpegNotFoundException()
        : base(InstallInstructions)
    {
    }
}
