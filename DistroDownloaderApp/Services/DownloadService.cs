using System.Diagnostics;
using System.Net.Http;
using System.Security.Cryptography;

namespace DistroDownloaderApp.Services;

public class DownloadProgress
{
    public double Percent { get; init; }
    public double BytesPerSecond { get; init; }
    public TimeSpan? EstimatedRemaining { get; init; }
}

public class DownloadService
{
    private readonly HttpClient _httpClient;

    public DownloadService(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? new HttpClient();
    }

    public async Task<string> DownloadFileAsync(
        string url,
        string destinationPath,
        IProgress<DownloadProgress> progress,
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        var totalBytes = response.Content.Headers.ContentLength;
        await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        await using var fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, true);

        var buffer = new byte[81920];
        long totalRead = 0;
        int bytesRead;
        var stopwatch = Stopwatch.StartNew();

        while ((bytesRead = await contentStream.ReadAsync(buffer, cancellationToken)) > 0)
        {
            await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
            totalRead += bytesRead;

            var elapsed = stopwatch.Elapsed.TotalSeconds;
            if (elapsed < 0.2)
            {
                continue;
            }

            var speed = totalRead / elapsed;
            var percent = totalBytes.HasValue && totalBytes.Value > 0
                ? (double)totalRead / totalBytes.Value * 100.0
                : 0;

            TimeSpan? eta = null;
            if (totalBytes.HasValue && speed > 0)
            {
                var remainingBytes = totalBytes.Value - totalRead;
                if (remainingBytes > 0)
                {
                    eta = TimeSpan.FromSeconds(remainingBytes / speed);
                }
            }

            progress.Report(new DownloadProgress
            {
                Percent = percent,
                BytesPerSecond = speed,
                EstimatedRemaining = eta
            });
        }

        return destinationPath;
    }

    public static async Task<bool> VerifySha256Async(string filePath, string expectedHash, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(filePath);
        using var sha256 = SHA256.Create();
        var hashBytes = await sha256.ComputeHashAsync(stream, cancellationToken);
        var computedHash = Convert.ToHexString(hashBytes);

        return string.Equals(computedHash, expectedHash, StringComparison.OrdinalIgnoreCase);
    }
}
