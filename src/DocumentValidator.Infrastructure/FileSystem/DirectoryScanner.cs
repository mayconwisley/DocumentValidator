using DocumentValidator.Application.Abstractions;

namespace DocumentValidator.Infrastructure.FileSystem;

public sealed class DirectoryScanner : IDirectoryScanner
{
    public Task<IReadOnlyList<FolderScanResult>> ScanAsync(string rootPath, CancellationToken cancellationToken)
    {
        if (!Directory.Exists(rootPath)) throw new DirectoryNotFoundException("A pasta raiz não existe.");
        var folders = Directory.EnumerateDirectories(rootPath)
            .Select(folder =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                var files = Directory.EnumerateFiles(folder, "*", SearchOption.TopDirectoryOnly).Where(file => string.Equals(Path.GetExtension(file), ".pdf", StringComparison.OrdinalIgnoreCase)).ToArray();
                return new FolderScanResult(folder, files);
            }).ToArray();
        return Task.FromResult<IReadOnlyList<FolderScanResult>>(folders);
    }
}
