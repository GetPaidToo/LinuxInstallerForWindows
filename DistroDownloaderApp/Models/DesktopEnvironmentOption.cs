namespace DistroDownloaderApp.Models;

/// <summary>
/// Represents one downloadable ISO option for a distro + desktop environment combination.
/// </summary>
public class DesktopEnvironmentOption
{
    public string Name { get; init; } = string.Empty;
    public string IsoUrl { get; init; } = string.Empty;
    public long IsoSizeBytes { get; init; }

    // Optional SHA-256 checksum. If this is not provided, we skip checksum verification.
    public string? Sha256Checksum { get; init; }

    public string IsoSizeText => $"{IsoSizeBytes / 1024d / 1024d / 1024d:0.00} GB";

    public override string ToString() => Name;
}
