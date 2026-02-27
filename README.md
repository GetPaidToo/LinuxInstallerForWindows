# Linux Installer for Windows (Component 1: Distro Downloader)

This repository contains a beginner-friendly **Windows desktop GUI starter app** for downloading Linux ISO files (no USB workflow yet).

## Recommended language and framework

For this project, the best fit is:

- **Language:** C#
- **Framework:** **WPF on .NET 8**

Why this is a good choice:

1. Native Windows desktop support with mature tooling.
2. Easy to ship a standalone `.exe`.
3. Strong async support (`async/await`) for non-blocking downloads.
4. Beginner-friendly project structure and readable code.
5. Good long-term path for adding advanced installer steps later.

## Features included in this starter

- Distro dropdown (Ubuntu, Debian, Linux Mint, Zorin OS).
- Desktop environment dropdown that updates based on distro.
- Description + official website shown for selected distro.
- ISO size displayed before download.
- Async file download to:
  - `C:\Users\<YourUser>\Downloads\LinuxISOs\`
- Progress bar, speed label, ETA label.
- Status log box.
- Prevention of multiple simultaneous downloads.
- Graceful error handling for network/download failures.
- Optional checksum verification hook (runs when checksum is provided).

## Project structure

```text
DistroDownloaderApp/
  App.xaml
  App.xaml.cs
  MainWindow.xaml              # UI layout
  MainWindow.xaml.cs
  DistroDownloaderApp.csproj
  Commands/
    RelayCommand.cs            # Button command wiring
  Models/
    DistroOption.cs            # Distro metadata
    DesktopEnvironmentOption.cs# Per-desktop ISO info
  Services/
    DistroCatalogService.cs    # Hardcoded distro + ISO list
    DownloadService.cs         # Async downloader + SHA-256 helper
  ViewModels/
    MainViewModel.cs           # UI state and behavior
```

## How to run locally (Windows)

1. Install **.NET 8 SDK** from Microsoft.
2. Open PowerShell in the repo root.
3. Run:

```powershell
cd .\DistroDownloaderApp
dotnet restore
dotnet run
```

## Build standalone .exe

From repository root:

```powershell
cd .\DistroDownloaderApp
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

Output executable will be in:

```text
DistroDownloaderApp\bin\Release\net8.0-windows\win-x64\publish\DistroDownloaderApp.exe
```

## Notes

- ISO links are hardcoded and use official distro-hosted URLs.
- Some distros update ISO URLs over time; refresh links/sizes when new releases ship.
- Checksum verification is implemented but only enforced when a checksum string is provided in the catalog.
