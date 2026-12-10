using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Storage;
using Mp4ToHls.Services;

namespace Mp4ToHls.ViewModels;

public class ConverterViewModel : INotifyPropertyChanged
{
    private readonly IConverterService _converterService;
    private readonly IDialogService _dialogService;
    private readonly IFolderPickerService _folderPickerService;
    private CancellationTokenSource? _cts;

    public string Title { get; } = "MP4 → HLS Converter";
    public string Subtitle { get; } = "Convert your MP4 videos into HLS streaming format";

    public ObservableCollection<Mp4FileItem> Files { get; } = new();

    public IReadOnlyList<string> Resolutions { get; }

    public IReadOnlyList<string> Bitrates { get; }

    public ICommand AddFilesCommand { get; }
    public ICommand SelectFolderCommand { get; }
    public ICommand RemoveFileCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand ChooseOutputFolderCommand { get; }
    public ICommand StartConversionCommand { get; }
    public ICommand CancelCommand { get; }

    private string? _selectedResolution;
    public string? SelectedResolution
    {
        get => _selectedResolution;
        set => SetProperty(ref _selectedResolution, value);
    }

    private string? _selectedBitrate;
    public string? SelectedBitrate
    {
        get => _selectedBitrate;
        set => SetProperty(ref _selectedBitrate, value);
    }

    private bool _generateMasterPlaylist = true;
    public bool GenerateMasterPlaylist
    {
        get => _generateMasterPlaylist;
        set => SetProperty(ref _generateMasterPlaylist, value);
    }

    private string _outputFolder = string.Empty;
    public string OutputFolder
    {
        get => _outputFolder;
        set => SetProperty(ref _outputFolder, value);
    }

    private bool _isConverting;
    public bool IsConverting
    {
        get => _isConverting;
        set
        {
            if (SetProperty(ref _isConverting, value))
            {
                OnPropertyChanged(nameof(IsNotConverting));
                (StartConversionCommand as Command)?.ChangeCanExecute();
                (CancelCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public bool IsNotConverting => !IsConverting;

    private string _conversionStatus = "Ready";
    public string ConversionStatus
    {
        get => _conversionStatus;
        set => SetProperty(ref _conversionStatus, value);
    }

    private double _progress;
    public double Progress
    {
        get => _progress;
        set
        {
            if (SetProperty(ref _progress, value))
                OnPropertyChanged(nameof(ProgressPercent));
        }
    }

    public string ProgressPercent => $"{Progress * 100:0}%";

    private string _progressDetail = string.Empty;
    public string ProgressDetail
    {
        get => _progressDetail;
        set => SetProperty(ref _progressDetail, value);
    }

    public string FileCountText => $"{Files.Count} files selected";
    public string ReadyText => $"Ready to convert {Files.Count} files";

    public ConverterViewModel(
        IConverterService converterService,
        IDialogService dialogService,
        IFolderPickerService folderPickerService)
    {
        _converterService = converterService;
        _dialogService = dialogService;
        _folderPickerService = folderPickerService;

        Resolutions = converterService.GetResolutions();
        Bitrates = converterService.GetBitrates();
        _selectedResolution = Resolutions.FirstOrDefault();
        _selectedBitrate = Bitrates.FirstOrDefault();
        _outputFolder = converterService.GetDefaultOutputFolder();

        AddFilesCommand = new Command(async () => await AddFilesAsync());
        SelectFolderCommand = new Command(async () => await SelectFolderAsync());
        RemoveFileCommand = new Command<Mp4FileItem>(RemoveFile);
        ClearCommand = new Command(() => Files.Clear());
        ChooseOutputFolderCommand = new Command(async () => await ChooseOutputFolderAsync());
        StartConversionCommand = new Command(async () => await StartConversionAsync(), () => !IsConverting);
        CancelCommand = new Command(Cancel, () => IsConverting);

        Files.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(FileCountText));
            OnPropertyChanged(nameof(ReadyText));
        };
    }

    private async Task AddFilesAsync()
    {
        try
        {
            var options = new PickOptions
            {
                PickerTitle = "Select MP4 files",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { ".mp4" } },
                    { DevicePlatform.macOS, new[] { "mp4" } },
                    { DevicePlatform.iOS, new[] { "public.mpeg-4" } },
                    { DevicePlatform.Android, new[] { "video/mp4" } },
                }),
            };

            var results = await FilePicker.Default.PickMultipleAsync(options);
            if (results is null)
                return;

            foreach (var result in results)
                AddFile(result.FullPath);
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync(ex.Message);
        }
    }

    private async Task SelectFolderAsync()
    {
        try
        {
            var folder = await _folderPickerService.PickFolderAsync();
            if (string.IsNullOrWhiteSpace(folder))
                return;

            foreach (var file in Directory.EnumerateFiles(folder, "*.mp4", SearchOption.TopDirectoryOnly))
                AddFile(file);
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync(ex.Message);
        }
    }

    private void AddFile(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return;

        if (Files.Any(f => string.Equals(f.Path, path, StringComparison.OrdinalIgnoreCase)))
            return;

        Files.Add(Mp4FileItem.FromPath(path));
    }

    private void RemoveFile(Mp4FileItem? item)
    {
        if (item is not null)
            Files.Remove(item);
    }

    private async Task ChooseOutputFolderAsync()
    {
        try
        {
            var folder = await _folderPickerService.PickFolderAsync();
            if (!string.IsNullOrWhiteSpace(folder))
                OutputFolder = folder;
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync(ex.Message);
        }
    }

    private async Task StartConversionAsync()
    {
        if (IsConverting)
            return;

        if (Files.Count == 0)
        {
            await _dialogService.ShowAlertAsync("No files", "Please add at least one MP4 file to convert.");
            return;
        }

        _cts = new CancellationTokenSource();
        IsConverting = true;
        Progress = 0;
        ConversionStatus = "Converting...";
        ProgressDetail = "Starting conversion…";

        var progress = new Progress<double>(value =>
        {
            Progress = value;
            ProgressDetail = $"Converting… {value * 100:0}%";
        });

        try
        {
            var inputs = Files.Select(f => f.Path).Where(p => !string.IsNullOrWhiteSpace(p)).ToList();

            await _converterService.ConvertAsync(
                inputs,
                OutputFolder,
                SelectedResolution ?? string.Empty,
                SelectedBitrate ?? string.Empty,
                GenerateMasterPlaylist,
                progress,
                _cts.Token);

            Progress = 1;
            ConversionStatus = "Completed";
            ProgressDetail = $"Converted {inputs.Count} file(s) to {OutputFolder}";
            await _dialogService.ShowAlertAsync("Done", "Conversion completed successfully.");
        }
        catch (FfmpegNotFoundException)
        {
            ConversionStatus = "FFmpeg not found";
            ProgressDetail = "FFmpeg is required to convert.";
            await _dialogService.ShowAlertAsync("FFmpeg not found", FfmpegNotFoundException.InstallInstructions);
        }
        catch (OperationCanceledException)
        {
            ConversionStatus = "Cancelled";
            ProgressDetail = "Conversion was cancelled.";
        }
        catch (Exception ex)
        {
            ConversionStatus = "Failed";
            ProgressDetail = "Conversion failed.";
            await _dialogService.ShowErrorAsync(ex.Message);
        }
        finally
        {
            IsConverting = false;
            _cts?.Dispose();
            _cts = null;
        }
    }

    private void Cancel() => _cts?.Cancel();

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;
        field = value;
        OnPropertyChanged(name);
        return true;
    }
}

public class Mp4FileItem
{
    public Mp4FileItem(string name, string details, string path)
    {
        Name = name;
        Details = details;
        Path = path;
    }

    public string Name { get; }
    public string Details { get; }
    public string Path { get; }

    public static Mp4FileItem FromPath(string path)
    {
        var details = "MP4 file";
        try
        {
            var info = new FileInfo(path);
            if (info.Exists)
                details = FormatSize(info.Length);
        }
        catch
        {
            // Fall back to the generic description if the file can't be inspected.
        }

        return new Mp4FileItem(System.IO.Path.GetFileName(path), details, path);
    }

    private static string FormatSize(long bytes)
    {
        string[] units = { "B", "KB", "MB", "GB", "TB" };
        double size = bytes;
        var unit = 0;
        while (size >= 1024 && unit < units.Length - 1)
        {
            size /= 1024;
            unit++;
        }

        return $"{size:0.#} {units[unit]}";
    }
}
