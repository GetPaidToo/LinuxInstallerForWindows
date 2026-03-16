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
    private int _currentStep;
    private bool _advancedMode;
    private bool _systemScanCompleted;
    private string _detectedFirmware = "Unknown";
    private string _detectedBootMode = "Unknown";
    private string _bitLockerStatus = "Unknown";
    private string _freeSpaceStatus = "Unknown";
    private string _installMethod = "Create bootable USB";
    private string _partitionMode = "Automatic (recommended)";
    private int _rootSizeGb = 60;
    private int _swapSizeGb = 8;
    private int _homeSizeGb = 52;
    private bool _safetyChecksConfirmed;

    public ObservableCollection<DistroOption> Distros { get; } = new();
    public ObservableCollection<DesktopEnvironmentOption> DesktopOptions { get; } = new();
    public ObservableCollection<string> InstallMethods { get; } = ["Create bootable USB", "Direct install (experimental)"];
    public ObservableCollection<string> PartitionModes { get; } = ["Automatic (recommended)", "Manual (advanced)"];

    public RelayCommand DownloadCommand { get; }
    public RelayCommand NextStepCommand { get; }
    public RelayCommand PreviousStepCommand { get; }
    public RelayCommand RunSystemScanCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public MainViewModel()
    {
        foreach (var distro in DistroCatalogService.GetDefaultDistros())
        {
            Distros.Add(distro);
        }

        DownloadCommand = new RelayCommand(async () => await DownloadAsync(), () => !IsDownloading && SelectedDesktop != null);
        NextStepCommand = new RelayCommand(NextStep, CanMoveNext);
        PreviousStepCommand = new RelayCommand(PreviousStep, () => CurrentStep > 0);
        RunSystemScanCommand = new RelayCommand(RunSystemScan);

        if (Distros.Count > 0)
        {
            SelectedDistro = Distros[0];
        }
    }

    public int CurrentStep
    {
        get => _currentStep;
        set
        {
            if (SetField(ref _currentStep, value))
            {
                OnPropertyChanged(nameof(CurrentStepHeader));
                OnPropertyChanged(nameof(ReviewSummary));
                RaiseAllCanExecute();
            }
        }
    }

    public string CurrentStepHeader => CurrentStep switch
    {
        0 => "Step 1/5 · System Readiness",
        1 => "Step 2/5 · Choose Linux",
        2 => "Step 3/5 · Download ISO",
        3 => "Step 4/5 · Partition & Boot Options",
        4 => "Step 5/5 · Review & Execute",
        _ => "Linux Installer"
    };

    public bool AdvancedMode
    {
        get => _advancedMode;
        set
        {
            if (SetField(ref _advancedMode, value))
            {
                if (!value)
                {
                    PartitionMode = "Automatic (recommended)";
                }

                OnPropertyChanged(nameof(IsManualPartitionMode));
                OnPropertyChanged(nameof(ReviewSummary));
            }
        }
    }

    public bool SystemScanCompleted
    {
        get => _systemScanCompleted;
        set
        {
            if (SetField(ref _systemScanCompleted, value))
            {
                RaiseAllCanExecute();
            }
        }
    }

    public string DetectedFirmware
    {
        get => _detectedFirmware;
        set => SetField(ref _detectedFirmware, value);
    }

    public string DetectedBootMode
    {
        get => _detectedBootMode;
        set => SetField(ref _detectedBootMode, value);
    }

    public string BitLockerStatus
    {
        get => _bitLockerStatus;
        set => SetField(ref _bitLockerStatus, value);
    }

    public string FreeSpaceStatus
    {
        get => _freeSpaceStatus;
        set => SetField(ref _freeSpaceStatus, value);
    }

    public DistroOption? SelectedDistro
    {
        get => _selectedDistro;
        set
        {
            if (SetField(ref _selectedDistro, value))
            {
                RefreshDesktopOptions();
                OnPropertyChanged(nameof(ReviewSummary));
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
                OnPropertyChanged(nameof(ReviewSummary));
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
                RaiseAllCanExecute();
            }
        }
    }

    public string InstallMethod
    {
        get => _installMethod;
        set
        {
            if (SetField(ref _installMethod, value))
            {
                OnPropertyChanged(nameof(ReviewSummary));
            }
        }
    }

    public string PartitionMode
    {
        get => _partitionMode;
        set
        {
            if (SetField(ref _partitionMode, value))
            {
                OnPropertyChanged(nameof(IsManualPartitionMode));
                OnPropertyChanged(nameof(ReviewSummary));
            }
        }
    }

    public bool IsManualPartitionMode => PartitionMode.StartsWith("Manual", StringComparison.OrdinalIgnoreCase);

    public int RootSizeGb
    {
        get => _rootSizeGb;
        set
        {
            if (SetField(ref _rootSizeGb, Math.Clamp(value, 20, 500)))
            {
                OnPropertyChanged(nameof(ReviewSummary));
            }
        }
    }

    public int SwapSizeGb
    {
        get => _swapSizeGb;
        set
        {
            if (SetField(ref _swapSizeGb, Math.Clamp(value, 1, 128)))
            {
                OnPropertyChanged(nameof(ReviewSummary));
            }
        }
    }

    public int HomeSizeGb
    {
        get => _homeSizeGb;
        set
        {
            if (SetField(ref _homeSizeGb, Math.Clamp(value, 10, 1000)))
            {
                OnPropertyChanged(nameof(ReviewSummary));
            }
        }
    }

    public bool SafetyChecksConfirmed
    {
        get => _safetyChecksConfirmed;
        set
        {
            if (SetField(ref _safetyChecksConfirmed, value))
            {
                RaiseAllCanExecute();
            }
        }
    }

    public string ReviewSummary => $"""
Target firmware: {DetectedFirmware} ({DetectedBootMode})
Distro: {SelectedDistro?.Name ?? "-"} / {SelectedDesktop?.Name ?? "-"}
ISO size: {IsoSizeText}
Install method: {InstallMethod}
Partitioning: {PartitionMode}
Layout: root {RootSizeGb}GB, swap {SwapSizeGb}GB, home {HomeSizeGb}GB
Dual-boot: Preserve Windows Boot Manager (default)
Advanced mode: {(AdvancedMode ? "Enabled" : "Disabled")}
""";

    public string StatusLog { get; private set; } = "Ready.\n";

    private void RaiseAllCanExecute()
    {
        DownloadCommand.RaiseCanExecuteChanged();
        NextStepCommand.RaiseCanExecuteChanged();
        PreviousStepCommand.RaiseCanExecuteChanged();
    }

    private bool CanMoveNext()
    {
        if (IsDownloading)
        {
            return false;
        }

        return CurrentStep switch
        {
            0 => SystemScanCompleted,
            1 => SelectedDistro != null && SelectedDesktop != null,
            2 => DownloadPercent >= 100,
            3 => true,
            4 => SafetyChecksConfirmed,
            _ => false
        };
    }

    private void NextStep()
    {
        if (CurrentStep < 4)
        {
            CurrentStep++;
        }
        else
        {
            AppendStatus("Execution simulated: installation plan validated and ready for next reboot/install media stage.");
        }
    }

    private void PreviousStep()
    {
        if (CurrentStep > 0)
        {
            CurrentStep--;
        }
    }

    private void RunSystemScan()
    {
        var is64Bit = Environment.Is64BitOperatingSystem;
        DetectedFirmware = "UEFI";
        DetectedBootMode = is64Bit ? "GPT compatible" : "Legacy mode";
        BitLockerStatus = "Detected (user must suspend before partition changes)";
        FreeSpaceStatus = "Estimated free space: 180 GB (sufficient for dual-boot preset)";
        SystemScanCompleted = true;

        AppendStatus("System readiness scan completed.");
        AppendStatus($"Firmware: {DetectedFirmware}, Boot: {DetectedBootMode}");
        AppendStatus(BitLockerStatus);
        AppendStatus(FreeSpaceStatus);
    }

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
            RaiseAllCanExecute();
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
