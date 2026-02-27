using DistroDownloaderApp.Models;

namespace DistroDownloaderApp.Services;

/// <summary>
/// Provides the built-in distro list.
/// In a later version this can be loaded from an API or JSON file.
/// </summary>
public static class DistroCatalogService
{
    public static List<DistroOption> GetDefaultDistros()
    {
        return
        [
            new DistroOption
            {
                Name = "Ubuntu",
                Description = "Ubuntu is one of the most beginner-friendly Linux distributions. It has a large community, excellent documentation, and broad hardware support.",
                OfficialWebsite = "https://ubuntu.com/download/desktop",
                DesktopOptions =
                [
                    new DesktopEnvironmentOption
                    {
                        Name = "GNOME",
                        IsoUrl = "https://releases.ubuntu.com/24.04/ubuntu-24.04.2-desktop-amd64.iso",
                        IsoSizeBytes = 6_013_558_784
                    },
                    new DesktopEnvironmentOption
                    {
                        Name = "KDE Plasma (Kubuntu)",
                        IsoUrl = "https://cdimage.ubuntu.com/kubuntu/releases/24.04/release/kubuntu-24.04.2-desktop-amd64.iso",
                        IsoSizeBytes = 4_221_190_144
                    },
                    new DesktopEnvironmentOption
                    {
                        Name = "XFCE (Xubuntu)",
                        IsoUrl = "https://cdimage.ubuntu.com/xubuntu/releases/24.04/release/xubuntu-24.04.2-desktop-amd64.iso",
                        IsoSizeBytes = 3_423_969_280
                    }
                ]
            },
            new DistroOption
            {
                Name = "Debian",
                Description = "Debian is known for stability and reliability. It is a great choice for users who want a dependable Linux base and lots of package options.",
                OfficialWebsite = "https://www.debian.org/distrib/",
                DesktopOptions =
                [
                    new DesktopEnvironmentOption
                    {
                        Name = "GNOME",
                        IsoUrl = "https://cdimage.debian.org/debian-cd/current-live/amd64/iso-hybrid/debian-live-12.9.0-amd64-gnome.iso",
                        IsoSizeBytes = 3_509_624_832
                    },
                    new DesktopEnvironmentOption
                    {
                        Name = "KDE Plasma",
                        IsoUrl = "https://cdimage.debian.org/debian-cd/current-live/amd64/iso-hybrid/debian-live-12.9.0-amd64-kde.iso",
                        IsoSizeBytes = 3_682_345_984
                    },
                    new DesktopEnvironmentOption
                    {
                        Name = "XFCE",
                        IsoUrl = "https://cdimage.debian.org/debian-cd/current-live/amd64/iso-hybrid/debian-live-12.9.0-amd64-xfce.iso",
                        IsoSizeBytes = 3_177_267_200
                    },
                    new DesktopEnvironmentOption
                    {
                        Name = "Cinnamon",
                        IsoUrl = "https://cdimage.debian.org/debian-cd/current-live/amd64/iso-hybrid/debian-live-12.9.0-amd64-cinnamon.iso",
                        IsoSizeBytes = 3_195_092_992
                    },
                    new DesktopEnvironmentOption
                    {
                        Name = "MATE",
                        IsoUrl = "https://cdimage.debian.org/debian-cd/current-live/amd64/iso-hybrid/debian-live-12.9.0-amd64-mate.iso",
                        IsoSizeBytes = 3_164_684_288
                    }
                ]
            },
            new DistroOption
            {
                Name = "Linux Mint",
                Description = "Linux Mint focuses on ease of use and a traditional desktop experience. It includes many tools out of the box and is popular for Windows switchers.",
                OfficialWebsite = "https://linuxmint.com/download.php",
                DesktopOptions =
                [
                    new DesktopEnvironmentOption
                    {
                        Name = "Cinnamon",
                        IsoUrl = "https://mirrors.edge.kernel.org/linuxmint/stable/22/linuxmint-22-cinnamon-64bit.iso",
                        IsoSizeBytes = 2_949_120_000
                    },
                    new DesktopEnvironmentOption
                    {
                        Name = "MATE",
                        IsoUrl = "https://mirrors.edge.kernel.org/linuxmint/stable/22/linuxmint-22-mate-64bit.iso",
                        IsoSizeBytes = 2_851_864_576
                    },
                    new DesktopEnvironmentOption
                    {
                        Name = "XFCE",
                        IsoUrl = "https://mirrors.edge.kernel.org/linuxmint/stable/22/linuxmint-22-xfce-64bit.iso",
                        IsoSizeBytes = 2_774_450_176
                    }
                ]
            },
            new DistroOption
            {
                Name = "Zorin OS",
                Description = "Zorin OS is built to feel familiar to Windows users. Its polished interface and helpful defaults make it a smooth entry point for Linux beginners.",
                OfficialWebsite = "https://zorin.com/os/download/",
                DesktopOptions =
                [
                    new DesktopEnvironmentOption
                    {
                        Name = "GNOME (Core)",
                        IsoUrl = "https://zorinos.com/download/17/core/Zorin-OS-17.2-Core-64-bit-r1.iso",
                        IsoSizeBytes = 3_766_329_344
                    }
                ]
            }
        ];
    }
}
