using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using DistroDownloaderApp.Commands;
using DistroDownloaderApp.Models;
using DistroDownloaderApp.Services;

namespace DistroDownloaderApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly DownloadService _downloadService = new();
    private DistroOption? _selectedDistro;
    private DesktopEnvironmentOption? _selectedDesktop;
    private string _description = "Select a distro to see details.";
    private string _isoSizeText = "-";
    private string _downloadSpeed = "Speed: 0 MB/s";
    private string _etaText = "ETA: --";
    private double _downloadPercent;
    private bool _isDownloading;

    public ObservableCollection<DistroOption> Distros { get; } = new();
    public ObservableCollection<DesktopEnvironmentOption> DesktopOptions { get; } = new();

    public RelayCommand DownloadCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public MainViewModel()
    {
        foreach (var distro in DistroCatalogService.GetDefaultDistros())
        {
            Distros.Add(distro);
        }

        DownloadCommand = new RelayCommand(async () => await DownloadAsync(), () => !IsDownloading && SelectedDesktop != null);
    }

    public DistroOption? SelectedDistro
    {
        get => _selectedDistro;
        set
        {
            if (SetField(ref _selectedDistro, value))
            {
                RefreshDesktopOptions();
            }
        }
    }

    public DesktopEnvironmentOption? SelectedDesktop
    {
        get => _selectedDesktop;
        set
        {
            if (SetField(ref _selectedDesktop, value))
            {
                IsoSizeText = value?.IsoSizeText ?? "-";
                DownloadCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string Description
    {
        get => _description;
        set => SetField(ref _description, value);
    }

    public string IsoSizeText
    {
        get => _isoSizeText;
        set => SetField(ref _isoSizeText, value);
    }

    public string DownloadSpeed
    {
        get => _downloadSpeed;
        set => SetField(ref _downloadSpeed, value);
    }

    public string EtaText
    {
        get => _etaText;
        set => SetField(ref _etaText, value);
    }

    public double DownloadPercent
    {
        get => _downloadPercent;
        set => SetField(ref _downloadPercent, value);
    }

    public bool IsDownloading
    {
        get => _isDownloading;
        set
        {
            if (SetField(ref _isDownloading, value))
            {
                DownloadCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string StatusLog { get; private set; } = "Ready.\n";

    private void RefreshDesktopOptions()
    {
        DesktopOptions.Clear();
        SelectedDesktop = null;

        if (SelectedDistro == null)
        {
            Description = "Select a distro to see details.";
            return;
        }

        Description = $"{SelectedDistro.Description}\n\nOfficial site: {SelectedDistro.OfficialWebsite}";

        foreach (var option in SelectedDistro.DesktopOptions)
        {
            DesktopOptions.Add(option);
        }

        if (DesktopOptions.Count > 0)
        {
            SelectedDesktop = DesktopOptions[0];
        }
    }

    private async Task DownloadAsync()
    {
        if (SelectedDistro == null || SelectedDesktop == null)
        {
            return;
        }

        IsDownloading = true;
        DownloadPercent = 0;
        DownloadSpeed = "Speed: 0 MB/s";
        EtaText = "ETA: --";

        try
        {
            var outputFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Downloads",
                "LinuxISOs");
            Directory.CreateDirectory(outputFolder);

            var outputFileName = Path.GetFileName(new Uri(SelectedDesktop.IsoUrl).AbsolutePath);
            var outputPath = Path.Combine(outputFolder, outputFileName);

            AppendStatus($"Starting download: {SelectedDistro.Name} ({SelectedDesktop.Name})");
            AppendStatus($"Saving to: {outputPath}");

            var progress = new Progress<DownloadProgress>(p =>
            {
                DownloadPercent = p.Percent;
                DownloadSpeed = $"Speed: {p.BytesPerSecond / 1024d / 1024d:0.00} MB/s";
                EtaText = p.EstimatedRemaining.HasValue
                    ? $"ETA: {p.EstimatedRemaining.Value:hh\\:mm\\:ss}"
                    : "ETA: --";
            });

            await _downloadService.DownloadFileAsync(SelectedDesktop.IsoUrl, outputPath, progress, CancellationToken.None);

            if (!string.IsNullOrWhiteSpace(SelectedDesktop.Sha256Checksum))
            {
                AppendStatus("Verifying SHA-256 checksum...");
                var valid = await DownloadService.VerifySha256Async(outputPath, SelectedDesktop.Sha256Checksum, CancellationToken.None);
                AppendStatus(valid ? "Checksum verified successfully." : "Checksum mismatch. File may be corrupted.");
            }
            else
            {
                AppendStatus("Checksum not available for this ISO yet (verification skipped).");
            }

            AppendStatus("Download completed.");
            DownloadPercent = 100;
            EtaText = "ETA: 00:00:00";
        }
        catch (Exception ex)
        {
            AppendStatus($"Download failed: {ex.Message}");
        }
        finally
        {
            IsDownloading = false;
        }
    }

    private void AppendStatus(string text)
    {
        StatusLog += $"[{DateTime.Now:HH:mm:ss}] {text}\n";
        OnPropertyChanged(nameof(StatusLog));
    }

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
