using Downloader;

namespace ServiceLib.Tests.Helper;

public class DownloaderHelperConfigTests
{
    [Test]
    public async Task CreateFileDownloadConfiguration_ShouldUseAggressiveParallelism()
    {
        var cfg = DownloaderHelper.CreateFileDownloadConfiguration();

        await cfg.ParallelDownload.Should().BeTrue();
        await cfg.ParallelCount.Should().BeEqualTo(8);
        await cfg.ChunkCount.Should().BeEqualTo(100);
        await cfg.MinimumChunkSize.Should().BeEqualTo(2L * 1024 * 1024);
        await cfg.MinimumSizeOfChunking.Should().BeEqualTo(2L * 1024 * 1024);
    }
}
