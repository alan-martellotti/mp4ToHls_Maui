using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Mp4ToHls.Services;

public partial class ConverterService : IConverterService
{
    public IReadOnlyList<string> GetResolutions() => new[]
    {
        "Original (1080p)", "720p", "480p", "360p"
    };

    public IReadOnlyList<string> GetBitrates() => new[]
    {
        "Auto", "5000 kbps", "2500 kbps", "1000 kbps"
    };

    public string GetDefaultOutputFolder()
        => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "HLS_Output");

    public async Task ConvertAsync(
        IEnumerable<string> inputFiles,
        string outputFolder,
        string resolution,
        string bitrate,
        bool generateMasterPlaylist,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var files = inputFiles?.ToList() ?? new List<string>();
        if (files.Count == 0)
            return;

        var ffmpegPath = FindFfmpeg();
        if (ffmpegPath is null)
            throw new FfmpegNotFoundException();

        if (string.IsNullOrWhiteSpace(outputFolder))
            outputFolder = GetDefaultOutputFolder();

        Directory.CreateDirectory(outputFolder);

        for (var i = 0; i < files.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var input = files[i];
            var name = Path.GetFileNameWithoutExtension(input);
            var destination = Path.Combine(outputFolder, name);
            Directory.CreateDirectory(destination);

            var arguments = BuildArguments(input, destination, resolution, bitrate, generateMasterPlaylist);

            var fileIndex = i;
            await RunFfmpegAsync(
                ffmpegPath,
                arguments,
                fraction => progress?.Report((fileIndex + fraction) / files.Count),
                cancellationToken);

            progress?.Report((double)(i + 1) / files.Count);
        }
    }

    private static List<string> BuildArguments(
        string input,
        string destination,
        string resolution,
        string bitrate,
        bool generateMasterPlaylist)
    {
        var args = new List<string>
        {
            "-y",
            "-i", input,
        };

        var scale = ResolutionToScaleFilter(resolution);
        if (scale is not null)
        {
            args.Add("-vf");
            args.Add(scale);
        }

        var videoBitrate = BitrateToValue(bitrate);
        if (videoBitrate is not null)
        {
            args.Add("-b:v");
            args.Add(videoBitrate);
        }

        args.Add("-c:v");
        args.Add("libx264");
        args.Add("-c:a");
        args.Add("aac");

        args.Add("-hls_time");
        args.Add("6");
        args.Add("-hls_playlist_type");
        args.Add("vod");
        args.Add("-hls_segment_filename");
        args.Add(Path.Combine(destination, "segment_%03d.ts"));

        if (generateMasterPlaylist)
        {
            args.Add("-master_pl_name");
            args.Add("master.m3u8");
        }

        args.Add(Path.Combine(destination, "index.m3u8"));
        return args;
    }

    private static string? ResolutionToScaleFilter(string resolution) => resolution switch
    {
        "720p" => "scale=-2:720",
        "480p" => "scale=-2:480",
        "360p" => "scale=-2:360",
        _ => null, // Original / unknown => keep source resolution
    };

    private static string? BitrateToValue(string bitrate)
    {
        if (string.IsNullOrWhiteSpace(bitrate) || bitrate.StartsWith("Auto", StringComparison.OrdinalIgnoreCase))
            return null;

        var digits = new string(bitrate.TakeWhile(char.IsDigit).ToArray());
        return string.IsNullOrEmpty(digits) ? null : digits + "k";
    }

    private static string? FindFfmpeg()
    {
        var executables = OperatingSystem.IsWindows()
            ? new[] { "ffmpeg.exe" }
            : new[] { "ffmpeg" };

        // 1. Search folders listed in PATH.
        var pathVariable = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        foreach (var directory in pathVariable.Split(Path.PathSeparator))
        {
            if (string.IsNullOrWhiteSpace(directory))
                continue;

            foreach (var exe in executables)
            {
                try
                {
                    var candidate = Path.Combine(directory.Trim(), exe);
                    if (File.Exists(candidate))
                        return candidate;
                }
                catch
                {
                    // Ignore malformed PATH entries.
                }
            }
        }

        // 2. Common manual-install locations on Windows.
        if (OperatingSystem.IsWindows())
        {
            string[] commonPaths =
            {
                @"C:\ffmpeg\bin\ffmpeg.exe",
                @"C:\Program Files\ffmpeg\bin\ffmpeg.exe",
            };

            foreach (var candidate in commonPaths)
            {
                if (File.Exists(candidate))
                    return candidate;
            }
        }

        return null;
    }

    private static async Task RunFfmpegAsync(
        string ffmpegPath,
        IReadOnlyList<string> arguments,
        Action<double> onProgress,
        CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = ffmpegPath,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        foreach (var argument in arguments)
            startInfo.ArgumentList.Add(argument);

        using var process = new Process { StartInfo = startInfo, EnableRaisingEvents = true };

        var errorTail = new StringBuilder();
        var totalDuration = TimeSpan.Zero;

        process.ErrorDataReceived += (_, e) =>
        {
            if (e.Data is null)
                return;

            // Keep only the last part of stderr for diagnostics.
            errorTail.AppendLine(e.Data);
            if (errorTail.Length > 4000)
                errorTail.Remove(0, errorTail.Length - 4000);

            var durationMatch = DurationRegex().Match(e.Data);
            if (durationMatch.Success)
                totalDuration = ParseTimeSpan(durationMatch);

            var timeMatch = TimeRegex().Match(e.Data);
            if (timeMatch.Success && totalDuration > TimeSpan.Zero)
            {
                var current = ParseTimeSpan(timeMatch);
                var fraction = Math.Clamp(current.TotalSeconds / totalDuration.TotalSeconds, 0d, 1d);
                onProgress(fraction);
            }
        };

        process.Start();
        process.BeginErrorReadLine();
        process.BeginOutputReadLine();

        try
        {
            await process.WaitForExitAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            TryKill(process);
            throw;
        }

        if (process.ExitCode != 0)
            throw new InvalidOperationException(
                $"FFmpeg exited with code {process.ExitCode}.\n\n{errorTail}");
    }

    private static void TryKill(Process process)
    {
        try
        {
            if (!process.HasExited)
                process.Kill(entireProcessTree: true);
        }
        catch
        {
            // Nothing else we can do if the process already exited.
        }
    }

    private static TimeSpan ParseTimeSpan(Match match)
    {
        var hours = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        var minutes = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
        var seconds = double.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
        return new TimeSpan(0, hours, minutes, 0) + TimeSpan.FromSeconds(seconds);
    }

    [GeneratedRegex(@"Duration:\s*(\d+):(\d+):(\d+\.\d+)")]
    private static partial Regex DurationRegex();

    [GeneratedRegex(@"time=\s*(\d+):(\d+):(\d+\.\d+)")]
    private static partial Regex TimeRegex();
}
