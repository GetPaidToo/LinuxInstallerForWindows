namespace DistroDownloaderApp.Models;

/// <summary>
/// Holds display metadata and valid desktop environment download options for a distro.
/// </summary>
public class DistroOption
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string OfficialWebsite { get; init; } = string.Empty;
    public List<DesktopEnvironmentOption> DesktopOptions { get; init; } = [];

    public override string ToString() => Name;
}
