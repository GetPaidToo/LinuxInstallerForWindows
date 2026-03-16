# Linux Installer for Windows

This repository contains a **Windows GUI installer prototype** (WPF/.NET 8) that can be built into an `.exe` and demonstrates a guided Linux installation flow for Windows 10 users.

## Included in this repo

- `DistroDownloaderApp/`: WPF app with a multi-step installer-style GUI:
  - System readiness scan screen.
  - Curated distro + desktop selection.
  - Official ISO download with progress and optional checksum verification.
  - Partition/boot planning (automatic and advanced/manual UI modes).
  - Final review step with safety confirmation.
- `docs/windows-linux-installer-spec.md`: full product specification and architecture plan.

## Build `.exe` (Windows)

```powershell
cd .\DistroDownloaderApp
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

Output executable:

```text
DistroDownloaderApp\bin\Release\net8.0-windows\win-x64\publish\DistroDownloaderApp.exe
```

## Run locally

```powershell
cd .\DistroDownloaderApp
dotnet restore
dotnet run
```
