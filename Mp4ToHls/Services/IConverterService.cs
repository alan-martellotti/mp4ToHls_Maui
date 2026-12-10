namespace Mp4ToHls.Services;

public interface IConverterService
{
    IReadOnlyList<string> GetResolutions();

    IReadOnlyList<string> GetBitrates();

    string GetDefaultOutputFolder();

    Task ConvertAsync(IEnumerable<string> inputFiles, string outputFolder, string resolution, string bitrate, bool generateMasterPlaylist, IProgress<double>? progress = null, CancellationToken cancellationToken = default);
}
